using UnityEngine;

namespace LuviKunG.Inspector.Examples
{
    /// <summary>
    /// Base data class for items in the game.
    /// It contains general properties such as item ID, name, description, pricing, and weight. Specific item types (e.g., food, weapons) can inherit from this class and add their own unique properties.
    /// </summary>
    [CreateAssetMenu(menuName = "Examples/Item Data")]
    [LuviInspector]
    [Note("This is a base class for item data. It contains general properties that are common to all items.")]
    public class ItemData : ScriptableObject
    {
        [Category("General", -1)]
        [Tooltip("Unique identifier for this item. It is recommended to use a unique string such as \"com.yourcompany.yourgame.itemname\" to avoid conflicts with other items.")]
        [SerializeField]
        private string m_itemId = default;

        /// <summary>
        /// Unique identifier for this item. It is recommended to use a unique string such as "com.yourcompany.yourgame.itemname" to avoid conflicts with other items.
        /// </summary>
        public string itemId => m_itemId;

        [Category("General", 0)]
        [Tooltip("Display name of this item. It can be used for UI display purposes and does not need to be unique.")]
        [SerializeField]
        private string m_itemName = default;

        /// <summary>
        /// Display name of this item. It can be used for UI display purposes and does not need to be unique.   
        /// </summary>
        public string itemName => m_itemName;

        [Category("General", 2)]
        [Tooltip("Description of this item. It can be used for UI display purposes and does not need to be unique.")]
        [SerializeField]
        [TextArea(3, 5)]
        private string m_itemDescription = default;

        /// <summary>
        /// Description of this item. It can be used for UI display purposes and does not need to be unique.
        /// </summary>
        public string itemDescription => m_itemDescription;

        [Category("General", 1)]
        [Tooltip("Icon representing this item. It can be used for UI display purposes.")]
        [SerializeField]
        private Sprite m_itemIcon = default;

        /// <summary>
        /// Gets the icon representing this item. It can be used for UI display purposes. The icon is a Sprite that can be assigned in the Unity Inspector, allowing for visual representation of the item in the game's user interface.
        /// </summary>
        public Sprite itemIcon => m_itemIcon;

        [Category("Properties/Pricing", 1)]
        [SerializeField]
        private bool m_canSell = default;

        /// <summary>
        /// Gets a value indicating whether this item can be sold to the player. This property returns the value of the private field m_canSell, which is serialized and can be set in the Unity Inspector. It allows other parts of the code to check if the item is available for sale based on its sellable state.
        /// </summary>
        public bool canSell => m_canSell;

#if UNITY_EDITOR
        private bool Validate_CanSell()
        {
            return m_canSell;
        }
#endif

        [Category("Properties/Pricing", 2)]
        [Tooltip("The price at which this item can be sold to the player.")]
        [DisplayCondition(nameof(Validate_CanSell))] // Use 'nameof' to reference the validation method. Using raw string isn't recommended because it can lead to errors if the method name changes and isn't updated in the string.
        [SerializeField]
        private int m_sellPrice = default;

        /// <summary>
        /// The price at which this item can be sold to the player.
        /// </summary>
        public int sellPrice => m_sellPrice;

        [Category("Properties/Pricing", 0)]
        [Tooltip("Indicates whether this item can be sold to the player.")]
        [SerializeField]
        private bool m_canBuy = default;

        /// <summary>
        /// Gets a value indicating whether this item can be purchased from the player. This property returns the value of the private field m_canBuy, which is serialized and can be set in the Unity Inspector. It allows other parts of the code to check if the item is available for purchase based on its buyable state.
        /// </summary>
        public bool canBuy => m_canBuy;

#if UNITY_EDITOR
        private bool Validate_CanBuy()
        {
            return m_canBuy;
        }
#endif

        [Category("Properties/Pricing", 1)]
        [Tooltip("The price at which this item can be purchased from the player.")]
        [DisplayCondition(nameof(Validate_CanBuy))]
        [SerializeField]
        private int m_buyPrice = default;

        /// <summary>
        /// The price at which this item can be purchased from the player.
        /// </summary>
        public int buyPrice => m_buyPrice;

        [Category("Properties")]
        [Tooltip("The weight of this item.")]
        [SerializeField]
        private int m_weight = default;

        /// <summary>
        /// The weight of this item.
        /// </summary>
        public int weight => m_weight;

#if UNITY_EDITOR
        /// <summary>
        /// UNITY_EDITOR ONLY: This method is called by Unity when the script is loaded or a value is changed in the inspector.
        /// </summary>
        /// <remarks>
        /// It is used here to ensure that the sell price, buy price, and weight of the item are not negative. If any of these values are set to a negative number, they will be reset to zero.
        /// </remarks>
        protected virtual void OnValidate()
        {
            m_sellPrice = m_sellPrice < 0 ? 0 : m_sellPrice;
            m_buyPrice = m_buyPrice < 0 ? 0 : m_buyPrice;
            m_weight = m_weight < 0 ? 0 : m_weight;
        }
#endif
    }
}
