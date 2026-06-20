using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Scripting;
using UnityEngine.UI;

namespace LuviKunG.Inspector.Examples
{
    /// <summary>
    /// UI panel that displays a scrollable list of selectable items and fires an event when one is chosen.
    /// </summary>
    [LuviInspector]
    [Note("A panel that presents a scrollable list of item cards. Each card shows the item icon and name, and raises an event when tapped so other panels can react to the selection.")]
    public sealed class UIPanelItemSelection : UIPanelBehaviour
    {
        [Category("Prefabs")]
        [Tooltip("Prefab used to instantiate each item selection element in the list.")]
        [SerializeField]
        private UIItemSelectionElement m_prefabItemSelectionElem = default;

        [Category("Components")]
        [Tooltip("Parent RectTransform under which item selection elements are instantiated.")]
        [SerializeField]
        private RectTransform m_rectTransformContent = default;

        [Category("Parameters")]
        [DisplayName("Items")] // Use 'DisplayName' to provide a more user-friendly name for the field in the inspector
        [Tooltip("List of item data entries to display in the selection panel.")]
        [SerializeField]
        private List<ItemData> m_listItems = default;

        /// <summary>
        /// Read-only view of the current item list.
        /// </summary>
        public IReadOnlyList<ItemData> listItems => m_listItems;

        [Category("Events")]
        [Tooltip("Called when the item selection element was clicked.")]
        public ItemSelectionEvent onItemSelected = default;

        [Category("Pools")]
        [Tooltip("Pool of instantiated item selection elements reused across list updates.")]
        [SerializeField]
        [NonReorderable]
        private List<UIItemSelectionElement> m_listPoolItemSelectionElem = default;

        private Coroutine m_tweenCoroutine;


        public UIPanelItemSelection() : base()
        {
            m_tweenCoroutine = null;
        }

        protected override void Awake()
        {
            base.Awake();
            onItemSelected ??= new ItemSelectionEvent();
            m_listItems ??= new List<ItemData>();
            m_listPoolItemSelectionElem ??= new List<UIItemSelectionElement>();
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

        /// <summary>
        /// Removes all items from the selection list.
        /// </summary>
        public void ClearItems()
        {
            m_listItems.Clear();
            UpdateItemSelectionList();
        }

        /// <summary>
        /// Adds a single item to the selection list.
        /// </summary>
        /// <param name="item">The item data to add.</param>
        public void AddItem(ItemData item)
        {
            m_listItems.Add(item);
            UpdateItemSelectionList();
        }

        /// <summary>
        /// Adds a collection of items to the selection list.
        /// </summary>
        /// <param name="items">The items to add.</param>
        public void AddItems(IEnumerable<ItemData> items)
        {
            m_listItems.AddRange(items);
            UpdateItemSelectionList();
        }

        /// <summary>
        /// Adds one or more items to the selection list.
        /// </summary>
        /// <param name="items">The items to add.</param>
        public void AddItems(params ItemData[] items)
        {
            AddItems(items);
        }

        /// <summary>
        /// Updates the panel's visibility state. When <paramref name="playTween"/> is <see langword="true"/>,
        /// fades the panel in or out over 0.5 seconds; otherwise snaps alpha and interactability instantly.
        /// </summary>
        /// <param name="playTween">Whether to animate the transition.</param>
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

        private void UpdateItemSelectionList()
        {
            if (m_prefabItemSelectionElem == null)
                return;
            if (m_listItems == null)
                return;

            foreach (var itemSelection in m_listPoolItemSelectionElem)
            {
                itemSelection.isActive = false;
            }

            for (int i = m_listPoolItemSelectionElem.Count - 1; i >= 0; i--)
            {
                if (m_listPoolItemSelectionElem[i] == null)
                {
                    m_listPoolItemSelectionElem.RemoveAt(i);
                }
            }

            for (int i = 0; i < m_listItems.Count; i++)
            {
                if (m_listPoolItemSelectionElem.Count <= i)
                {
                    UIItemSelectionElement newInstance = Instantiate(m_prefabItemSelectionElem, m_rectTransformContent);
                    newInstance.onSelect.AddListener(OnItemSelectionClicked);
                    newInstance.isActive = false;
                    m_listPoolItemSelectionElem.Add(newInstance);
                }
                var elem = m_listPoolItemSelectionElem[i];
                elem.itemData = m_listItems[i];
                elem.isActive = true;
            }
        }

        private void OnItemSelectionClicked(ItemData item)
        {
            onItemSelected?.Invoke(item);
        }

#if UNITY_EDITOR
        [Preserve]
        [EditorButton("Reset Items & Pool")]
        [Category("Pools")]
        [Note("Reset all the item selection elements, including pools.")]
        private void Editor_ResetItemsAndPool()
        {
            m_listItems.Clear();
            for (int i = 0; i < m_listPoolItemSelectionElem.Count; i++)
            {
                if (m_listPoolItemSelectionElem[i] != null)
                {
                    DestroyImmediate(m_listPoolItemSelectionElem[i].gameObject);
                }
            }
            m_listPoolItemSelectionElem.Clear();
            UpdateItemSelectionList();
        }

        protected override void OnValidate()
        {
            base.OnValidate();
            UpdateItemSelectionList();
        }
#endif
    }
}