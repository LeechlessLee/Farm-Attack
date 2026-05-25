using UnityEngine;
using UnityEngine.UI;

public class InventoryUI : MonoBehaviour
{
    public Image[] slots;
    public Image[] slotBackgrounds;
    public Color normalColor = new Color(0.2f, 0.2f, 0.2f, 0.8f);
    public Color selectedColor = new Color(1f, 0.8f, 0f, 1f);

    private int selectedSlot = 0;

    void Update()
    {
        for (int i = 0; i < 5; i++)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1 + i))
            {
                selectedSlot = i;
                UpdateSelection();
            }
        }
    }

    void UpdateSelection()
    {
        for (int i = 0; i < slotBackgrounds.Length; i++)
            slotBackgrounds[i].color = i == selectedSlot ? selectedColor : normalColor;
    }

    public void Refresh()
    {
        var inv = Inventory.Instance;
        for (int i = 0; i < slots.Length; i++)
        {
            var item = inv.slots[i];
            bool hasItem = item != null && !string.IsNullOrEmpty(item.itemName);
            slots[i].sprite = hasItem ? item.icon : null;
            slots[i].color = hasItem ? Color.white : Color.clear;
        }
    }
}
