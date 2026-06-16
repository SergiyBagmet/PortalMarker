using System;
using System.Collections.Generic;
using UnityEngine;



namespace PortalMarker.Core
{
    public class PortalData
    {
        public ZDOID Id;
        public string Name;
        public Vector3 Position;
        public bool IsConnected;
        public TeleportWorld Portal;
    }
    
    public class PortalTracker : MonoBehaviour
    {
        public static PortalTracker Instance;
        
        // Словарь всех порталов
        private Dictionary<ZDOID, PortalData> portals = new Dictionary<ZDOID, PortalData>();
        
        // ===== СОБЫТИЯ =====
        public event Action<PortalData> OnPortalAdded;
        public event Action<PortalData> OnPortalUpdated;
        public event Action<ZDOID> OnPortalRemoved;
        
        private void Awake()
        {
            if (Instance != null)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        
        // Вызывается из патча Piece_OnPlaced_Patch
        public void OnPortalPlaced(ZDOID id, TeleportWorld portal)
        {
            if (portals.ContainsKey(id)) return;
            
            var data = new PortalData
            {
                Id = id,
                Portal = portal,
                Position = portal.transform.position,
                Name = GetPortalName(portal),
                IsConnected = PortalUtils.IsConnected(portal)
            };
            
            portals[id] = data;
            
            // Оповещаем подписчиков
            OnPortalAdded?.Invoke(data);
            
            Debug.Log($"[PortalTracker] Портала добавлен: {data.Name} ({data.Position})");
        }
        
        // Вызывается из патча TeleportWorld_RPC_SetTag_Patch
        public void OnPortalRenamed(ZDOID id, string newName)
        {
            if (!portals.TryGetValue(id, out var data)) return;
            
            string oldName = data.Name;
            data.Name = newName;
            
            // Оповещаем подписчиков
            OnPortalUpdated?.Invoke(data);
            
            Debug.Log($"[PortalTracker] Портала переименован: {oldName} -> {newName}");
        }
        
        // Вызывается из патча TeleportWorld_OnDestroy_Patch
        public void OnPortalDestroyed(ZDOID id)
        {
            if (!portals.ContainsKey(id)) return;
            
            portals.Remove(id);
            
            // Оповещаем подписчиков
            OnPortalRemoved?.Invoke(id);
            
            Debug.Log($"[PortalTracker] Портала удален: {id}");
        }
        
        // Сканирование существующих порталов (вызывается из Map_Patch)
        public void ScanExistingPortals()
        {
            var allPortals = Resources.FindObjectsOfTypeAll<TeleportWorld>();
            
            foreach (var portal in allPortals)
            {
                if (portal == null) continue;
                
                var nview = portal.GetComponent<ZNetView>();
                if (nview == null || !nview.IsValid()) continue;
                
                ZDOID id = nview.GetZDO().m_uid;
                if (portals.ContainsKey(id)) continue;
                
                var data = new PortalData
                {
                    Id = id,
                    Portal = portal,
                    Position = portal.transform.position,
                    Name = GetPortalName(portal),
                    IsConnected = PortalUtils.IsConnected(portal)
                };
                
                portals[id] = data;
                OnPortalAdded?.Invoke(data);
            }
            
            Debug.Log($"[PortalTracker] Отсканировано порталов: {portals.Count}");
        }
        
        private string GetPortalName(TeleportWorld portal)
        {
            var nview = portal.GetComponent<ZNetView>();
            if (nview != null && nview.IsValid())
            {
                string name = nview.GetZDO().GetString(ZDOVars.s_tag, "");
                if (!string.IsNullOrEmpty(name))
                    return name;
            }
            return "Портал";
        }
    }
}