public static class BattleContext
{
    public static GameServerClient.LevelData Level;
    public static int StageIndex;

    public static GameServerClient.StageData CurrentStage =>
        Level?.stages != null && StageIndex < Level.stages.Length
            ? Level.stages[StageIndex] : null;

    public static string MapId => Level?.mapId ?? "";
}