param(
    [Parameter(Mandatory=$true)][string]$Executable,
    [Parameter(Mandatory=$true)][string]$OutputRoot,
    [int]$Port=17897,
    [switch]$Generation,
    [switch]$Targeting
)
$ErrorActionPreference='Stop'
$exePath=(Resolve-Path -LiteralPath $Executable).Path
if([IO.Path]::GetExtension($exePath) -ne '.exe'){throw 'Use the validated Windows player executable.'}
New-Item -ItemType Directory -Path $OutputRoot -Force|Out-Null
$run=Join-Path $OutputRoot ('network-'+[DateTime]::UtcNow.ToString('yyyyMMdd-HHmmss'))
New-Item -ItemType Directory -Path $run|Out-Null
$owned=@{};$sequences=@{};$states=@{};$checks=New-Object 'System.Collections.Generic.List[object]'
$evidence=New-Object 'System.Collections.Generic.List[object]';$failure=$null
function State([string]$role){
    try{$s=Get-Content -LiteralPath (Join-Path $run ($role+'.json')) -Raw|ConvertFrom-Json;if($s){$states[$role]=$s}}catch{}
    return $states[$role]
}
function Wait-For([string]$label,[scriptblock]$condition,[int]$seconds=50){
    $until=[DateTime]::UtcNow.AddSeconds($seconds)
    while([DateTime]::UtcNow -lt $until){if(&$condition){return};Start-Sleep -Milliseconds 200}
    throw "Timeout: $label"
}
function Check([string]$label,[bool]$pass){
    $checks.Add([pscustomobject]@{name=$label;passed=$pass});Write-Output "$label : $pass"
    if(-not $pass){throw "Failed: $label"}
}
function Value($table,[string]$actor){
    if($null -eq $table){return $null}
    $i=[Array]::IndexOf([object[]]$table.actors,$actor)
    if($i -lt 0){return $null};return [double]$table.values[$i]
}
function Capture([string]$label){$evidence.Add([pscustomobject]@{name=$label;host=(State 'host');guest=(State 'guest')})}
function Send([string]$role,[hashtable]$command){
    if(-not $sequences.ContainsKey($role)){$sequences[$role]=0};$sequences[$role]++;$command.sequence=$sequences[$role]
    $p=Join-Path $run ($role+'-command.json')
    [IO.File]::WriteAllText($p+'.tmp',($command|ConvertTo-Json -Compress))
    [IO.File]::Copy($p+'.tmp',$p,$true)
}
function Start-Peer([string]$role,[string]$mode){
    $args=@('-batchmode','-nographics','-diceFreeNetwork',$mode,'-diceFreeNetworkAddress','127.0.0.1',
        '-diceFreeNetworkPort',"$Port",'-diceFreeThreatProbe','1',
        '-diceFreeNetworkReport',(Join-Path $run ($role+'.json')),
        '-diceFreeNetworkCommands',(Join-Path $run ($role+'-command.json')),
        '-logFile',(Join-Path $run ($role+'.log')))
    $owned[$role]=Start-Process -FilePath $exePath -ArgumentList $args -WindowStyle Hidden -PassThru
    Write-Output "Started $role PID $($owned[$role].Id)"
}
try{
    Start-Peer 'host' 'host'
    Wait-For 'authoritative host ready' {$s=State 'host';$s.ready -and $s.connected -and $null -ne $s.snapshot.threatFoundation}
    Start-Peer 'guest' 'client'
    Wait-For 'guest replicated threat' {$s=State 'guest';$s.connected -and $s.snapshots -gt 2 -and $null -ne $s.replicaThreat}
    Check 'F01 host owns authority; guest has read-only replica' ((State 'host').hasThreatAuthority -and -not (State 'guest').hasThreatAuthority)
    Check 'F01 initial host/guest values agree' ((Value (State 'host').snapshot.threatFoundation 'fixture.tank') -eq 10000 -and (Value (State 'guest').replicaThreat 'fixture.tank') -eq 10000 -and (Value (State 'guest').replicaThreat 'fixture.dps') -eq 20000)
    Capture 'initial'
    $rejected=(State 'host').rejected
    Send 'guest' @{kind='threat.set';target='fixture.tank';x=999999;z=0}
    Wait-For 'arbitrary threat command rejection' {(State 'host').rejected -gt $rejected}
    Check 'F01 arbitrary client numerical threat rejected' ((Value (State 'host').snapshot.threatFoundation 'fixture.tank') -eq 10000)
    Send 'guest' @{kind='threat.probe';x=999999;z=0}
    Wait-For 'atomic authoritative composite replication' {(Value (State 'host').snapshot.threatFoundation 'fixture.tank') -eq 29580 -and (Value (State 'guest').replicaThreat 'fixture.tank') -eq 29580}
    Check 'F03 composite replicated as 29580, client amount ignored' ((State 'guest').replicaThreat.sequence -eq 2)
    $hostTable=(State 'host').snapshot.threatFoundation;$guestTable=(State 'guest').replicaThreat
    Check 'F01 authoritative inactivity state replicated' (($hostTable.hasTimers -join ',') -eq ($guestTable.hasTimers -join ',') -and ($hostTable.inactivitySince -join ',') -eq ($guestTable.inactivitySince -join ','))
    Capture 'composite'
    Send 'guest' @{kind='threat.probe';x=-999999;z=0}
    # Reports are written independently; a guest may publish a received commit
    # before the host's next diagnostic-file write. Compare the same commit.
    Wait-For 'next authoritative action replication' {
        (State 'host').snapshot.threatFoundation.sequence -eq 3 -and
        (State 'guest').replicaThreat.sequence -eq 3 -and
        (Value (State 'host').snapshot.threatFoundation 'fixture.dps') -eq 30000 -and
        (Value (State 'guest').replicaThreat 'fixture.dps') -eq 30000
    }
    Check 'F01 later committed state matches on host and replica' ((Value (State 'host').snapshot.threatFoundation 'fixture.dps') -eq 30000 -and (Value (State 'guest').replicaThreat 'fixture.tank') -eq 29580 -and (State 'guest').replicaThreat.sequence -eq 3)
    $rejected=(State 'host').rejected
    Send 'guest' @{kind='threat.probe';x=1;z=1}
    Wait-For 'completed probe cannot accept more mutations' {(State 'host').rejected -gt $rejected}
    Check 'F01 probe cannot be used to mint unlimited threat' ((State 'host').snapshot.threatFoundation.sequence -eq 3)
    Capture 'final'
    if($Generation){
        Send 'guest' @{kind='threat.generation';x=999999;z=0}
        Wait-For 'resolved combat generation replication' {
            (State 'host').snapshot.threatFoundation.sequence -eq 4 -and
            (State 'guest').replicaThreat.sequence -eq 4
        }
        # Health and status clocks resolve floats. A nominal 2s status can differ
        # by a float ULP; retain that real duration in gameplay, rather than round
        # it to make this fixture integral. Replica and host must still agree exactly.
        $hostGenerated=Value (State 'host').snapshot.threatFoundation 'fixture.tank'
        Check 'G real combat outcomes match nominal total within float-clock tolerance; replica equals host exactly' (
            [Math]::Abs($hostGenerated-30185) -le .001 -and
            (Value (State 'guest').replicaThreat 'fixture.tank') -eq $hostGenerated -and
            (Value (State 'guest').replicaThreat 'fixture.dps') -eq 30000)
        $rejected=(State 'host').rejected
        Send 'guest' @{kind='threat.generation';x=999999;z=0}
        Wait-For 'duplicate generation fixture rejection' {(State 'host').rejected -gt $rejected}
        Check 'G client cannot replay the generation fixture for extra credit' ((State 'host').snapshot.threatFoundation.sequence -eq 4)
        Capture 'generation'
    }
    if($Targeting){
        Send 'guest' @{kind='threat.targeting';x=999999;z=0}
        Wait-For 'normal AI targeting proof replication' {
            -not [string]::IsNullOrEmpty((State 'host').snapshot.targeting.above) -and
            -not [string]::IsNullOrEmpty((State 'guest').snapshot.targeting.above)
        }
        $h=(State 'host').snapshot.targeting;$g=(State 'guest').snapshot.targeting
        Check 'T host owns world simulation; guest has no world authority' ((State 'host').hasWorldThreatAuthority -and -not (State 'guest').hasWorldThreatAuthority)
        Check 'T normal AI holds below 110 percent, switches above, client receives exact result' (
            $h.seed -eq $h.tank -and $h.below -eq $h.tank -and $h.above -eq $h.dps -and
            $h.tankThreat -eq 1000 -and $h.dpsThreat -eq 1101 -and
            $g.above -eq $h.above -and $g.tankThreat -eq $h.tankThreat -and $g.dpsThreat -eq $h.dpsThreat)
        $rejected=(State 'host').rejected
        Send 'guest' @{kind='threat.targeting';x=999999;z=0}
        Wait-For 'normal targeting probe replay rejected' {(State 'host').rejected -gt $rejected}
        Check 'T client cannot rerun the normal AI mutation fixture' ((State 'host').snapshot.targeting.dpsThreat -eq 1101)
        Capture 'normal AI'
    }
}catch{$failure=$_.Exception.Message;Write-Output "FAILED: $failure"}
finally{
    foreach($p in $owned.Values){
        $live=Get-Process -Id $p.Id -ErrorAction SilentlyContinue
        if($live -and [string]::Equals([IO.Path]::GetFullPath($live.Path),[IO.Path]::GetFullPath($exePath),[StringComparison]::OrdinalIgnoreCase)){Stop-Process -Id $live.Id}
    }
    $result=[pscustomobject]@{passed=($null -eq $failure);failure=$failure;build=$exePath;port=$Port;generation=[bool]$Generation;targeting=[bool]$Targeting;checks=$checks;evidence=$evidence;scope='Foundation, generation and optional actual normal-AI fixture over host/client transport; not full co-op class/dungeon validation.'}
    [IO.File]::WriteAllText((Join-Path $run 'result.json'),($result|ConvertTo-Json -Depth 20))
    [IO.File]::WriteAllText((Join-Path $OutputRoot 'network-result-path.txt'),(Join-Path $run 'result.json'))
    Write-Output (Join-Path $run 'result.json')
}
if($failure){exit 1}
