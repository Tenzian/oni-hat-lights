using HarmonyLib;
using KMod;
using PeterHan.PLib.Core;
using PeterHan.PLib.Options;
using UnityEngine;

namespace OniHatLights
{
    public sealed class HatLightsMod : UserMod2
    {
        public override void OnLoad(Harmony harmony)
        {
            // The base implementation applies every [HarmonyPatch] class in this assembly.
            base.OnLoad(harmony);
            PUtil.InitLibrary();
            new POptions().RegisterOptions(this, typeof(HatLightsSettings));
            Debug.Log("[oni-hat-lights] OnLoad: mod loaded, Harmony patches applied");
        }
    }

    // Standard and Bionic Duplicants both use MinionIdentity.
    [HarmonyPatch(typeof(MinionIdentity), "OnPrefabInit")]
    public static class MinionIdentity_OnPrefabInit_Patch
    {
        public static void Postfix(MinionIdentity __instance)
        {
            __instance.gameObject.AddOrGet<HatLight>();
        }
    }
}
