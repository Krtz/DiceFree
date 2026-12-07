using DiceFree.Combat;

namespace DiceFree.AI
{
    // Encounter immunity policy; all numerical threat lives in the shared store.
    public interface IChallengeThreatReceiver
    {
        bool AllowsForcedChallenge { get; }
    }
}
