using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace LuviKunG.Inspector.Examples
{
    using Text = TMPro.TextMeshProUGUI;

    /// <summary>
    /// Serializable UnityEvent that passes the selected <see cref="ItemData"/> to its listeners.
    /// </summary>
    [Serializable]
    public class ItemSelectionEvent : UnityEvent<ItemData>
    {
        public ItemSelectionEvent() : base() { }
    }

    [LuviInspector]
    public sealed class UIItemSelectionElement : UIBehaviour
    {
        [Category("Components")]
        [Tooltip("Button component that triggers item selection when clicked.")]
        [SerializeField]
        private Button m_button = default;

        [Category("Components")]
        [Tooltip("Text component used to display the item's name.")]
        [SerializeField]
        private Text m_textItemName = default;

        [Category("Components")]
        [Tooltip("Image component used to display the item's icon.")]
        [SerializeField]
        private Image m_imageItemIcon = default;

        [Category("Parameters")]
        [Tooltip("The item data assigned to this UI element.")]
        [SerializeField]
        private ItemData m_itemData = default;

        /// <summary>
        /// Gets or sets the item data for this element. Setting a new value triggers a UI refresh.
        /// </summary>
        public ItemData itemData
        {
            get => m_itemData;
            set
            {
                if (m_itemData != value)
                {
                    m_itemData = value;
                    UpdateItemElement();
                }
            }
        }

        [Category("Events")]
        [Tooltip("Called when this element's button is clicked and item data is assigned.")]
        public ItemSelectionEvent onSelect = default;

        /// <summary>
        /// Gets or sets whether this element's game object is active in the scene.
        /// </summary>
        public bool isActive
        {
            get => gameObject.activeSelf;
            set => gameObject.SetActive(value);
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            if (m_button != null)
            {
                m_button.onClick.AddListener(OnButtonClicked);
            }
        }

        protected override void OnDisable()
        {
            if (m_button != null)
            {
                m_button.onClick.RemoveListener(OnButtonClicked);
            }
            base.OnDisable();
        }

        private void UpdateItemElement()
        {
            if (m_textItemName == null)
                return;
            if (m_imageItemIcon == null)
                return;
            if (m_itemData != null)
            {
                m_textItemName.text = m_itemData.itemName;
                m_imageItemIcon.sprite = m_itemData.itemIcon;
                m_imageItemIcon.color = Color.white;
            }
            else
            {
                m_textItemName.text = string.Empty;
                m_imageItemIcon.sprite = null;
                m_imageItemIcon.color = Color.clear;
            }
        }

        private void OnButtonClicked()
        {
            if (m_itemData != null)
            {
                onSelect?.Invoke(m_itemData);
            }
        }

#if UNITY_EDITOR
        protected override void OnValidate()
        {
            base.OnValidate();
            UpdateItemElement();
        }
#endif
    }
}