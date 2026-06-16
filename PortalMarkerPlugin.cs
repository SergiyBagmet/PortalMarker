using BepInEx;
using HarmonyLib;
using UnityEngine;

namespace PortalMarker
{
    [BepInPlugin("com.serge.portalmarker", "Portal Map Marker", "0.0.1")]
    public class PortalMarkerPlugin : BaseUnityPlugin
    {
        private Harmony harmony;
        
        private void Awake()
        {
            harmony = new Harmony("com.serge.portalmarker");
            harmony.PatchAll();
            
            Debug.Log("[PortalMarker] Мод загружен");
        }
        
        private void OnDestroy()
        {
            harmony?.UnpatchSelf();
        }
    }
}