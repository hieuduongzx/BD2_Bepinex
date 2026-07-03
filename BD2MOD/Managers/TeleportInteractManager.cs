using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using BD2MOD.Constants;

namespace BD2MOD.Managers
{
    /// <summary>
    /// Quản lý teleport và interaction với game objects
    /// </summary>
    public class TeleportInteractManager
    {
        private MonoBehaviour coroutineRunner;

        // Cache reflection - tránh AccessTools.TypeByName mỗi lần gọi
        private System.Type _playerControllerType;
        private bool _playerTypeResolved;
        private readonly Dictionary<System.Type, MethodInfo> _interactionMethodCache = new Dictionary<System.Type, MethodInfo>();

        public TeleportInteractManager(MonoBehaviour runner)
        {
            coroutineRunner = runner;
        }

        public Vector3 GetPlayerPosition()
        {
            try
            {
                if (!_playerTypeResolved)
                {
                    _playerControllerType = AccessTools.TypeByName("PlayerController");
                    _playerTypeResolved = true;
                }
                if (_playerControllerType == null) return Vector3.zero;

                var player = Object.FindObjectOfType(_playerControllerType);
                if (player != null)
                {
                    var transform = (player as Component)?.transform;
                    if (transform != null)
                    {
                        return transform.position;
                    }
                }
            }
            catch (System.Exception e)
            {
                Debug.LogError($"[BD2Mod] Error getting player position: {e.Message}");
            }
            return Vector3.zero;
        }

        public void TeleportToPlayer(GameObject obj, System.Action onComplete = null)
        {
            if (obj != null && obj.transform != null)
            {
                var playerPos = GetPlayerPosition();
                if (playerPos != Vector3.zero)
                {
                    var newPosition = new Vector3(playerPos.x, playerPos.y + ModConfiguration.TeleportOffsetY, playerPos.z);
                    obj.transform.position = newPosition;
                    Debug.Log($"[BD2Mod] Teleported {obj.name} to player position: {newPosition}");
                    onComplete?.Invoke();
                }
                else
                {
                    Debug.LogWarning($"[BD2Mod] Cannot teleport {obj.name}: Player position not found");
                }
            }
        }

        public void InteractWithObject(object obj)
        {
            try
            {
                if (obj == null) return;

                var comp = obj as Component;
                if (comp?.gameObject == null || !comp.gameObject.activeInHierarchy)
                {
                    Debug.LogWarning($"[BD2Mod] Cannot interact with inactive object: {obj.GetType().Name}");
                    return;
                }

                var type = obj.GetType();
                if (!_interactionMethodCache.TryGetValue(type, out var interactionMethod))
                {
                    interactionMethod = type.GetMethod("InteractionFieldObject",
                        BindingFlags.Public | BindingFlags.Instance);
                    _interactionMethodCache[type] = interactionMethod; // cache cả null để khỏi reflect lại
                }

                if (interactionMethod != null)
                {
                    interactionMethod.Invoke(obj, null);
                }
                else
                {
                    Debug.LogWarning($"[BD2Mod] No InteractionFieldObject method found for {type.Name}");
                }
            }
            catch (System.Exception e)
            {
                Debug.LogError($"[BD2Mod] Error interacting with object: {e.Message}");
            }
        }

        public IEnumerator TeleportAllToPlayer(List<object> objects)
        {
            Debug.Log($"[BD2Mod] Starting batch teleport of {objects.Count} objects");
            var count = 0;
            var batchSize = ModConfiguration.TeleportBatchSize;
            var currentBatch = 0;

            var playerPos = GetPlayerPosition();
            if (playerPos == Vector3.zero)
            {
                Debug.LogWarning("[BD2Mod] Player position not found, aborting batch teleport");
                yield break;
            }

            foreach (var obj in objects)
            {
                if (obj == null) continue;

                try
                {
                    var component = obj as Component;
                    var gameObject = component?.gameObject;
                    if (gameObject != null && gameObject.transform != null)
                    {
                        var newPosition = new Vector3(playerPos.x, playerPos.y + ModConfiguration.TeleportOffsetY, playerPos.z);
                        gameObject.transform.position = newPosition;
                        count++;
                        currentBatch++;
                    }
                }
                catch (System.Exception e)
                {
                    Debug.LogError($"[BD2Mod] Error teleporting object: {e.Message}");
                }

                if (currentBatch >= batchSize)
                {
                    currentBatch = 0;
                    yield return null;
                }
            }

            Debug.Log($"[BD2Mod] Completed batch teleport of {count} objects");
        }

        public IEnumerator InteractWithAllObjects(List<object> objects)
        {
            Debug.Log($"[BD2Mod] Starting batch interaction with {objects.Count} objects");
            var count = 0;
            var batchSize = ModConfiguration.InteractBatchSize;
            var currentBatch = 0;

            foreach (var obj in objects)
            {
                if (obj == null) continue;

                try
                {
                    var component = obj as Component;
                    if (component?.gameObject != null)
                    {
                        InteractWithObject(obj);
                        count++;
                        currentBatch++;
                    }
                }
                catch (System.Exception e)
                {
                    Debug.LogError($"[BD2Mod] Error interacting with object: {e.Message}");
                }

                if (currentBatch >= batchSize)
                {
                    currentBatch = 0;
                    yield return null;
                }
            }

            Debug.Log($"[BD2Mod] Completed batch interaction with {count} objects");
        }
    }
}

