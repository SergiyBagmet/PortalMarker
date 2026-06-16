using HarmonyLib;
using BepInEx;
using UnityEngine;

namespace PortalMarker.Patches
{
    [HarmonyPatch(typeof(Piece), "OnPlaced")] // Патчим метод OnPlaced класса Piece, который вызывается при размещении постройки
    public static class Piece_OnPlaced_Patch
    {
        private static void Postfix(Piece __instance) // Postfix, чтобы выполнить код после размещения постройки
        {
            // Проверяем, что это портал
            var portal = __instance.GetComponent<TeleportWorld>(); // TeleportWorld - это компонент, который есть у порталов в Valheim
            if (portal != null)
            {
                // Да, это портал! Создаем метку.
                Debug.Log($"[PortalMarker] Построен портал на координатах {portal.transform.position}");
                // TODO: создать метку на карте
            }
        }
    }
}