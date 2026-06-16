using System;
using System.Collections.Generic;
using UnityEngine;

namespace PortalMarker.Core
{
    public class PortalMarkerManager : MonoBehaviour
    {
        // Avoid direct compile-time dependency on Minimap.PinData (which may pull in external assemblies)
        private Dictionary<ZDOID, object> pins = new Dictionary<ZDOID, object>();
        
        private void Start()
        {
            // Подписываемся на события трекера
            var tracker = PortalTracker.Instance;
            if (tracker != null)
            {
                tracker.OnPortalAdded += OnPortalAdded;
                tracker.OnPortalUpdated += OnPortalUpdated;
                tracker.OnPortalRemoved += OnPortalRemoved;
            }
        }
        
        private void OnPortalAdded(PortalData data)
        {
            CreatePin(data);
        }
        
        private void OnPortalUpdated(PortalData data)
        {
            UpdatePin(data);
        }
        
        private void OnPortalRemoved(ZDOID id)
        {
            RemovePin(id);
        }
        
        private void CreatePin(PortalData data)
        {
            if (Minimap.instance == null) return;
            
            string pinName = data.Name;
            if (string.IsNullOrEmpty(pinName)) pinName = "Портал";
            
            // Добавляем статус подключения
            if (data.IsConnected)
                pinName += " ✓";
            else
                pinName += " ✗";
            
            var pin = Minimap.instance.AddPin(
                data.Position,
                Minimap.PinType.Icon0,
                pinName,
                true,
                false
            );
            
            if (pin != null)
            {
                pins[data.Id] = pin; // store as object to avoid referencing Minimap.PinData type
                Debug.Log($"[PortalMarkerManager] Метка создана: {pinName}");
            }
        }
        
        private void UpdatePin(PortalData data)
        {
            if (!pins.TryGetValue(data.Id, out var pinObj)) return;

            string pinName = data.Name;
            if (string.IsNullOrEmpty(pinName)) pinName = "Портал";
            
            if (data.IsConnected)
                pinName += " ✓";
            else
                pinName += " ✗";
            
            // Use dynamic to update fields without compile-time dependency on PinData type
            dynamic pin = pinObj;
            pin.m_name = pinName;
            pin.m_pos = data.Position;
            
            Debug.Log($"[PortalMarkerManager] Метка обновлена: {pinName}");
        }
        
        private void RemovePin(ZDOID id)
        {
            if (!pins.TryGetValue(id, out var pinObj)) return;

            if (Minimap.instance != null)
            {
                // cast to dynamic to call RemovePin at runtime without compile-time type
                Minimap.instance.RemovePin((dynamic)pinObj);
            }

            pins.Remove(id);
            Debug.Log($"[PortalMarkerManager] Метка удалена");
        }
    }
}