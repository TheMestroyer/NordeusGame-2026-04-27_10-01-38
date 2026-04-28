using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "MapRegistry", menuName = "Battle/Map Registry")]
public class MapRegistry : ScriptableObject
{
    [System.Serializable]
    public struct Entry
    {
        public string mapId;
        public GameObject prefab;
    }

    [SerializeField] private List<Entry> entries = new();
    private Dictionary<string, GameObject> _lookup;

    public GameObject GetPrefab(string mapId)
    {
        if (_lookup == null)
        {
            _lookup = new();
            foreach (var e in entries)
                _lookup[e.mapId] = e.prefab;
        }
        _lookup.TryGetValue(mapId, out var prefab);
        return prefab;
    }
}