public enum DominantHand { Right, Left }

public static class HandPreference
{
    public static DominantHand Current { get; private set; } = DominantHand.Right;
    public static event System.Action<DominantHand> Changed;
    public static void Set(DominantHand hand) { Current = hand; Changed?.Invoke(hand); }
}