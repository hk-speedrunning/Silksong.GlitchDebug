namespace GlitchDebug;

public static class Glitches
{
    public static bool PogoStorageActive => HeroController.instance.currentDownspike &&
        !HeroController.instance.currentDownspike.EnemyDamager.endedDamage;

    internal static void SetPogoStorage(bool activate)
    {
        if (activate)
        {
            HeroController.instance.currentDownspike = HeroController.instance.downSpike;
            HeroController.instance.currentDownspike.StartSlash();
        }
        else
        {
            HeroController.instance.currentDownspike.CancelAttack();
        }
    }
}