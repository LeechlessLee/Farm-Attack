using UnityEngine;

public class Inventory : MonoBehaviour
{
    public static Inventory Instance;

    public Item[] slots = new Item[5];
    public InventoryUI ui;

    void Awake()
    {
        Instance = this;
    }

    void Update()
    {
        for (int i = 0; i < 5; i++)
            if (Input.GetKeyDown(KeyCode.Alpha1 + i))
                UseSlot(i);
    }

    bool IsEmpty(Item item) => item == null || string.IsNullOrEmpty(item.itemName);

    public bool AddItem(Item item)
    {
        for (int i = 0; i < slots.Length; i++)
        {
            if (IsEmpty(slots[i]))
            {
                slots[i] = item;
                ui?.Refresh();
                return true;
            }
        }
        return false;
    }

    void UseSlot(int index)
    {
        if (IsEmpty(slots[index])) return;

        var item = slots[index];
        if (item.isWeapon) return;

        FindFirstObjectByType<PlayerHealth>()?.Heal(item.healAmount);
        slots[index] = null;
        ui?.Refresh();
    }

    public bool HasWeapon()
    {
        foreach (var slot in slots)
            if (!IsEmpty(slot) && slot.isWeapon)
                return true;
        return false;
    }
}
