using UnityEngine;

public class PickupItem : MonoBehaviour, IInteractable
{
    public Item item;

    public void Interact()
    {
        if (Inventory.Instance.AddItem(item))
            Destroy(gameObject);
    }
}
