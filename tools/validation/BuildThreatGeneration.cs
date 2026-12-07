using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
public static class BuildThreatGeneration
{
 [Serializable] public class Result {public string path,result;public int errors,warnings;public double seconds;public string[] warningMessages,errorMessages;}
 public static string Schedule(){EditorApplication.delayCall+=()=>{try{Run();}catch(Exception e){File.WriteAllText("T:/TEMP/DiceFree-Threat/2026-12-07-generation/Output/build-failure.txt",e.ToString());}};return "Windows build scheduled";}
 public static string Run()
 {
  string dir=Path.GetFullPath("Builds/ThreatGeneration-"+DateTime.Now.ToString("yyyyMMdd-HHmmss"));Directory.CreateDirectory(dir);
  var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=EditorBuildSettings.scenes.Where(s=>s.enabled).Select(s=>s.path).ToArray(),locationPathName=dir+"/DiceFree.exe",target=BuildTarget.StandaloneWindows64,options=BuildOptions.Development});
  var data=new Result{path=dir+"/DiceFree.exe",result=report.summary.result.ToString(),errors=(int)report.summary.totalErrors,warnings=(int)report.summary.totalWarnings,seconds=report.summary.totalTime.TotalSeconds,errorMessages=report.steps.SelectMany(s=>s.messages).Where(m=>m.type==LogType.Error||m.type==LogType.Exception).Select(m=>m.content).Distinct().ToArray(),warningMessages=report.steps.SelectMany(s=>s.messages).Where(m=>m.type==LogType.Warning).Select(m=>m.content).Distinct().ToArray()};
  string json=JsonUtility.ToJson(data,true);
  File.WriteAllText("T:/TEMP/DiceFree-Threat/2026-12-07-generation/Output/build-result.json",json);
  if(report.summary.result!=BuildResult.Succeeded||report.summary.totalErrors!=0)throw new Exception(json);return json;
 }
}
