using System;
using System.Collections;
using UnityEngine;

public enum BattleState { PlayerTurn, EnemyTurn, BattleOver }

public class BattleManager : MonoBehaviour
{
    public static BattleManager Instance { get; private set; }

    [SerializeField] private BattleUnit playerUnit;
    [SerializeField] private BattleUnit enemyUnit;
    [SerializeField] private string enemyId = "GoblinWarrior";
    [SerializeField] private SpriteRenderer enemySpriteRenderer;
    [SerializeField] private EnemySpriteMap enemySpriteMap;
    [SerializeField] private BattleAnimator battleAnimator;
    [SerializeField] private ParticleSystem spawnParticles;
    [SerializeField] private MapLoader mapLoader;
    [SerializeField] private float enemyTurnDelay = 1.2f;
    [SerializeField] private float stageClearPause = 1.2f;

    public BattleState State { get; private set; }
    public event Action<BattleState> OnStateChanged;

    public BattleUnit Player => playerUnit;
    public BattleUnit Enemy => enemyUnit;

    private Vector3 _enemyOriginPos;
    private Quaternion _enemyOriginRot;

    private void Awake()
    {
        Instance = this;
        State = BattleState.EnemyTurn;
        _enemyOriginPos = enemyUnit.transform.localPosition;
        _enemyOriginRot = enemyUnit.transform.localRotation;
    }

    private void Start() => StartCoroutine(Initialize());

    private IEnumerator Initialize()
    {
        bool movesDone = false;
        bool playerDone = false;

        if (!MoveRegistry.IsReady)
            GameServerClient.Instance.GetAllMoves(
                data => { MoveRegistry.Initialize(data); movesDone = true; },
                err => { Debug.LogError(err); movesDone = true; });
        else
            movesDone = true;

        GameServerClient.Instance.GetPlayerBaseStats(
            data => { GameServerClient.ApplyPlayerData(playerUnit, data); playerDone = true; },
            err => { Debug.LogError(err); playerDone = true; });

        yield return new WaitUntil(() => movesDone && playerDone);

        if (BattleContext.Level != null)
        {
            if (mapLoader != null)
                mapLoader.Load(BattleContext.MapId);

            yield return LoadEnemy(BattleContext.CurrentStage, playEffect: false);
        }

        SetState(BattleState.PlayerTurn);
    }

    private IEnumerator LoadEnemy(GameServerClient.StageData stage, bool playEffect)
    {
        if (stage == null) yield break;

        enemyId = stage.enemyId;
        enemyUnit.transform.localPosition = _enemyOriginPos;
        enemyUnit.transform.localRotation = _enemyOriginRot;

        if (playEffect && enemySpriteRenderer != null)
            enemySpriteRenderer.enabled = false;

        bool done = false;
        GameServerClient.Instance.GetEnemyStats(stage.enemyId, BattleContext.Level.id,
            data => { GameServerClient.ApplyEnemyData(enemyUnit, data); done = true; },
            err => { Debug.LogError(err); done = true; });

        yield return new WaitUntil(() => done);

        if (enemySpriteRenderer != null && enemySpriteMap != null)
            enemySpriteRenderer.sprite = enemySpriteMap.GetSprite(stage.enemyId);

        if (playEffect && spawnParticles != null)
        {
            spawnParticles.transform.position = enemyUnit.transform.position;
            spawnParticles.Play();
            yield return new WaitForSeconds(0.45f);
        }

        if (enemySpriteRenderer != null)
            enemySpriteRenderer.enabled = true;

        BattleLog.Log($"{enemyUnit.UnitName} appeared!", BattleLog.LogType.System);

        if (playEffect) yield return new WaitForSeconds(0.55f);
    }

    public void PlayerUsedMove(Move move)
    {
        if (State != BattleState.PlayerTurn) return;
        if (!move.CanExecute(playerUnit))
        {
            BattleLog.Log($"Not enough mana for {move.Name}.", BattleLog.LogType.System);
            return;
        }
        SetState(BattleState.EnemyTurn);
        StartCoroutine(RunFullTurn(move));
    }

    private IEnumerator RunFullTurn(Move playerMove)
    {
        yield return RunMove(playerMove, playerUnit, enemyUnit, playerAttacks: true);

        if (!enemyUnit.IsAlive)
        {
            yield return new WaitForSeconds(stageClearPause);
            yield return TryAdvanceStage();
            yield break;
        }

        yield return new WaitForSeconds(enemyTurnDelay);

        Move enemyMove = null;
        bool responded = false;

        if (GameServerClient.Instance != null)
        {
            var request = new GameServerClient.BattleTurnRequest
            {
                player = new GameServerClient.UnitBattleState
                { hp = playerUnit.HP, maxHp = playerUnit.MaxHP, mana = playerUnit.Mana, maxMana = playerUnit.MaxMana },
                enemy = new GameServerClient.EnemyBattleState
                { id = enemyId, hp = enemyUnit.HP, maxHp = enemyUnit.MaxHP, mana = enemyUnit.Mana, maxMana = enemyUnit.MaxMana },
            };

            GameServerClient.Instance.PostEnemyTurn(request,
                r => { enemyMove = MoveFactory.Create(r.moveName); responded = true; },
                err => { Debug.LogWarning(err); responded = true; });

            yield return new WaitUntil(() => responded);
        }

        if (enemyMove != null)
            yield return RunMove(enemyMove, enemyUnit, playerUnit, playerAttacks: false);

        playerUnit.TickModifiers();
        enemyUnit.TickModifiers();

        if (!playerUnit.IsAlive) { SetState(BattleState.BattleOver); yield break; }

        SetState(BattleState.PlayerTurn);
    }

    private IEnumerator TryAdvanceStage()
    {
        if (BattleContext.Level != null &&
            BattleContext.StageIndex + 1 < BattleContext.Level.stages.Length)
        {
            BattleContext.StageIndex++;
            BattleLog.Log($"— Stage {BattleContext.StageIndex + 1} —", BattleLog.LogType.System);
            yield return LoadEnemy(BattleContext.CurrentStage, playEffect: true);
            SetState(BattleState.PlayerTurn);
        }
        else
        {
            BattleLog.Log("Victory! All stages cleared.", BattleLog.LogType.System);
            SetState(BattleState.BattleOver);
        }
    }

    private IEnumerator RunMove(Move move, BattleUnit user, BattleUnit target, bool playerAttacks)
    {
        var logType = playerAttacks ? BattleLog.LogType.Player : BattleLog.LogType.Enemy;
        bool isEffect = MoveRegistry.GetMoveType(move.Name) == MoveType.Effect;
        int duration = isEffect ? MoveRegistry.GetDuration(move.Name) : 0;

        string msg = isEffect && duration > 0
            ? $"{user.UnitName} used {move.Name}  ({duration} turns)."
            : $"{user.UnitName} used {move.Name}.";

        BattleLog.Log(msg, logType);

        bool isMelee = MoveRegistry.GetMoveType(move.Name) == MoveType.Melee;
        if (isMelee && battleAnimator != null)
            yield return battleAnimator.PlayMeleeAttack(playerAttacks, () => move.TryExecute(user, target));
        else
            move.TryExecute(user, target);
    }

    private void SetState(BattleState next)
    {
        State = next;
        OnStateChanged?.Invoke(next);
    }
}