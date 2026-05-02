using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public class GameServerClient : MonoBehaviour
{
    [SerializeField] private string serverUrl = "http://localhost:3000";

    public static GameServerClient Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null) { Instance = this; DontDestroyOnLoad(gameObject); }
        else Destroy(gameObject);
    }

    [Serializable]
    public class MoveData
    {
        public string name;
        public int manaCost;
        public string damageType;
        public string category;
        public string type;
        public string description;
        public int duration;
    }

    [Serializable]
    public class EnemyData
    {
        public string id;
        public string name;
        public int hp;
        public int damage;
        public int defense;
        public int magic;
        public int mana;
        public int manaRegen;
        public int xpReward;
        public string[] moves;
        public int level;
    }

    [Serializable]
    public class PlayerData
    {
        public string id;
        public string name;
        public int hp;
        public int damage;
        public int defense;
        public int magic;
        public int mana;
        public int manaRegen;
        public string[] startUnlockedMoves;
        public int xp;
        public int level;
        public int xpForNextLevel;
    }

    [Serializable]
    public class StageData
    {
        public int stage;
        public string enemyId;
        public int enemyLevel;
        public EnemyData enemy;
    }

    [Serializable]
    public class LevelData
    {
        public int id;
        public string name;
        public string mapId;
        public int xpReward;
        public StageData[] stages;
    }

    [Serializable]
    public class StatBuffsPerLevel
    {
        public float hp;
        public float damage;
        public float defense;
        public float magic;
        public float mana;
    }

    [Serializable]
    public class ProgressionData
    {
        public StatBuffsPerLevel statBuffPerLevel;
        public int[] xpThresholds;
    }

    [Serializable]
    public class UnitBattleState
    {
        public int hp;
        public int maxHp;
        public int mana;
        public int maxMana;
    }

    [Serializable]
    public class EnemyBattleState : UnitBattleState
    {
        public string id;
    }

    [Serializable]
    public class BattleTurnRequest
    {
        public UnitBattleState player;
        public EnemyBattleState enemy;
    }

    [Serializable]
    public class EnemyTurnResponse
    {
        public string moveName;
        public string state;
    }

    public struct LevelUpResult
    {
        public bool leveledUp;
        public int newLevel;
    }

    [Serializable] private class MoveList { public MoveData[] items; }
    [Serializable] private class EnemyList { public EnemyData[] items; }
    [Serializable] private class LevelList { public LevelData[] items; }

    private IEnumerator GetRequest<T>(string path, Action<T> onSuccess, Action<string> onError)
    {
        using var req = UnityWebRequest.Get(serverUrl + path);
        yield return req.SendWebRequest();
        if (req.result != UnityWebRequest.Result.Success)
        { onError?.Invoke($"[GameServerClient] {req.error} — {path}"); yield break; }
        onSuccess?.Invoke(JsonUtility.FromJson<T>(req.downloadHandler.text));
    }

    private IEnumerator PostRequest<TResponse>(string path, string json, Action<TResponse> onSuccess, Action<string> onError)
    {
        using var req = new UnityWebRequest(serverUrl + path, "POST");
        req.uploadHandler = new UploadHandlerRaw(System.Text.Encoding.UTF8.GetBytes(json));
        req.downloadHandler = new DownloadHandlerBuffer();
        req.SetRequestHeader("Content-Type", "application/json");
        yield return req.SendWebRequest();
        if (req.result != UnityWebRequest.Result.Success)
        { onError?.Invoke($"[GameServerClient] {req.error} — {path}"); yield break; }
        onSuccess?.Invoke(JsonUtility.FromJson<TResponse>(req.downloadHandler.text));
    }

    public void GetAllMoves(Action<MoveData[]> onSuccess, Action<string> onError = null)
        => StartCoroutine(GetRequest<MoveList>("/moves", r => onSuccess(r.items), onError));

    public void GetEnabledMoves(Action<MoveData[]> onSuccess, Action<string> onError = null)
        => StartCoroutine(GetRequest<MoveList>("/moves/enabled", r => onSuccess(r.items), onError));

    public void GetMove(string moveName, Action<MoveData> onSuccess, Action<string> onError = null)
        => StartCoroutine(GetRequest<MoveData>("/moves/" + moveName, onSuccess, onError));

    public void GetAllEnemies(Action<EnemyData[]> onSuccess, Action<string> onError = null)
        => StartCoroutine(GetRequest<EnemyList>("/enemies", r => onSuccess(r.items), onError));

    public void GetEnemy(string enemyId, Action<EnemyData> onSuccess, Action<string> onError = null)
        => StartCoroutine(GetRequest<EnemyData>("/enemies/" + enemyId, onSuccess, onError));

    public void GetEnemyStats(string enemyId, int level, Action<EnemyData> onSuccess, Action<string> onError = null)
        => StartCoroutine(GetRequest<EnemyData>($"/enemies/{enemyId}/stats?level={level}", onSuccess, onError));

    public void GetPlayerBaseStats(Action<PlayerData> onSuccess, Action<string> onError = null)
        => StartCoroutine(GetRequest<PlayerData>("/player/base-stats", onSuccess, onError));

    public void GetPlayerStats(int xp, Action<PlayerData> onSuccess, Action<string> onError = null)
        => StartCoroutine(GetRequest<PlayerData>($"/player/stats?xp={xp}", onSuccess, onError));

    public void GetAllLevels(Action<LevelData[]> onSuccess, Action<string> onError = null)
        => StartCoroutine(GetRequest<LevelList>("/levels", r => onSuccess(r.items), onError));

    public void GetLevel(int levelId, Action<LevelData> onSuccess, Action<string> onError = null)
        => StartCoroutine(GetRequest<LevelData>("/levels/" + levelId, onSuccess, onError));

    public void GetLevelFull(int levelId, Action<LevelData> onSuccess, Action<string> onError = null)
        => StartCoroutine(GetRequest<LevelData>("/levels/" + levelId + "/full", onSuccess, onError));

    public void GetProgression(Action<ProgressionData> onSuccess, Action<string> onError = null)
        => StartCoroutine(GetRequest<ProgressionData>("/progression", onSuccess, onError));

    public void PostEnemyTurn(BattleTurnRequest request, Action<EnemyTurnResponse> onSuccess, Action<string> onError = null)
        => StartCoroutine(PostRequest<EnemyTurnResponse>("/battle/enemy-turn", JsonUtility.ToJson(request), onSuccess, onError));

    public static void ApplyEnemyData(BattleUnit unit, EnemyData data)
        => unit.Initialize(data.name, data.hp, data.mana, data.damage, data.defense, data.magic);

    public static void ApplyPlayerData(BattleUnit unit, PlayerData data)
        => unit.Initialize(data.name, data.hp, data.mana, data.damage, data.defense, data.magic);
}