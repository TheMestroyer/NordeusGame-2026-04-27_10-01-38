using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "MoveIconMap", menuName = "Battle/Move Icon Map")]
public class MoveIconMap : ScriptableObject
{
    [System.Serializable]
    public struct Entry
    {
        public string moveName;
        public Sprite icon;
    }

    [SerializeField] private List<Entry> entries = new();

    private Dictionary<string, Sprite> _lookup;

    public Sprite GetIcon(string moveName)
    {
        if (_lookup == null)
        {
            _lookup = new();
            foreach (var e in entries)
                _lookup[e.moveName] = e.icon;
        }
        _lookup.TryGetValue(moveName, out var sprite);
        return sprite;
    }
}
