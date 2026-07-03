using System.Collections.Generic;
using UnityEngine;
using BD2MOD.Constants;
using BD2MOD.Managers;
using BD2MOD.UI.Components;
using BD2MOD.UI.Theme;

namespace BD2MOD.UI.Tabs
{
    /// <summary>
    /// Tab Objects: list field objects, search, teleport, interact.
    /// </summary>
    public class ObjectsTab : IUITab
    {
        public string Title => "Objects";
        public string Icon => null;

        private readonly MonoBehaviour _runner;
        private readonly ObjectManager _objects;
        private readonly TeleportInteractManager _teleport;
        private readonly System.Func<bool> _getOpInProgress;
        private readonly System.Action<bool> _setOpInProgress;

        private readonly Dictionary<string, bool> _expanded = new Dictionary<string, bool>();
        private readonly ConfirmButton _clearAll = new ConfirmButton();
        private readonly Dictionary<string, ConfirmButton> _categoryButtons = new Dictionary<string, ConfirmButton>();

        private Vector2 _scroll;
        private string _search = "";

        // Cache màu cho từng category để khỏi tạo GUIStyle mỗi frame.
        private struct CategoryDef
        {
            public string title;
            public string property;
            public Color color;
            public System.Func<List<object>> getList;
        }

        private readonly CategoryDef[] _categories;

        // Cache style theo color (tránh new GUIStyle mỗi frame).
        private readonly Dictionary<Color, GUIStyle> _categoryLabelCache = new Dictionary<Color, GUIStyle>();

        public ObjectsTab(MonoBehaviour runner, ObjectManager objects, TeleportInteractManager teleport,
            System.Func<bool> getOpInProgress, System.Action<bool> setOpInProgress)
        {
            _runner = runner;
            _objects = objects;
            _teleport = teleport;
            _getOpInProgress = getOpInProgress;
            _setOpInProgress = setOpInProgress;

            _categories = new[]
            {
                new CategoryDef { title = "Base",     property = FieldObjectConstants.FieldObjectBase,                color = UITheme.CategoryBase,     getList = () => _objects.baseObjects },
                new CategoryDef { title = "Reward",   property = FieldObjectConstants.FieldRewardObjectController,    color = UITheme.CategoryReward,   getList = () => _objects.rewardObjects },
                new CategoryDef { title = "Research", property = FieldObjectConstants.FieldResearchObjectController,  color = UITheme.CategoryResearch, getList = () => _objects.researchObjects },
                new CategoryDef { title = "Monster",  property = FieldObjectConstants.FieldMonsterController,         color = UITheme.CategoryMonster,  getList = () => _objects.monsterObjects },
                new CategoryDef { title = "NPC",      property = "NPCObjects",                                        color = UITheme.CategoryNpc,      getList = () => _objects.npcObjects },
                new CategoryDef { title = "WayPoint", property = FieldObjectConstants.WayPointController,             color = UITheme.CategoryWayPoint, getList = () => _objects.wayPointObjects },
                new CategoryDef { title = "Action",   property = FieldObjectConstants.FieldActionObjectController,    color = UITheme.CategoryAction,   getList = () => _objects.actionObjects },
            };
        }

        public void Tick()
        {
            _clearAll.Tick();
            foreach (var cb in _categoryButtons.Values) cb.Tick();
        }

        public void Draw(UIStyles s)
        {
            Section.BeginWithRight(s, "Field Objects", () =>
            {
                if (_clearAll.Draw(s, "Clear All", "Confirm?", "clear_all", 80f, !_getOpInProgress()))
                {
                    _objects.ClearAllLists();
                }
            });

            DrawSearchBar(s);
            GUILayout.Space(UITheme.SpacingSm);
            DrawCategories(s);

            Section.End();
        }

        private void DrawSearchBar(UIStyles s)
        {
            GUILayout.BeginHorizontal();
            GUILayout.Label("Search:", s.Label, GUILayout.Width(50));
            _search = GUILayout.TextField(_search, s.TextField,
                GUILayout.ExpandWidth(true), GUILayout.Height(UITheme.InputHeight));
            if (GUILayout.Button("X", s.SmallButton, GUILayout.Width(28), GUILayout.Height(UITheme.InputHeight)))
            {
                _search = "";
            }
            GUILayout.EndHorizontal();
        }

        private void DrawCategories(UIStyles s)
        {
            _scroll = GUILayout.BeginScrollView(_scroll, GUILayout.ExpandHeight(true));

            if (!_objects.IsUpdating)
            {
                foreach (var def in _categories)
                {
                    DrawCategory(s, def);
                }
            }
            else
            {
                GUILayout.Label("Updating...", s.LabelMuted);
            }

            GUILayout.EndScrollView();
        }

        private void DrawCategory(UIStyles s, CategoryDef def)
        {
            var list = def.getList();
            if (list == null) return;

            int count = _objects.GetValidObjectCount(list);
            string key = def.property;

            if (!_expanded.ContainsKey(key)) _expanded[key] = false;

            GUILayout.BeginVertical(s.Item);

            // Header row
            GUILayout.BeginHorizontal();

            string arrow = _expanded[key] ? "v" : ">";
            var titleStyle = GetCategoryLabel(s, def.color);

            if (GUILayout.Button($"{arrow}  {def.title}  ({count})", titleStyle, GUILayout.ExpandWidth(true)))
            {
                _expanded[key] = !_expanded[key];
            }

            // Status indicator (rotating animation)
            bool isUpdatingThis = _objects.NeedsUpdate && _objects.PendingUpdateList == list;
            if (_getOpInProgress() || isUpdatingThis)
            {
                GUILayout.Label("...", s.LabelMuted, GUILayout.Width(22));
            }

            // Refresh
            if (GUILayout.Button("R", s.SmallButton, GUILayout.Width(28)))
            {
                _objects.RequestUpdate(def.property, list);
                _expanded[key] = true;
            }

            // Action buttons
            bool interactOnly = IsInteractOnly(def.property);
            var confirmKey = $"act_{def.property}";
            var btn = GetConfirmButton(confirmKey);
            bool enabled = !_getOpInProgress();

            if (interactOnly)
            {
                if (btn.Draw(s, "Interact", "Confirm?", confirmKey, 64f, enabled))
                {
                    _runner.StartCoroutine(_objects.InteractAllWithAutoUpdate(list, def.property, _setOpInProgress));
                }
            }
            else
            {
                if (btn.Draw(s, "TP All", "Confirm?", confirmKey, 56f, enabled))
                {
                    _runner.StartCoroutine(_objects.TeleportAllWithAutoUpdate(list, def.property, _setOpInProgress));
                }

                if (def.property == FieldObjectConstants.FieldRewardObjectController)
                {
                    var iKey = $"iact_{def.property}";
                    var iBtn = GetConfirmButton(iKey);
                    if (iBtn.Draw(s, "Interact", "Confirm?", iKey, 64f, enabled))
                    {
                        _runner.StartCoroutine(_objects.InteractAllWithAutoUpdate(list, def.property, _setOpInProgress));
                    }
                }
            }

            GUILayout.EndHorizontal();

            // Expanded items
            if (_expanded[key] && !_getOpInProgress())
            {
                DrawExpandedItems(s, list, interactOnly);
            }

            GUILayout.EndVertical();
            GUILayout.Space(UITheme.SpacingXs);
        }

        private void DrawExpandedItems(UIStyles s, List<object> list, bool interactOnly)
        {
            var filtered = _objects.GetFilteredObjects(list, _search, ModConfiguration.MaxExpandedItems);

            foreach (var obj in filtered)
            {
                var comp = obj as Component;
                var go = comp?.gameObject;
                if (go == null) continue;

                GUILayout.BeginHorizontal();
                GUILayout.Space(16f);

                string name = go.name;
                if (name.Length > 28) name = name.Substring(0, 25) + "...";
                GUILayout.Label(name, s.Label, GUILayout.ExpandWidth(true));

                if (!interactOnly)
                {
                    if (GUILayout.Button("Tele", s.SmallButton, GUILayout.Width(44)))
                    {
                        _teleport.TeleportToPlayer(go);
                    }
                }

                if (GUILayout.Button("Interact", s.SmallButton, GUILayout.Width(60)))
                {
                    _teleport.InteractWithObject(obj);
                }

                GUILayout.EndHorizontal();
            }

            int total = _objects.GetValidObjectCount(list);
            if (total > ModConfiguration.MaxExpandedItems)
            {
                GUILayout.Label($"   ... +{total - ModConfiguration.MaxExpandedItems} more", s.LabelMuted);
            }
        }

        private GUIStyle GetCategoryLabel(UIStyles s, Color color)
        {
            if (_categoryLabelCache.TryGetValue(color, out var style)) return style;

            style = new GUIStyle(s.Label) { fontStyle = FontStyle.Bold };
            style.normal.textColor = color;
            _categoryLabelCache[color] = style;
            return style;
        }

        private ConfirmButton GetConfirmButton(string key)
        {
            if (!_categoryButtons.TryGetValue(key, out var btn))
            {
                btn = new ConfirmButton();
                _categoryButtons[key] = btn;
            }
            return btn;
        }

        private static bool IsInteractOnly(string propertyName)
        {
            return propertyName == FieldObjectConstants.WayPointController
                || propertyName == FieldObjectConstants.FieldResearchObjectController
                || propertyName == FieldObjectConstants.FieldPointPositionController
                || propertyName == FieldObjectConstants.FieldBoardObjectController
                || propertyName == FieldObjectConstants.FieldTriggerController;
        }

        public void InvalidateStyleCache()
        {
            _categoryLabelCache.Clear();
        }
    }
}
