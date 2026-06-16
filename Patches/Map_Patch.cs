using HarmonyLib;
using UnityEngine;

namespace PortalMarker.Patches
{
    [HarmonyPatch(typeof(Minimap), "start")] // Патчим метод start класса Minimap, который вызывается при инициализации карты
    public static class Minimap_start_Patch
    {
        private static void Postfix(Minimap __instance)
        {
            // Ваш код здесь
        }
    }
}        
