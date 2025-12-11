using Blasphemous.ModdingAPI;
using Gameplay.UI.Others.Buttons;
using HarmonyLib;
using System.Collections;
using UnityEngine;

namespace AutoRespawn;

public class AutoRespawn : BlasMod
{
    internal AutoRespawn() : base(ModInfo.MOD_ID, ModInfo.MOD_NAME, ModInfo.MOD_AUTHOR, ModInfo.MOD_VERSION) { }
}

[HarmonyPatch(typeof(DeadScreenWidget), "OnDeadAction")]
public class OnDeadAction_Patch
{
    public static void Prefix(DeadScreenWidget __instance)
    {
        if (!__instance.GetComponent<DeadScreenWidgetListener>())
        {
            __instance.gameObject.AddComponent<DeadScreenWidgetListener>();
        }
    }
}