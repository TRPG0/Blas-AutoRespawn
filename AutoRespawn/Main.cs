using BepInEx;

namespace AutoRespawn;

[BepInPlugin(ModInfo.MOD_ID, ModInfo.MOD_NAME, ModInfo.MOD_VERSION)]
[BepInDependency("Blasphemous.ModdingAPI", "2.4.1")]
internal class Main : BaseUnityPlugin
{
    public static AutoRespawn AutoRespawn { get; private set; }

    private void Start()
    {
        AutoRespawn = new AutoRespawn();
    }
}
