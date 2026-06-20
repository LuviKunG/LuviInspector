# Luvi Inspector

An alternative inspector for Unity 6+, inspired by Unreal Engine's `UPROPERTY` macro. Apply a single attribute to a class and use a small set of attributes to group fields into collapsible categories, override labels, add editor buttons, conditionally show or hide fields, and annotate them with help notes.

---

## Requirements

- Unity 6 or later

---

## Installation

### via manifest.json

Navigate to your project's `Packages` folder and open `manifest.json` in a text editor. Add the following entry inside `"dependencies"`:

**Pinned release** — use a specific version tag:

```json
{
  "dependencies": {
    "com.luvikung.luviinspector": "https://github.com/LuviKunG/LuviInspector.git#1.0.0"
  }
}
```

**Latest** — always tracks the `upm` branch:

```json
{
  "dependencies": {
    "com.luvikung.luviinspector": "https://github.com/LuviKunG/LuviInspector.git#upm"
  }
}
```

### via Package Manager (Unity 2019.3+)

1. Open **Window → Package Manager**.
2. Click the **+** button in the top-left corner and choose **Add package from git URL…**
3. Paste one of the URLs below and click **Add**:

**Pinned release:**

```text
https://github.com/LuviKunG/LuviInspector.git#1.0.0
```

**Latest:**

```text
https://github.com/LuviKunG/LuviInspector.git#upm
```

---

## Quick Start

```csharp
using UnityEngine;
using LuviKunG.Inspector;

[CreateAssetMenu(menuName = "Data/Item")]
[LuviInspector]
[Note("Base item data. Extend this class for specific item types.")]
public class ItemData : ScriptableObject
{
    [Category("General", order: 0)]
    public string itemName;

    [Category("General", order: 1)]
    [DisplayName("Item Description")]
    [TextArea(3, 5)]
    public string itemDescription;

    [Category("Pricing", order: 0)]
    public bool canSell;

#if UNITY_EDITOR
    private bool CanSell() => canSell;
#endif

    [Category("Pricing", order: 1)]
    [DisplayCondition(nameof(CanSell))]
    public int sellPrice;

#if UNITY_EDITOR
    [EditorButton("Reset Pricing")]
    [Category("Pricing", order: 2)]
    private void ResetPricing() { canSell = false; sellPrice = 0; }
#endif
}
```

---

## Attributes

### `[LuviInspector]`

**Target:** class only

Opts a `MonoBehaviour` or `ScriptableObject` class into the custom inspector. Classes without this attribute continue to use Unity's default inspector.

```csharp
[LuviInspector]
public class MyComponent : MonoBehaviour { }
```

---

### `[Category(string category, int order = 0)]`

**Target:** field, method

Groups a field or button into a named collapsible foldout. Use `/` to create nested sub-categories. The `order` value controls the display order within the category — lower values appear first. Fields without `[Category]`, or with a null/empty category, render flat above all foldouts; `order` still applies to them.

Category foldouts default to expanded and their state persists across reselection and play mode via `SessionState`. Each sub-level is tracked independently.

```csharp
// Flat field, ordered before other flat fields
[Category(null, order: 0)]
public int flatValue;

// Top-level category
[Category("Combat", order: 0)]
public float attackPower;

// Sub-category
[Category("Combat/Melee", order: 1)]
public float swingSpeed;

// Deep sub-category
[Category("Combat/Melee/Finisher", order: 0)]
public float finisherMultiplier;
```

---

### `[DisplayName(string name)]`

**Target:** field only

Overrides the label shown next to the field in the inspector. Without this attribute the label falls back to Unity's nicified variable name.

```csharp
[DisplayName("Max Hit Points")]
public float maxHp;
```

---

### `[Note(string message)]`

**Target:** class, field, method

Displays an informational help box in the inspector. Where the box appears depends on the target:

- **Class** — shown at the very top of the inspector, above all fields and foldouts.
- **Field** — shown directly above the field.
- **`[EditorButton]` method** — shown directly above the button.

```csharp
// Class-level note
[LuviInspector]
[Note("Base item data. Contains properties common to all items.")]
public class ItemData : ScriptableObject
{
    // Field-level note
    [Note("Must be greater than zero. Clamped automatically in OnValidate.")]
    [Category("Settings")]
    public int spawnCount = 1;

#if UNITY_EDITOR
    // Method-level note (shown above the button)
    [EditorButton("Reset Spawn Count")]
    [Note("Resets spawn count back to 1.")]
    [Category("Settings")]
    private void ResetSpawnCount() => spawnCount = 1;
#endif
}
```

---

### `[DisplayCondition(string value)]`

**Target:** field, method

Shows or hides a field (or an `[EditorButton]` method) based on the return value of a **private `bool`-returning method** on the same class. Pass the method name as the string — use `nameof()` to avoid hard-coded strings that break on rename. Prefix the name with `!` to invert the condition.

```csharp
public bool canSell;

#if UNITY_EDITOR
private bool CanSell() => canSell;
#endif

// Visible only when CanSell() returns true
[DisplayCondition(nameof(CanSell))]
public int sellPrice;

// Visible only when CanSell() returns false
[DisplayCondition("!" + nameof(CanSell))]
public string noSellReason;
```

Can also be applied to `[EditorButton]` methods:

```csharp
#if UNITY_EDITOR
[EditorButton("Reset Food Stats")]
[Note("Resets health and stamina to zero. Only visible when either value is non-zero.")]
[DisplayCondition(nameof(HasNonZeroStats))]
private void Editor_ResetFoodStats() { health = 0; stamina = 0; }

private bool HasNonZeroStats() => health > 0 || stamina > 0;
#endif
```

Works inside categories. If every item in a category is hidden by its condition, the category foldout header is also hidden automatically.

> Condition methods are only evaluated in the Unity Editor. Wrap them in `#if UNITY_EDITOR` to exclude them from runtime builds.
>
> If the referenced method does not exist or does not return `bool`, the field is shown and a warning is logged to the Console.

---

### `[EditorButton(string name, int order = 0)]`

**Target:** parameterless instance methods only

Renders a clickable button in the inspector. The button invokes the method on all currently selected objects when clicked. Use `[Category]` on the same method to place the button inside a foldout alongside fields.

```csharp
// Flat button — rendered above all foldouts
[EditorButton("Reset All Stats")]
private void ResetStats() { /* ... */ }

// Button inside a category, ordered before other items
[EditorButton("Apply Damage")]
[Category("Combat", order: 0)]
private void ApplyTestDamage() => Debug.Log("Damage applied.");
```

Combine with `[Note]` and `[DisplayCondition]` for context and conditional visibility:

```csharp
[EditorButton("Reset")]
[Note("Resets health and stamina to zero.")]
[Category("Properties/Foods", order: 2)]
[DisplayCondition(nameof(Validate_FoodReset))]
private void Editor_FoodReset() { m_stamina = 0; m_health = 0; }

private bool Validate_FoodReset() => m_stamina > 0 || m_health > 0;
```

> Methods with parameters are skipped. A warning is logged to the Console if a decorated method has parameters.

---

## Unity Attribute Support

| Attribute | Behaviour |
| --- | --- |
| `[HideInInspector]` | Field is hidden from the inspector. Still serialized. |
| `[NonSerialized]` | Field is excluded from serialization and never appears. |
| `[Tooltip(string)]` | Tooltip shown on hover. Handled automatically by `PropertyField` — no extra work needed. |
| Custom `PropertyDrawer` | Fully supported. `PropertyField` delegates to any registered drawer. |

> [!CAUTION]
> `[Header]` and `[Space]` may break the inspector display when used alongside Luvi Inspector attributes.

---

## Ordering Rules

Order is evaluated independently at each category level. A field in `"Combat"` with `order: 0` and a button in `"Combat"` with `order: 1` will render in that sequence inside the `"Combat"` foldout regardless of their declaration order in the source file.

```csharp
[EditorButton("Validate")]
[Category("Settings", order: 0)]   // button renders first
private void Validate() { }

[Category("Settings", order: 1)]   // field renders second
public string configPath;

[Category("Settings", order: 2)]   // field renders third
public bool isValid;
```

---

## Multi-Object Editing

Multi-object editing is supported for both `MonoBehaviour` and `ScriptableObject`. Select multiple objects of the same type and the inspector will show mixed-value indicators automatically through Unity's serialized property system.

---

## Namespace

All attributes live in the `LuviKunG.Inspector` namespace.

```csharp
using LuviKunG.Inspector;
```

---

## License

[![License: CC BY-NC-ND 4.0](https://img.shields.io/badge/License-CC%20BY--NC--ND%204.0-lightgrey.svg)](https://creativecommons.org/licenses/by-nc-nd/4.0/)

Copyright (c) 2026 Thanut Panichyotai (@LuviKunG)

This project is licensed under the **Creative Commons Attribution-NonCommercial-NoDerivatives 4.0 International** license.

- You **may** clone and use this package in your projects.
- You **may not** modify, adapt, or create derivative works.
- You **may not** use this package for commercial purposes.
- You **may not** redistribute or resell this package.

See [LICENSE.md](LICENSE.md) for full details.
