using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections.Generic;

namespace LuviKunG.Inspector.Examples
{
    /// <summary>
    /// Coordinates the item selection panel and item display panel — populates the list on enable,
    /// clears the display, and forwards the selected item to the display panel.
    /// </summary>
    [LuviInspector]
    [Note("A two-panel layout: a scrollable item list on one side and a detail view on the other. Selecting an item from the list updates the detail panel with its icon, name, and description.")]
    public sealed class UIGroupItemPreview : UIBehaviour
    {
        [Category("Panels")]
        [Tooltip("Panel that shows the scrollable list of items to choose from.")]
        [SerializeField]
        private UIPanelItemSelection m_panelItemSelection = default;

        /// <summary>
        /// Reference to the item selection panel.
        /// </summary>
        public ref UIPanelItemSelection panelItemSelection => ref m_panelItemSelection;

        [Category("Panels")]
        [Tooltip("Panel that shows the details of the currently selected item.")]
        [SerializeField]
        private UIPanelItemDisplay m_panelItemDisplay = default;

        /// <summary>
        /// Reference to the item display panel.
        /// </summary>
        public ref UIPanelItemDisplay panelItemDisplay => ref m_panelItemDisplay;

        [Category("Parameters")]
        [Tooltip("Items to populate the selection panel with.")]
        [SerializeField]
        private List<ItemData> m_listItemData = default;

        /// <summary>
        /// Read-only view of the item data list used to populate the selection panel.
        /// </summary>
        public IReadOnlyList<ItemData> listItemData => m_listItemData;

        protected override void OnEnable()
        {
            base.OnEnable();
            ResetDisplayItem();
            UpdateItems();
            if (m_panelItemSelection != null)
            {
                m_panelItemSelection.onItemSelected.AddListener(OnPanelItemSelectionItemSelected);
            }
        }

        protected override void OnDisable()
        {
            if (m_panelItemSelection != null)
            {
                m_panelItemSelection.onItemSelected.RemoveListener(OnPanelItemSelectionItemSelected);
            }
            base.OnDisable();
        }

        /// <summary>
        /// Replaces the current item list with <paramref name="items"/> and refreshes the selection panel.
        /// </summary>
        /// <param name="items">The new collection of items to display.</param>
        public void SetItems(IEnumerable<ItemData> items)
        {
            m_listItemData.Clear();
            m_listItemData.AddRange(items);
            UpdateItems();
        }

        private void ResetDisplayItem()
        {
            if (!gameObject.activeSelf)
                return;
            if (m_panelItemDisplay != null)
            {
                m_panelItemDisplay.itemData = null;
            }
        }

        private void UpdateItems()
        {
            if (!gameObject.activeSelf)
                return;
            if (m_panelItemSelection != null)
            {
                m_panelItemSelection.ClearItems();
                m_panelItemSelection.AddItems(m_listItemData);
            }
        }

        private void OnPanelItemSelectionItemSelected(ItemData item)
        {
            if (m_panelItemDisplay != null)
            {
                m_panelItemDisplay.itemData = item;
            }
        }

#if UNITY_EDITOR
        protected override void OnValidate()
        {
            base.OnValidate();
            // UpdateItems(); // Shouldn't do here or the editor will manipulate the unused data.
        }
#endif
    }
}