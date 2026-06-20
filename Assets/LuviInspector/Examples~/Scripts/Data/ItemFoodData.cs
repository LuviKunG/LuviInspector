using UnityEngine;
using UnityEngine.Scripting;

namespace LuviKunG.Inspector.Examples
{
    [CreateAssetMenu(menuName = "Examples/Item Food Data")]
    [Note("This is a derived class for food item data. It inherits from ItemData and adds specific properties related to food items, such as health, stamina, and ripeness.")]
    public class ItemFoodData : ItemData
    {
        [Category("Properties/Foods", 1)]
        [Tooltip("Stamina value of this food item.")]
        [SerializeField]
        private int m_stamina = default;

        /// <summary>
        /// Gets the stamina value of this food item.
        /// </summary>
        public int stamina => m_stamina;

        [Category("Properties/Foods", 0)] // Set the order to 0 to make it appear above stamina in the inspector
        [Tooltip("Health value of this food item.")]
        [SerializeField]
        private int m_health = default;

        /// <summary>
        /// Gets the health value of this food item.
        /// </summary>
        public int health => m_health;

        [Category("Properties")] // Even there is no order specified, it will appear as order zero, which is above the order 1 and 2 of the other properties.
        [Tooltip("Indicates whether this food item is ripe.")]
        [SerializeField]
        private bool m_isRipe = default;

        /// <summary>
        /// Gets a value indicating whether this food item is ripe. This property returns the value of the private field m_isRipe, which is serialized and can be set in the Unity Inspector. It allows other parts of the code to check if the food item is ready for consumption or use based on its ripeness state.
        /// </summary>
        public bool isRipe => m_isRipe;

#if UNITY_EDITOR
        /// <summary>
        /// Editor button method to reset the stamina and health values of this food item to zero. This method is decorated with the [EditorButton] attribute, which allows it to be invoked from the Unity Editor's inspector. The button will only be visible when either stamina or health is greater than zero, as determined by the associated display condition method.
        /// </summary>
        [Preserve] // Always preserve this method in the build, even if it is not referenced anywhere else in the code. This is important for editor-only methods that are invoked via reflection or other means.
        [EditorButton("Reset")]
        [Note("This button will reset the stamina and health values to zero. It is only visible when either stamina or health is greater than zero.")] // Can take note to button field also.
        [Category("Properties/Foods", 2)] // Display this button after the stamina and health fields in the inspector, which have order 1 and 0 respectively.
        [DisplayCondition(nameof(Validate_FoodReset))] // Use 'nameof' to reference the validation method. Using raw string isn't recommended because it can lead to errors if the method name changes and isn't updated in the string. 
        private void Editor_FoodReset()
        {
            m_stamina = 0;
            m_health = 0;
        }

        /// <summary>
        /// Validation method for the "Reset" button in the inspector.
        /// It checks if either stamina or health is greater than zero, which determines whether the button should be displayed.
        /// </summary>
        /// <returns>
        /// True if either stamina or health is greater than zero, indicating that the "Reset" button should be shown; otherwise, false.
        /// </returns>
        private bool Validate_FoodReset()
        {
            return m_stamina > 0 || m_health > 0;
        }

        /// <remarks>
        /// This method is overridden to ensure that the stamina and health values are not negative. If
        /// either value is less than zero, it is set to zero. This validation helps maintain data integrity for the food item.
        /// </remarks>
        /// <inheritdoc cref="ItemData.OnValidate"/>
        protected override void OnValidate()
        {
            base.OnValidate();
            m_stamina = m_stamina < 0 ? 0 : m_stamina;
            m_health = m_health < 0 ? 0 : m_health;
        }
#endif
    }
}
