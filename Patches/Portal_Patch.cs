using HarmonyLib;

using PortalMarker.Core;

namespace PortalMarker.Patches
{
    // Патч на строительство портала
    [HarmonyPatch(typeof(Piece), "OnPlaced")]
    public static class Piece_OnPlaced_Patch
    {
        private static void Postfix(Piece __instance)
        {
            var portal = __instance.GetComponent<TeleportWorld>();
            if (portal == null) return;
            
            var nview = portal.GetComponent<ZNetView>();
            if (nview == null || !nview.IsValid()) return;
            
            // Получаем ZDOID портала
            ZDOID portalId = nview.GetZDO().m_uid;
            
            // Вызываем событие через PortalTracker
            PortalTracker.Instance?.OnPortalPlaced(portalId, portal);
        }
    }
    
    // Патч на переименование портала
    [HarmonyPatch(typeof(TeleportWorld), "RPC_SetTag")]
    public static class TeleportWorld_RPC_SetTag_Patch
    {
        private static void Postfix(TeleportWorld __instance, string tag, string authorId)
        {
            var nview = __instance.GetComponent<ZNetView>();
            if (nview == null || !nview.IsValid()) return;
            
            ZDOID portalId = nview.GetZDO().m_uid;
            
            // Вызываем событие через PortalTracker
            PortalTracker.Instance?.OnPortalRenamed(portalId, tag);
        }
    }
    
    // Патч на удаление портала
    [HarmonyPatch(typeof(TeleportWorld), "OnDestroy")]
    public static class TeleportWorld_OnDestroy_Patch
    {
        private static void Prefix(TeleportWorld __instance)
        {
            var nview = __instance.GetComponent<ZNetView>();
            if (nview == null || !nview.IsValid()) return;
            
            ZDOID portalId = nview.GetZDO().m_uid;
            
            // Вызываем событие через PortalTracker
            PortalTracker.Instance?.OnPortalDestroyed(portalId);
        }
    }
}