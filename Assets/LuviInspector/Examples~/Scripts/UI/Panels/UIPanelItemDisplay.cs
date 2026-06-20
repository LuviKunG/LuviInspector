using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace LuviKunG.Inspector.Examples
{
    using Text = TMPro.TextMeshProUGUI;

    /// <summary>
    /// A panel that shows the full details of a single item: its icon, name, and description.
    /// Clears itself when no item is assigned.
    /// </summary>
    [LuviInspector]
    [Note("A panel that displays the icon, name, and description of a selected item. Content clears automatically when no item is assigned.")]
    public sealed class UIPanelItemDisplay : UIPanelBehaviour
    {
        [Category("Components")]
        [DisplayName("Name Text")] // Use 'DisplayName' to provide a more user-friendly name for the field in the inspector
        [Tooltip("Text component that displays the item's name.")]
        [SerializeField]
        private Text m_textName = default;

        [Category("Components")]
        [DisplayName("Description Text")]
        [Tooltip("Text component that displays the item's description.")]
        [SerializeField]
        private Text m_textDescription = default;

        [Category("Components")]
        [DisplayName("Icon Image")]
        [Tooltip("Image component that displays the item's icon. Becomes transparent when no item is assigned.")]
        [SerializeField]
        private Image m_imageIcon = default;

        [Category("Parameters")]
        [Tooltip("The item data to display. Setting this updates the name, description, and icon.")]
        [SerializeField]
        private ItemData m_itemData = default;

        /// <summary>
        /// Gets or sets the item data for this panel. Setting a new value triggers a UI refresh.
        /// </summary>
        public ItemData itemData
        {
            get => m_itemData;
            set
            {
                if (m_itemData != value)
                {
                    m_itemData = value;
                    UpdateItemDisplay();
                }
            }
        }

        private Coroutine m_tweenCoroutine;

        public UIPanelItemDisplay() : base()
        {
            m_tweenCoroutine = null;
        }

        protected override void OnDisable()
        {
            if (m_tweenCoroutine != null)
            {
                StopCoroutine(m_tweenCoroutine);
                m_tweenCoroutine = null;
            }
            base.OnDisable();
        }

        public override void UpdateShowState(bool playTween = true)
        {
            if (playTween)
            {
                SetInteractable(false); // Disable interaction during the tween to prevent user input from interfering with the transition.
                if (m_tweenCoroutine != null)
                {
                    StopCoroutine(m_tweenCoroutine);
                }
                m_tweenCoroutine = StartCoroutine(DoTweenShowState());
            }
            else
            {
                canvasGroup.alpha = isShow ? 1f : 0f;
                SetInteractable(isShow);
            }
        }

        private IEnumerator DoTweenShowState()
        {
            float targetAlpha = isShow ? 1f : 0f;
            float duration = 0.5f; // Duration of the tween in seconds
            float elapsedTime = 0f;
            float startAlpha = canvasGroup.alpha;
            while (elapsedTime < duration)
            {
                elapsedTime += Time.deltaTime;
                canvasGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, elapsedTime / duration);
                yield return null;
            }
            canvasGroup.alpha = targetAlpha;
            SetInteractable(isShow);
            m_tweenCoroutine = null;
        }

        private void UpdateItemDisplay()
        {
            if (m_textName == null)
                return;
            if (m_textDescription == null)
                return;
            if (m_imageIcon == null)
                return;
            if (m_itemData != null)
            {
                m_textName.text = m_itemData.itemName;
                m_textDescription.text = m_itemData.itemDescription;
                m_imageIcon.sprite = m_itemData.itemIcon;
                m_imageIcon.color = Color.white; // Set the icon color to white to ensure it is visible
            }
            else
            {
                m_textName.text = string.Empty;
                m_textDescription.text = string.Empty;
                m_imageIcon.sprite = null;
                m_imageIcon.color = Color.clear; // Set the icon to be transparent when no item data is available
            }
        }

#if UNITY_EDITOR
        protected override void OnValidate()
        {
            base.OnValidate();
            UpdateItemDisplay();
        }
#endif
    }
}
