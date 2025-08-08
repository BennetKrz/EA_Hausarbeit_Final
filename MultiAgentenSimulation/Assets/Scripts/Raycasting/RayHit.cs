public readonly struct RayHit
{

    public readonly float Distance;
    public readonly HitType HitType;

    public RayHit(HitType hitType, float distance)
    {
        HitType = hitType;
        Distance = distance;
        
    }
        
}
