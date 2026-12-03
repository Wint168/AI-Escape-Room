using System;
using System.Collections.Generic;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    public static Inventory Instance { get; private set; }

    [Serializable]
    public class Entry
    {
        public string id;
        public string name;
    }

    public readonly List<Entry> Items = new List<Entry>();
    public event Action OnChanged;

    void Awake()
    {
        Instance = this;
    }

    public void Add(string id, string displayName)
    {
        Items.Add(new Entry { id = id, name = displayName });
        OnChanged?.Invoke();
    }

    public bool Has(string id)
    {
        return Items.Exists(i => i.id == id);
    }
}