using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "EnemySpriteMap", menuName = "Battle/Enemy Sprite Map")]
public class EnemySpriteMap : ScriptableObject
{
    [System.Serializable]
    public struct Entry
    {
        public string enemyId;
        public Sprite sprite;
    }

    [SerializeField] private List<Entry> entries = new();
    private Dictionary<string, Sprite> _lookup;

    public Sprite GetSprite(string enemyId)
    {
        if (_lookup == null)
        {
            _lookup = new();
            foreach (var e in entries) _lookup[e.enemyId] = e.sprite;
        }
        _lookup.TryGetValue(enemyId, out var s);
        return s;
    }
}