using UnityEngine;
namespace DiceFree.Combat
{
 public interface IIncomingDamageRedirector { float RedirectDamage(float incoming); }
 // A Mana barrier removes damage without producing a second damage packet.
 // Other redirectors remain excluded from absorption threat by default.
 public interface IManaDamageAbsorber : IIncomingDamageRedirector { }
 [CreateAssetMenu(menuName="DiceFree/Combat/Mage tuning")]
 public sealed class MageCombatTuning:ScriptableObject
 {
  public AttackDefinition[] attacks=new AttackDefinition[6];
  public float auraRadius=8;
  public float range=18,chainRange=6,quicksandRadius=3.5f,decayDelay=8,decayInterval=1;
 }
}
