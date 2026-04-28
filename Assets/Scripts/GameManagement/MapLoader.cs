using UnityEngine;

public class MapLoader : MonoBehaviour
{
    [SerializeField] private MapRegistry registry;
    [SerializeField] private Transform backgroundRoot;

    private GameObject _current;

    public void Load(string mapId)
    {
        if (_current != null)
            Destroy(_current);

        var prefab = registry.GetPrefab(mapId);
        if (prefab == null)
        {
            Debug.LogWarning($"[MapLoader] No prefab found for mapId '{mapId}'.");
            return;
        }

        _current = Instantiate(prefab, backgroundRoot);
        _current.transform.localPosition = Vector3.zero;
    }
}