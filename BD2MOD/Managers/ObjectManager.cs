using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using BD2MOD.Constants;

namespace BD2MOD.Managers
{
    /// <summary>
    /// Quản lý game objects - reflection, caching, teleport, interact
    /// </summary>
    public class ObjectManager
    {
        private MonoBehaviour coroutineRunner;
        private TeleportInteractManager teleportInteractManager;

        // Danh sách các object theo loại
        public List<object> baseObjects = new List<object>();
        public List<object> rewardObjects = new List<object>();
        public List<object> monsterObjects = new List<object>();
        public List<object> actionObjects = new List<object>();
        public List<object> wayPointObjects = new List<object>();
        public List<object> researchObjects = new List<object>();
        public List<object> pointPositionObjects = new List<object>();
        public List<object> boardObjects = new List<object>();
        public List<object> triggerObjects = new List<object>();
        public List<object> npcObjects = new List<object>();
        public List<object> dispatchObjects = new List<object>();
        public List<object> totalWarRewardObjects = new List<object>();
        public List<object> evilCastleRewardObjects = new List<object>();
        public List<object> trapObjects = new List<object>();
        public List<object> trapGeneratorObjects = new List<object>();
        public List<object> statueObjects = new List<object>();
        public List<object> interactionObjects = new List<object>();
        public List<object> squareStatueObjects = new List<object>();

        private bool needsUpdate = false;
        private string pendingUpdateProperty = "";
        private List<object> pendingUpdateList = null;
        private bool isUpdating = false;
        private float lastUpdateTime = 0f;
        private const float UPDATE_COOLDOWN = ModConfiguration.UpdateCooldown;

        #region Reflection Cache - Tối ưu performance
        // Cache type và properties để tránh reflection liên tục
        private System.Type _cachedGameFieldManagerType;
        private Dictionary<string, PropertyInfo> _cachedProperties = new Dictionary<string, PropertyInfo>();
        private object _cachedGameFieldManagerInstance;
        private bool _reflectionCacheInitialized = false;

        private void InitializeReflectionCache()
        {
            if (_reflectionCacheInitialized) return;

            _cachedGameFieldManagerType = AccessTools.TypeByName("GameFieldManager");
            if (_cachedGameFieldManagerType != null)
            {
                // Cache các properties thường dùng
                var propertyNames = new[]
                {
                    FieldObjectConstants.FieldObjectBase,
                    FieldObjectConstants.FieldRewardObjectController,
                    FieldObjectConstants.FieldMonsterController,
                    FieldObjectConstants.FieldResearchObjectController,
                    FieldObjectConstants.WayPointController,
                    FieldObjectConstants.FieldActionObjectController,
                    FieldObjectConstants.FieldPointPositionController,
                    FieldObjectConstants.FieldBoardObjectController,
                    FieldObjectConstants.FieldTriggerController
                };

                foreach (var propName in propertyNames)
                {
                    var prop = AccessTools.Property(_cachedGameFieldManagerType, propName);
                    if (prop != null)
                    {
                        _cachedProperties[propName] = prop;
                    }
                }
            }

            _reflectionCacheInitialized = true;
        }

        private PropertyInfo GetCachedProperty(string propertyName)
        {
            if (_cachedProperties.TryGetValue(propertyName, out var prop))
            {
                return prop;
            }
            // Fallback: cache nếu chưa có
            if (_cachedGameFieldManagerType != null)
            {
                prop = AccessTools.Property(_cachedGameFieldManagerType, propertyName);
                if (prop != null)
                {
                    _cachedProperties[propertyName] = prop;
                }
            }
            return prop;
        }

        private object GetGameFieldManagerInstance()
        {
            // Chỉ tìm lại instance khi scene thay đổi hoặc instance null
            if (_cachedGameFieldManagerInstance == null)
            {
                if (_cachedGameFieldManagerType == null)
                {
                    InitializeReflectionCache();
                }
                if (_cachedGameFieldManagerType != null)
                {
                    _cachedGameFieldManagerInstance = Object.FindObjectOfType(_cachedGameFieldManagerType);
                }
            }
            return _cachedGameFieldManagerInstance;
        }

        // Gọi method này khi scene unload để clear cache
        public void ClearReflectionCache()
        {
            _cachedGameFieldManagerInstance = null;
        }
        #endregion

        public bool IsUpdating => isUpdating;
        public bool NeedsUpdate => needsUpdate;
        public string PendingUpdateProperty => pendingUpdateProperty;
        public List<object> PendingUpdateList => pendingUpdateList;

        public ObjectManager(MonoBehaviour runner, TeleportInteractManager teleportManager)
        {
            coroutineRunner = runner;
            teleportInteractManager = teleportManager;
        }

        public void ClearAllLists()
        {
            // Clear và trim excess capacity để tiết kiệm memory
            ClearAndTrimList(baseObjects);
            ClearAndTrimList(rewardObjects);
            ClearAndTrimList(monsterObjects);
            ClearAndTrimList(actionObjects);
            ClearAndTrimList(wayPointObjects);
            ClearAndTrimList(researchObjects);
            ClearAndTrimList(pointPositionObjects);
            ClearAndTrimList(boardObjects);
            ClearAndTrimList(triggerObjects);
            ClearAndTrimList(npcObjects);
            ClearAndTrimList(dispatchObjects);
            ClearAndTrimList(totalWarRewardObjects);
            ClearAndTrimList(evilCastleRewardObjects);
            ClearAndTrimList(trapObjects);
            ClearAndTrimList(trapGeneratorObjects);
            ClearAndTrimList(statueObjects);
            ClearAndTrimList(interactionObjects);
            ClearAndTrimList(squareStatueObjects);

            // Clear reflection cache instance khi scene unload
            ClearReflectionCache();
        }

        private void ClearAndTrimList(List<object> list)
        {
            list.Clear();
            list.TrimExcess();
        }

        public void CleanupInvalidObjects(List<object> objects)
        {
            objects.RemoveInvalidObjects();
        }

        public void RequestUpdate(string propertyName, List<object> targetList)
        {
            if (!needsUpdate && !isUpdating && Time.time - lastUpdateTime >= UPDATE_COOLDOWN)
            {
                needsUpdate = true;
                pendingUpdateProperty = propertyName;
                pendingUpdateList = targetList;
            }
        }

        public void ProcessPendingUpdate()
        {
            if (needsUpdate && pendingUpdateList != null && !isUpdating && Time.time - lastUpdateTime >= UPDATE_COOLDOWN)
            {
                coroutineRunner.StartCoroutine(ProcessPendingUpdateCoroutine());
            }
        }

        private IEnumerator ProcessPendingUpdateCoroutine()
        {
            isUpdating = true;
            Debug.Log($"[AmriMod] Processing update for {pendingUpdateProperty}");
            try
            {
                UpdateSingleList(pendingUpdateProperty, pendingUpdateList);
                Debug.Log($"[AmriMod] Update completed for {pendingUpdateProperty}");
            }
            catch (System.Exception e)
            {
                Debug.LogError($"[AmriMod] Error updating: {e.Message}");
            }
            finally
            {
                needsUpdate = false;
                pendingUpdateProperty = "";
                pendingUpdateList = null;
                isUpdating = false;
                lastUpdateTime = Time.time;
            }
            yield return null;
        }

        public IEnumerator TeleportAllWithAutoUpdate(List<object> objects, string propertyName, System.Action<bool> onProgressChanged)
        {
            onProgressChanged?.Invoke(true);

            // Nếu list rỗng, update trước
            if (objects.Count == 0)
            {
                Debug.Log($"[AmriMod] List empty, auto-updating {propertyName} before teleport");
                UpdateSingleList(propertyName, objects);
                yield return null; // Wait 1 frame for update to complete
            }

            // Sau đó teleport
            if (objects.Count > 0)
            {
                yield return coroutineRunner.StartCoroutine(teleportInteractManager.TeleportAllToPlayer(objects));
            }
            else
            {
                Debug.LogWarning($"[AmriMod] No objects found to teleport after update");
            }
            onProgressChanged?.Invoke(false);
        }

        public IEnumerator InteractAllWithAutoUpdate(List<object> objects, string propertyName, System.Action<bool> onProgressChanged)
        {
            onProgressChanged?.Invoke(true);

            // Nếu list rỗng, update trước
            if (objects.Count == 0)
            {
                Debug.Log($"[AmriMod] List empty, auto-updating {propertyName} before interact");
                UpdateSingleList(propertyName, objects);
                yield return null; // Wait 1 frame for update to complete
            }

            // Sau đó interact
            if (objects.Count > 0)
            {
                yield return coroutineRunner.StartCoroutine(teleportInteractManager.InteractWithAllObjects(objects));
            }
            else
            {
                Debug.LogWarning($"[AmriMod] No objects found to interact after update");
            }
            onProgressChanged?.Invoke(false);
        }

        private void UpdateSingleList(string propertyName, List<object> targetList)
        {
            try
            {
                // Sử dụng cached type và instance
                InitializeReflectionCache();

                if (_cachedGameFieldManagerType == null)
                {
                    Debug.LogWarning("[AmriMod] GameFieldManager type not found");
                    return;
                }

                var instance = GetGameFieldManagerInstance();
                if (instance == null)
                {
                    Debug.LogWarning("[AmriMod] GameFieldManager instance not found");
                    return;
                }

                // Xử lý đặc biệt cho NPC objects
                if (propertyName == "NPCObjects")
                {
                    UpdateNPCObjects(targetList, instance, _cachedGameFieldManagerType);
                    return;
                }

                // Sử dụng cached property
                var property = GetCachedProperty(propertyName);
                if (property != null)
                {
                    var newObjects = (property.GetValue(instance) as IEnumerable<object>)?.ToList();
                    if (newObjects != null)
                    {
                        // Cập nhật list - sử dụng extension method
                        targetList.Clear();
                        foreach (var obj in newObjects)
                        {
                            if (obj.IsValidObject())
                            {
                                targetList.Add(obj);
                            }
                        }

                        // Đặc biệt cho RewardObject: thêm monsters có chứa "FieldMonster"
                        if (propertyName == FieldObjectConstants.FieldRewardObjectController)
                        {
                            AddFieldMonstersToRewardList(targetList, instance, _cachedGameFieldManagerType);
                        }
                    }
                }
            }
            catch (System.Exception e)
            {
                Debug.LogError($"[AmriMod] Error updating list {propertyName}: {e.Message}\n{e.StackTrace}");
            }
        }

        private void UpdateNPCObjects(List<object> targetList, object gameFieldManagerInstance, System.Type gameFieldManagerType)
        {
            try
            {
                targetList.Clear();
                var addedCount = 0;

                // Sử dụng cached property
                var baseProperty = GetCachedProperty(FieldObjectConstants.FieldObjectBase);
                if (baseProperty != null)
                {
                    var baseObjectsList = (baseProperty.GetValue(gameFieldManagerInstance) as IEnumerable<object>)?.ToList();
                    if (baseObjectsList != null)
                    {
                        foreach (var obj in baseObjectsList)
                        {
                            if (obj == null) continue;

                            var comp = obj as Component;
                            var gameObject = comp?.gameObject;
                            if (gameObject != null && gameObject.activeInHierarchy)
                            {
                                // Kiểm tra xem tên object có chứa "NPC" không (case-insensitive)
                                if (gameObject.name.ToUpper().Contains("NPC"))
                                {
                                    targetList.Add(obj);
                                    addedCount++;
                                }
                            }
                        }
                    }
                }

                Debug.Log($"[AmriMod] Found {addedCount} active NPC objects");
            }
            catch (System.Exception e)
            {
                Debug.LogError($"[AmriMod] Error updating NPC objects: {e.Message}\n{e.StackTrace}");
            }
        }

        private void AddFieldMonstersToRewardList(List<object> targetList, object gameFieldManagerInstance, System.Type gameFieldManagerType)
        {
            try
            {
                var addedCount = 0;

                // Sử dụng cached property
                var monsterProperty = GetCachedProperty(FieldObjectConstants.FieldMonsterController);
                if (monsterProperty != null)
                {
                    var monsterObjectsList = (monsterProperty.GetValue(gameFieldManagerInstance) as IEnumerable<object>)?.ToList();
                    if (monsterObjectsList != null)
                    {
                        foreach (var monster in monsterObjectsList)
                        {
                            if (monster == null) continue;

                            var comp = monster as Component;
                            var gameObject = comp?.gameObject;
                            if (gameObject != null && gameObject.activeInHierarchy && gameObject.name.Contains("FieldMonster"))
                            {
                                targetList.Add(monster);
                                addedCount++;
                            }
                        }
                    }
                }

                if (addedCount > 0)
                {
                    Debug.Log($"[AmriMod] Added {addedCount} active FieldMonsters to reward list");
                }
            }
            catch (System.Exception e)
            {
                Debug.LogError($"[AmriMod] Error adding FieldMonsters to reward list: {e.Message}\n{e.StackTrace}");
            }
        }

        public int GetValidObjectCount(List<object> objects)
        {
            return objects.Count(obj => obj.IsValidObject());
        }

        public List<object> GetFilteredObjects(List<object> objects, string searchText, int maxDisplay = 100)
        {
            return objects.GetFilteredAndLimited(searchText, maxDisplay);
        }
    }
}

