using System;
using System.Collections.Generic;
using UnityEngine;

// Everything the player carries: regular trash, metal trash, Juns and unique items.
public class PlayerResources : MonoBehaviour
{
    [Header("Storage limits")]
    public int trashCapacity = 20;
    public int metalCapacity = 10;
    public int inventorySlots = 4;

    [Header("Juns per piece (conversion rates)")]
    public int junsPerTrash = 2;
    public int junsPerMetal = 4;
    public int junsPerUniqueItem = 10;

    [Header("Current amounts")]
    public int trash;
    public int metal;
    public int juns;

    [Header("Collected over the whole playthrough (shown on the meters at spawn)")]
    public int lifetimeTrash;
    public int lifetimeMetal;

    [Header("Unique items in the inventory")]
    public List<ItemData> items = new List<ItemData>();

    // The UI listens to this event, so it only redraws when something actually changes
    public event Action Changed;
    public void NotifyChanged() { Changed?.Invoke(); }

    public bool HasSpaceFor(bool isMetal)
    {
        return isMetal ? metal < metalCapacity : trash < trashCapacity;
    }

    public void AddTrash(bool isMetal)
    {
        if (isMetal) { metal++; lifetimeMetal++; }
        else { trash++; lifetimeTrash++; }
        NotifyChanged();
    }

    // On death: carried trash and metal are lost (Juns and items are kept)
    public void LoseCarriedTrash()
    {
        trash = 0;
        metal = 0;
        NotifyChanged();
    }

    // J = (N1 * R1) + (N2 * R2)  ->  regular trash * rate + metal trash * rate
    public int ConvertTrashToJuns()
    {
        int earned = trash * junsPerTrash + metal * junsPerMetal;
        juns += earned;
        trash = 0;
        metal = 0;
        NotifyChanged();
        return earned;
    }

    public bool InventoryFull => items.Count >= inventorySlots;

    public bool TryAddItem(ItemData item)
    {
        if (InventoryFull) return false;
        items.Add(item);
        NotifyChanged();
        return true;
    }

    public void RecycleItem(ItemData item)
    {
        if (!items.Remove(item)) return;
        juns += junsPerUniqueItem;
        NotifyChanged();
    }

    public bool TrySpend(int amount)
    {
        if (juns < amount) return false;
        juns -= amount;
        NotifyChanged();
        return true;
    }
}
