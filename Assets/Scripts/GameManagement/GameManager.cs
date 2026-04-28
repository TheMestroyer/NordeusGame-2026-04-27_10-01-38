using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameServerClient GameServer => GameServerClient.Instance;
    void Start()
    {
        var res = GameServer.GetComponent<GameServerClient>(); 
        if (res)
        {
            res.GetAllEnemies(enemies =>
            {
                Debug.Log($"[GameManager] Retrieved {enemies.Length} enemies from the server.");
                for( int i = 0;i< enemies.Length; i++)
                {
                    var enemy = enemies[i];
                    Debug.Log($"[GameManager] Enemy {i}: {enemy.name} (Level {enemy.level}, HP: {enemy.hp}, Damage: {enemy.damage})");
                }
            }, error =>
            {
                Debug.LogError($"[GameManager] Failed to retrieve enemies: {error}");
            });
        }
    }

    void Update()
    {
        
    }
}
