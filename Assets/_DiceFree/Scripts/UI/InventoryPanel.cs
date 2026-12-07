using DiceFree.Characters;
using DiceFree.Combat;
using DiceFree.Input;
using DiceFree.Items;
using UnityEngine;
using UnityEngine.InputSystem;

namespace DiceFree.UI
{
    public sealed class InventoryPanel : HudWidget
    {
        private const int Columns = 6;
        private const float SlotSize = 58f;
        private const float SlotGap = 5f;
        private const int MinimumVisibleSlots = 24;

        private CarriedInventory inventory;
        private Equipment equipment;
        private GoldWallet wallet;
        private IInventoryItemActions bagActions;
        private string selectedItemId;
        private string itemFeedback="";
        private Rect contextBounds;
        private TraversalMotor motor;
        private InputBindings bindings;
        private InputAction toggle;
        private bool open;
        private Vector2 scroll;
        private bool consumableUseInProgress;

        public bool IsOpen => open;
        public override bool BlocksPointer => open;
        public override Rect Bounds => open ? new Rect(20, 190, 470, 390) : default;

        private HudThemeMetrics Theme =>
            HudLayoutManager.Current?.Theme ?? HudThemes.Get(HudThemes.CompactStone);

        private void Awake()
        {
            inventory = GetComponent<CarriedInventory>();
            equipment = GetComponent<Equipment>();
            wallet = GetComponent<GoldWallet>();
            foreach(var behaviour in GetComponents<MonoBehaviour>())
                if(behaviour is IInventoryItemActions actions)
                {bagActions=actions;break;}
            motor = GetComponent<TraversalMotor>();
            bindings = InputBindings.Current;
            toggle = bindings.Action("Gameplay/Inventory");
        }

        private void Update()
        {
            if (!bindings.Suppressed && toggle.WasPressedThisFrame())
            {
                open=!open;
                if(!open)selectedItemId=null;
            }
        }

        public void Show() => open = true;
        public void Close() { open=false; selectedItemId=null; }

        private void OnGUI()
        {
            if (HudPointerBlocker.ModalOpen || !open) return;

            Rect bounds = Bounds;
            HudThemeMetrics theme = Theme;
            HudChrome.DrawPanel(bounds, theme);

            float inset = theme.outerPadding + theme.innerPadding;
            var inner = new Rect(
                bounds.x + inset,
                bounds.y + inset,
                bounds.width - inset * 2f,
                bounds.height - inset * 2f);

            float headerHeight = 30f;
            var header = new Rect(inner.x, inner.y, inner.width, headerHeight);
            string speed = motor == null ? "?" : MovementUnits.DisplaySpeed(motor.Speed).ToString("0.##");
            HudChrome.DrawHeader(header, theme, $"Inventory    Gold {wallet.Gold}    Move Speed {speed}");

            string binding = InputBindings.Display(toggle);
            var closeRect = new Rect(header.xMax - 112f, header.y + 3f, 108f, header.height - 6f);
            if (GUI.Button(closeRect, "Close [" + binding + "]", HudChrome.HeaderButtonStyle(theme)))
            {
                open = false;
                selectedItemId = null;
            }

            bool showDevelopmentGrants = UnityEngine.Application.isEditor || Debug.isDebugBuild;
            float debugHeight = showDevelopmentGrants ? 54f : 0f;
            var viewport = new Rect(
                inner.x,
                header.yMax + theme.gap,
                inner.width,
                inner.height - headerHeight - theme.gap - debugHeight);

            var items = equipment.BagItems;
            int totalSlots = Mathf.Max(
                MinimumVisibleSlots,
                Mathf.CeilToInt(items.Length / (float)Columns) * Columns);
            int rows = Mathf.CeilToInt(totalSlots / (float)Columns);
            float contentWidth = Columns * SlotSize + (Columns - 1) * SlotGap + 8f;
            float contentHeight = rows * SlotSize + Mathf.Max(0, rows - 1) * SlotGap + 4f;
            var content = new Rect(0, 0, contentWidth, contentHeight);

            string hoveredTooltip = null;
            Rect hoveredTooltipAnchor = default;
            Vector2 pointer = HudTooltip.CurrentGuiPointerPosition();
            bool hasScrollbar = contentHeight > viewport.height;
            var itemViewport = viewport;
            if (hasScrollbar)
                itemViewport.width -= GUI.skin.verticalScrollbar.fixedWidth + GUI.skin.verticalScrollbar.margin.left;
            bool pointerOverItems = itemViewport.Contains(pointer);
            scroll = GUI.BeginScrollView(viewport, scroll, content, false, hasScrollbar);
            for (int index = 0; index < totalSlots; index++)
            {
                int row = index / Columns;
                int column = index % Columns;
                var slotRect = new Rect(
                    column * (SlotSize + SlotGap),
                    row * (SlotSize + SlotGap),
                    SlotSize,
                    SlotSize);

                bool occupied = index < items.Length;
                ItemDefinition definition = null;
                string tooltip = "Empty inventory slot";
                string label = "";

                if (occupied)
                {
                    var item = items[index];
                    definition = inventory.Resolve(item.definitionId);
                    label = definition == null ? "?" : ShortName(definition.displayName);
                    tooltip = definition == null
                        ? "Unresolved item: " + item.definitionId
                        : HudTooltip.Item(definition);
                }

                var screenSlot = new Rect(
                    viewport.position + slotRect.position - scroll, slotRect.size);
                bool hovered = pointerOverItems && screenSlot.Contains(pointer);
                if (hovered && occupied)
                {
                    hoveredTooltip = tooltip;
                    hoveredTooltipAnchor = screenSlot;
                }
                HudChrome.DrawSlot(slotRect, theme, occupied, hovered);

                if (occupied && definition != null)
                {
                    // Detect right-click inside the scroll view's own coordinates.
                    // The popup is drawn after EndScrollView in screen coordinates.
                    if(Event.current.type==EventType.MouseDown &&
                       Event.current.button==1 &&
                       hovered)
                    {
                        selectedItemId=items[index].instanceId;
                        contextBounds=new Rect(
                            Mathf.Clamp(viewport.x+slotRect.x-scroll.x+24f,
                                bounds.x+8,bounds.xMax-166),
                            Mathf.Clamp(viewport.y+slotRect.y-scroll.y+16f,
                                bounds.y+36,bounds.yMax-122),158f,114f);
                        Event.current.Use();
                    }
                    if (GUI.Button(slotRect, new GUIContent("", tooltip), GUIStyle.none))
                    {
                        if(definition.consumable)
                            UseConsumable(items[index].instanceId,definition);
                        else if(equipment.Equip(items[index].instanceId, definition.slot))
                            itemFeedback="Equipped "+definition.displayName+".";
                        else if(!definition.consumable)itemFeedback="Cannot equip "+definition.displayName+".";
                        selectedItemId=null;
                    }
                }
                else
                {
                    GUI.Label(slotRect, new GUIContent("", tooltip), GUIStyle.none);
                }

                if (!ItemIconGUI.Draw(slotRect, definition) && !string.IsNullOrEmpty(label))
                    GUI.Label(slotRect, label, HudChrome.SlotTextStyle(theme, true));
            }
            GUI.EndScrollView();

            if (showDevelopmentGrants)
            {
                var debug = new Rect(inner.x, inner.yMax - debugHeight + 2f, inner.width, debugHeight - 2f);
                HudChrome.Fill(debug, new Color(theme.slotTint.r, theme.slotTint.g, theme.slotTint.b, 0.72f));
                GUILayout.BeginArea(new Rect(debug.x + 4f, debug.y + 2f, debug.width - 8f, debug.height - 4f));
                GUILayout.Label("Development grants");
                GUILayout.BeginHorizontal();
                foreach (var definition in inventory.Definitions)
                    if (GUILayout.Button("+" + ShortName(definition.displayName)))
                        FixedItemGrant.Grant(inventory, definition);
                if (GUILayout.Button("+10g", GUILayout.Width(48))) wallet.Grant(10);
                GUILayout.EndHorizontal();
                GUILayout.EndArea();
            }

            if(!string.IsNullOrEmpty(itemFeedback))
                GUI.Label(new Rect(inner.x,header.yMax+3,inner.width,22),itemFeedback);

            DrawItemContext(theme);
            if(selectedItemId==null && !string.IsNullOrWhiteSpace(hoveredTooltip))
                HudTooltip.DrawAt(hoveredTooltip, hoveredTooltipAnchor);
        }

        public bool RunItemAction(string instanceId,string action,out string message)
        {
            message="";
            var item=inventory.Find(instanceId);
            var def=item!=null?inventory.Resolve(item.definitionId):null;
            if(item==null||def==null)
            {message="Item no longer exists.";return false;}
            switch(action)
            {
                case "Use": return UseConsumable(instanceId,def,out message);
                case "Equip":
                    if(equipment.Equip(instanceId,def.slot))
                    {message="Equipped "+def.displayName+".";return true;}
                    message="You cannot equip this item.";return false;
                case "Drop":
                case "Send to Bank":
                    if(bagActions==null)
                        foreach(var behaviour in GetComponents<MonoBehaviour>())
                            if(behaviour is IInventoryItemActions actions)
                            {bagActions=actions;break;}
                    if(bagActions==null)
                    {message="Bag item actions are unavailable.";return false;}
                    return bagActions.Perform(instanceId,action,out message);
                default:
                    message="Unknown inventory action.";return false;
            }
        }

        private void DrawItemContext(HudThemeMetrics theme)
        {
            if(string.IsNullOrEmpty(selectedItemId))return;
            var item=inventory.Find(selectedItemId);
            if(item==null){selectedItemId=null;return;}
            HudChrome.DrawPanel(contextBounds,theme);
            var definition=inventory.Resolve(item.definitionId);
            string[] actions=definition!=null&&definition.consumable
                ? new[]{"Use","Drop","Send to Bank"}:new[]{"Equip","Drop","Send to Bank"};
            const float height=32f;
            for(int i=0;i<actions.Length;i++)
            {
                string action=actions[i];
                var rect=new Rect(contextBounds.x+7,contextBounds.y+7+i*height,
                    contextBounds.width-14,height-2);
                if(GUI.Button(rect,action))
                {
                    RunItemAction(selectedItemId,action,out itemFeedback);
                    selectedItemId=null;
                    return;
                }
            }
            // Click outside the popup closes it; never eats the global input.
            if(Event.current.type==EventType.MouseDown &&
               !contextBounds.Contains(Event.current.mousePosition))
                selectedItemId=null;
        }

        private bool UseConsumable(string instanceId,ItemDefinition definition)
        {
            return UseConsumable(instanceId,definition,out itemFeedback);
        }
        private bool UseConsumable(string instanceId,ItemDefinition definition,out string message)
        {
            message="Cannot use this item.";
            if(consumableUseInProgress||definition==null||!definition.consumable||
               GetComponent<CombatActor>()?.Alive!=true)return false;
            var health=GetComponent<Health>();
            var resources=GetComponent<ActorResourceController>();
            var stats=GetComponent<ActorStats>();
            bool canRestoreHealth=health!=null&&definition.restoreHealth>0&&
                health.Current<health.Maximum&&stats!=null&&stats.HealingReceived>0;
            bool canRestoreResource=resources!=null&&!string.IsNullOrWhiteSpace(definition.restoreResourceId)&&
                definition.restoreResourceAmount>0&&resources.Has(definition.restoreResourceId)&&
                resources.Current(definition.restoreResourceId)<resources.Maximum(definition.restoreResourceId);
            if(!canRestoreHealth&&!canRestoreResource)
            {message="You cannot benefit from that potion right now.";return false;}
            var item=inventory.Find(instanceId);
            if(item==null){message="The potion could not be removed from your bag.";return false;}
            consumableUseInProgress=true;
            try
            {
                if(!inventory.Remove(instanceId))
                {message="The potion could not be removed from your bag.";return false;}
                // Removal commits before resource callbacks run. If an inventory observer filled
                // the relevant resource meanwhile, return the same item rather than waste it.
                canRestoreHealth=health!=null&&definition.restoreHealth>0&&
                    health.Current<health.Maximum&&stats!=null&&stats.HealingReceived>0;
                canRestoreResource=resources!=null&&!string.IsNullOrWhiteSpace(definition.restoreResourceId)&&
                    definition.restoreResourceAmount>0&&resources.Has(definition.restoreResourceId)&&
                    resources.Current(definition.restoreResourceId)<resources.Maximum(definition.restoreResourceId);
                if(!canRestoreHealth&&!canRestoreResource)
                {
                    inventory.RestoreDroppedItem(item);
                    message="You cannot benefit from that potion right now.";
                    return false;
                }
                if(canRestoreHealth)health.HealAttributed(health.GetComponent<CombatActor>(),definition.restoreHealth,DiceFree.Threat.ThreatRecovery.Potion,threatEffectId:definition.stableId);
                if(canRestoreResource)resources.Restore(definition.restoreResourceId,definition.restoreResourceAmount);
                message="Used "+definition.displayName+".";return true;
            }
            finally{consumableUseInProgress=false;}
        }

        private static string ShortName(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return "?";
            string[] words = value.Trim().Split(' ');
            if (words.Length > 1)
            {
                string acronym = string.Empty;
                foreach (string word in words)
                    if (word.Length > 0) acronym += char.ToUpperInvariant(word[0]);
                if (acronym.Length <= 4) return acronym;
            }

            return value.Length <= 4 ? value : value.Substring(0, 4);
        }
    }
}
