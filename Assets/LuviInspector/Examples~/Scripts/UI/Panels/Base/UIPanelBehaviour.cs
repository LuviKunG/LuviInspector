using LuviKunG.Inspector;
using UnityEngine;
using UnityEngine.EventSystems;

namespace UnityEngine.UI
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(CanvasGroup))]
    [LuviInspector]
    public abstract class UIPanelBehaviour : UIBehaviour
    {
        [Category("Panel/Components")]
        [Tooltip("The CanvasGroup component attached to this panel. It is used to control the visibility and interactivity of the panel.")]
        [SerializeField]
        private CanvasGroup m_canvasGroup = default;

        /// <summary>
        /// Gets a reference to the CanvasGroup component attached to this panel.
        /// The CanvasGroup is used to control the visibility and interactivity of the panel. By exposing it as a property, derived classes can access and modify the CanvasGroup's properties (such as alpha, interactable, and blocksRaycasts) to implement custom show/hide behavior and interactivity for the panel.
        /// </summary>
        public ref CanvasGroup canvasGroup => ref m_canvasGroup;

        [Category("Panel")]
        [Tooltip("Indicates whether this panel is currently shown. Setting this property will call the UpdateShowState method to update the panel's visibility and interactivity based on the new value.")]
        [SerializeField]
        private bool m_isShow = default;

        /// <summary>
        /// Gets or sets a value indicating whether this panel is currently shown. Setting this property will call the UpdateShowState method to update the panel's visibility and interactivity based on the new value.
        /// </summary>
        public bool isShow
        {
            get => m_isShow;
            set
            {
                if (m_isShow != value)
                {
                    m_isShow = value;
                    UpdateShowState();
                }
            }
        }

        public UIPanelBehaviour() : base()
        {
            m_isShow = true;
        }

        /// <summary>
        /// Updates the show state of this panel. This method should be implemented by derived classes to define how the panel's visibility and interactivity are updated when the isShow property changes. The playTween parameter indicates whether any transition animations should be played when updating the show state.
        /// </summary>
        /// <param name="playTween">
        /// Indicates whether any transition animations should be played when updating the show state. This parameter can be used by derived classes to determine whether to play animations or simply update the visibility and interactivity of the panel immediately.
        /// </param>
        public abstract void UpdateShowState(bool playTween = true);

        /// <summary>
        /// Sets the interactable state of this panel. This method can be called by derived classes to enable or disable user interaction with the panel. When interactable is set to false, the panel will not respond to user input, and when set to true, it will allow user interaction. The implementation of this method should update the relevant components (such as CanvasGroup) to reflect the new interactable state.
        /// </summary>
        /// <param name="value">A boolean value indicating whether the panel should be interactable (true) or not (false).</param>
        protected virtual void SetInteractable(bool value)
        {
            if (m_canvasGroup != null)
            {
                m_canvasGroup.interactable = value;
                m_canvasGroup.blocksRaycasts = value;
            }
        }

#if UNITY_EDITOR
        protected override void Reset()
        {
            base.Reset();
            m_canvasGroup = GetComponent<CanvasGroup>();
        }
        protected override void OnValidate()
        {
            base.OnValidate();
            UpdateShowState(false);
        }
#endif
    }
}