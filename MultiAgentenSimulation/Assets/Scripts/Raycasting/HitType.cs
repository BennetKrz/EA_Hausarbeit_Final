public enum HitType
{
    Wall, Mate, Enemy, Food, None
}

public static class HitTypeExtensions
{
    public static float GetFloat(this HitType hitType)
    {
        switch (hitType)
        {
            case HitType.None: return 0f;
            case HitType.Enemy: return 1f;
            case HitType.Wall: return 2f;
            case HitType.Mate: return 3f;
            case HitType.Food: return 4f;
            default: return 0f;
        }
    }
}