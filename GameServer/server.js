const express = require("express");
const app = express();
app.use(express.json());

const progressionConfig = {
  statBuffPerLevel: {
    hp: 0.1,
    damage: 0.08,
    defense: 0.08,
    magic: 0.1,
    mana: 0.05,
  },
  xpThresholds: [0, 100, 250, 450, 700, 1000, 1400, 1900, 2500, 3200, 4000],
};

const gameData = {
  enabledMoves: [
    "Slash",
    "ShieldUp",
    "BattleCry",
    "SecondWind",
    "ShadowBolt",
    "DrainLife",
  ],

  moves: {
    Slash: {
      name: "Slash",
      manaCost: 0,
      damageType: "Physical",
      category: "BasicAttack",
      type: "Melee",
      description: "Strike the enemy for moderate physical damage.",
      duration: 0,
    },
    Bite: {
      name: "Bite",
      manaCost: 0,
      damageType: "Physical",
      category: "BasicAttack",
      type: "Melee",
      description: "Bite for moderate physical damage.",
      duration: 0,
    },
    ClawSwipe: {
      name: "Claw Swipe",
      manaCost: 0,
      damageType: "Physical",
      category: "BasicAttack",
      type: "Melee",
      description: "Swipe with claws for moderate physical damage.",
      duration: 0,
    },
    RustyBlade: {
      name: "Rusty Blade",
      manaCost: 0,
      damageType: "Physical",
      category: "BasicAttack",
      type: "Melee",
      description: "Strike with a rusted blade for moderate physical damage.",
      duration: 0,
    },
    DirtyKick: {
      name: "Dirty Kick",
      manaCost: 6,
      damageType: "Physical",
      category: "Combo",
      type: "Melee",
      description:
        "A cheap kick dealing light damage and lowering enemy defense for 2 turns.",
      duration: 0,
    },
    Headbutt: {
      name: "Headbutt",
      manaCost: 10,
      damageType: "Physical",
      category: "HeavyAttack",
      type: "Melee",
      description: "A bone-rattling headbutt dealing heavy physical damage.",
      duration: 0,
    },
    Pounce: {
      name: "Pounce",
      manaCost: 10,
      damageType: "Physical",
      category: "HeavyAttack",
      type: "Melee",
      description: "Leap at the enemy for heavy physical damage.",
      duration: 0,
    },
    DrainLife: {
      name: "Drain Life",
      manaCost: 12,
      damageType: "Magic",
      category: "Sustain",
      type: "Melee",
      description:
        "Drain the enemy's life for light magic damage, healing yourself by the same amount.",
      duration: 0,
    },
    ManaDrain: {
      name: "Mana Drain",
      manaCost: 12,
      damageType: "Magic",
      category: "Debuff",
      type: "Melee",
      description:
        "Drain the enemy's mana for light magic damage and steal their mana.",
      duration: 0,
    },
    ShadowBolt: {
      name: "Shadow Bolt",
      manaCost: 20,
      damageType: "Magic",
      category: "MagicAttack",
      type: "Ranged",
      description: "Hurl a bolt of shadow energy for heavy magic damage.",
      duration: 0,
    },
    WebThrow: {
      name: "Web Throw",
      manaCost: 10,
      damageType: "Physical",
      category: "Debuff",
      type: "Ranged",
      description:
        "Throw a web for light physical damage and lower enemy defense for 2 turns.",
      duration: 0,
    },
    FlameBreath: {
      name: "Flame Breath",
      manaCost: 25,
      damageType: "Magic",
      category: "AOE",
      type: "Ranged",
      description: "Breathe fire for heavy magic damage.",
      duration: 0,
    },
    Firebolt: {
      name: "Firebolt",
      manaCost: 15,
      damageType: "Magic",
      category: "MagicAttack",
      type: "Ranged",
      description: "Launch a firebolt for moderate magic damage.",
      duration: 0,
    },
    ShieldUp: {
      name: "Shield Up",
      manaCost: 8,
      damageType: "None",
      category: "Buff",
      type: "Effect",
      description: "Raise your defense by 50% for 2 turns.",
      duration: 2,
    },
    BattleCry: {
      name: "Battle Cry",
      manaCost: 8,
      damageType: "None",
      category: "Buff",
      type: "Effect",
      description: "Boost your attack by 50% for 2 turns.",
      duration: 2,
    },
    Skitter: {
      name: "Skitter",
      manaCost: 8,
      damageType: "None",
      category: "Utility",
      type: "Effect",
      description: "Move defensively, raising your defense by 50% for 2 turns.",
      duration: 2,
    },
    Frenzy: {
      name: "Frenzy",
      manaCost: 8,
      damageType: "None",
      category: "Buff",
      type: "Effect",
      description: "Enter a frenzy, boosting attack by 50% for 2 turns.",
      duration: 2,
    },
    Intimidate: {
      name: "Intimidate",
      manaCost: 8,
      damageType: "None",
      category: "Debuff",
      type: "Effect",
      description: "Intimidate the enemy, halving their attack for 2 turns.",
      duration: 2,
    },
    DragonScales: {
      name: "Dragon Scales",
      manaCost: 10,
      damageType: "None",
      category: "Buff",
      type: "Effect",
      description: "Harden your scales, raising defense by 50% for 2 turns.",
      duration: 2,
    },
    HexShield: {
      name: "Hex Shield",
      manaCost: 10,
      damageType: "None",
      category: "Buff",
      type: "Effect",
      description: "Conjure a hex shield, raising defense by 50% for 2 turns.",
      duration: 2,
    },
    ArcaneSurge: {
      name: "Arcane Surge",
      manaCost: 10,
      damageType: "None",
      category: "Buff",
      type: "Effect",
      description: "Channel arcane energy, boosting magic by 50% for 2 turns.",
      duration: 2,
    },
    Curse: {
      name: "Curse",
      manaCost: 12,
      damageType: "Magic",
      category: "Debuff",
      type: "Effect",
      description: "Curse the enemy, halving their attack for 2 turns.",
      duration: 2,
    },
    SecondWind: {
      name: "Second Wind",
      manaCost: 15,
      damageType: "None",
      category: "Heal",
      type: "Effect",
      description: "Recover HP based on your magic stat.",
      duration: 0,
    },
    DarkPact: {
      name: "Dark Pact",
      manaCost: 0,
      damageType: "None",
      category: "HPCost",
      type: "Effect",
      description:
        "Sacrifice 15% of your max HP to boost magic by 50% for 2 turns.",
      duration: 2,
    },
  },

  enemies: {
    Witch: {
      id: "Witch",
      name: "Witch",
      hp: 100,
      damage: 15,
      defense: 5,
      magic: 18,
      mana: 60,
      manaRegen: 8,
      xpReward: 30,
      moves: ["Slash", "ShadowBolt", "Curse", "HexShield", "DrainLife"],
    },
    GiantSpider: {
      id: "GiantSpider",
      name: "Giant Spider",
      hp: 120,
      damage: 20,
      defense: 8,
      magic: 8,
      mana: 50,
      manaRegen: 6,
      xpReward: 35,
      moves: ["Bite", "WebThrow", "Skitter", "Pounce", "Frenzy"],
    },
    Dragon: {
      id: "Dragon",
      name: "Dragon",
      hp: 300,
      damage: 50,
      defense: 15,
      magic: 30,
      mana: 100,
      manaRegen: 10,
      xpReward: 100,
      moves: ["Slash", "FlameBreath", "DragonScales", "Intimidate", "Headbutt"],
    },
    GoblinWarrior: {
      id: "GoblinWarrior",
      name: "Goblin Warrior",
      hp: 80,
      damage: 12,
      defense: 4,
      magic: 5,
      mana: 40,
      manaRegen: 5,
      xpReward: 25,
      moves: ["Slash", "DirtyKick", "Headbutt", "BattleCry", "RustyBlade"],
    },
    GoblinMage: {
      id: "GoblinMage",
      name: "Goblin Mage",
      hp: 70,
      damage: 8,
      defense: 3,
      magic: 18,
      mana: 60,
      manaRegen: 8,
      xpReward: 20,
      moves: ["Slash", "Firebolt", "ArcaneSurge", "ManaDrain", "Curse"],
    },
  },

  player: {
    id: "player",
    name: "Hero",
    hp: 100,
    damage: 15,
    defense: 10,
    magic: 15,
    mana: 100,
    manaRegen: 5,
    startUnlockedMoves: ["Slash"],
  },
  levels: [
    {
      id: 1,
      name: "Goblin Camp",
      mapId: "Forest",
      xpReward: 300,
      stages: [
        { stage: 1, enemyId: "GoblinWarrior", enemyLevel: 1 },
        { stage: 2, enemyId: "GoblinMage", enemyLevel: 1 },
        { stage: 3, enemyId: "GoblinWarrior", enemyLevel: 2 },
      ],
    },
    {
      id: 2,
      name: "Haunted Forest",
      mapId: "Dark_Forest",
      xpReward: 600,
      stages: [
        { stage: 1, enemyId: "GoblinWarrior", enemyLevel: 2 },
        { stage: 2, enemyId: "Witch", enemyLevel: 2 },
        { stage: 3, enemyId: "Witch", enemyLevel: 3 },
      ],
    },
    {
      id: 3,
      name: "Spider Cavern",
      mapId: "Dark_Forest",
      xpReward: 1200,
      stages: [
        { stage: 1, enemyId: "GoblinMage", enemyLevel: 3 },
        { stage: 2, enemyId: "GiantSpider", enemyLevel: 3 },
        { stage: 3, enemyId: "GiantSpider", enemyLevel: 4 },
      ],
    },
    {
      id: 4,
      name: "Dragon's Lair",
      mapId: "Dungeon",
      xpReward: 2500,
      stages: [
        { stage: 1, enemyId: "GoblinWarrior", enemyLevel: 4 },
        { stage: 2, enemyId: "GoblinMage", enemyLevel: 4 },
        { stage: 3, enemyId: "Witch", enemyLevel: 5 },
        { stage: 4, enemyId: "Dragon", enemyLevel: 6 },
      ],
    },
  ],
};

const enemyAIConfig = {
  regular: { Melee: 40, Ranged: 30, Effect: 30 },
  lead: { Melee: 15, Ranged: 15, Effect: 70 },
  playerLow: { Melee: 50, Ranged: 35, Effect: 15 },
  enemyLow: { Melee: 10, Ranged: 10, Effect: 80 },
};

function xpToLevel(xp) {
  const thresholds = progressionConfig.xpThresholds;
  let level = 1;
  for (let i = 1; i < thresholds.length; i++) {
    if (xp >= thresholds[i]) level = i + 1;
    else break;
  }
  return Math.min(level, thresholds.length);
}

function applyLevelBuffs(stats, level) {
  if (level <= 1) return { ...stats };
  const buffs = progressionConfig.statBuffPerLevel;
  const mult = level - 1;
  const buffed = { ...stats };
  for (const [key, rate] of Object.entries(buffs)) {
    if (buffed[key] !== undefined)
      buffed[key] = Math.round(buffed[key] * (1 + rate * mult));
  }
  return buffed;
}

function determineBattleState(player, enemy) {
  if (player.hp / player.maxHp <= 0.3) return "playerLow";
  if (enemy.hp / enemy.maxHp <= 0.3) return "enemyLow";
  if (player.hp * 2 <= enemy.hp) return "lead";
  return "regular";
}

function weightedPick(weights) {
  const keys = Object.keys(weights);
  const total = keys.reduce((s, k) => s + weights[k], 0);
  let r = Math.random() * total;
  for (const k of keys) {
    r -= weights[k];
    if (r <= 0) return k;
  }
  return keys[0];
}

function selectEnemyMove(enemyData, currentMana, state) {
  const weights = enemyAIConfig[state];
  const byType = { Melee: [], Ranged: [], Effect: [] };
  for (const key of enemyData.moves) {
    const move = gameData.moves[key];
    if (!move || !byType[move.type]) continue;
    byType[move.type].push({ name: move.name, manaCost: move.manaCost });
  }
  for (let attempt = 0; attempt < 10; attempt++) {
    const type = weightedPick(weights);
    const affordable = byType[type].filter((m) => m.manaCost <= currentMana);
    if (affordable.length > 0)
      return affordable[Math.floor(Math.random() * affordable.length)].name;
  }
  const anyAffordable = enemyData.moves
    .map((k) => gameData.moves[k])
    .filter((m) => m && m.manaCost <= currentMana);
  if (anyAffordable.length > 0)
    return anyAffordable[Math.floor(Math.random() * anyAffordable.length)].name;
  return gameData.moves[enemyData.moves[0]].name;
}

// Maps the enemy's internal move keys (e.g. "DirtyKick") to display names ("Dirty Kick")
// for client responses, while leaving the source data untouched so AI lookups still work.
function enemyResponse(enemy) {
  return {
    ...enemy,
    moves: enemy.moves.map((k) => gameData.moves[k]?.name || k),
  };
}

app.get("/progression", (req, res) => res.json(progressionConfig));
app.patch("/progression", (req, res) => {
  if (req.body.statBuffPerLevel)
    Object.assign(
      progressionConfig.statBuffPerLevel,
      req.body.statBuffPerLevel,
    );
  if (req.body.xpThresholds)
    progressionConfig.xpThresholds = req.body.xpThresholds;
  res.json(progressionConfig);
});

app.get("/moves", (req, res) =>
  res.json({ items: Object.values(gameData.moves) }),
);

app.get("/moves/enabled", (req, res) => {
  const items = gameData.enabledMoves
    .map((name) => gameData.moves[name])
    .filter(Boolean);
  res.json({ items });
});

app.get("/moves/:name", (req, res) => {
  const move = gameData.moves[req.params.name];
  move ? res.json(move) : res.status(404).json({ error: "Move not found" });
});

app.get("/enemies", (req, res) =>
  res.json({ items: Object.values(gameData.enemies).map(enemyResponse) }),
);

app.get("/enemies/:id", (req, res) => {
  const enemy = gameData.enemies[req.params.id];
  enemy
    ? res.json(enemyResponse(enemy))
    : res.status(404).json({ error: "Enemy not found" });
});

app.get("/enemies/:id/stats", (req, res) => {
  const enemy = gameData.enemies[req.params.id];
  if (!enemy) return res.status(404).json({ error: "Enemy not found" });
  const level = Math.max(1, parseInt(req.query.level) || 1);
  res.json({ ...enemyResponse(applyLevelBuffs(enemy, level)), level });
});

app.get("/player/base-stats", (req, res) => res.json(gameData.player));

app.get("/player/stats", (req, res) => {
  const xp = Math.max(0, parseInt(req.query.xp) || 0);
  const level = xpToLevel(xp);
  const thresholds = progressionConfig.xpThresholds;
  const xpForNextLevel = level < thresholds.length ? thresholds[level] : null;
  res.json({
    ...applyLevelBuffs(gameData.player, level),
    xp,
    level,
    xpForNextLevel,
  });
});

app.get("/levels", (req, res) => res.json({ items: gameData.levels }));

app.get("/levels/:id", (req, res) => {
  const lvl = gameData.levels.find((l) => l.id === Number(req.params.id));
  lvl ? res.json(lvl) : res.status(404).json({ error: "Level not found" });
});

app.get("/levels/:id/full", (req, res) => {
  const lvl = gameData.levels.find((l) => l.id === Number(req.params.id));
  if (!lvl) return res.status(404).json({ error: "Level not found" });
  const stages = lvl.stages.map((stage) => {
    const enemy = gameData.enemies[stage.enemyId];
    if (!enemy) return stage;
    const enemyLevel = Math.max(1, stage.enemyLevel || 1);
    return {
      ...stage,
      enemy: {
        ...enemyResponse(applyLevelBuffs(enemy, enemyLevel)),
        level: enemyLevel,
      },
    };
  });
  res.json({ ...lvl, stages });
});

app.post("/battle/enemy-turn", (req, res) => {
  const { player, enemy } = req.body;
  if (!player || !enemy)
    return res.status(400).json({ error: "Missing player or enemy data" });
  const enemyData = gameData.enemies[enemy.id];
  if (!enemyData)
    return res.status(404).json({ error: `Enemy not found: ${enemy.id}` });
  const state = determineBattleState(player, enemy);
  const moveName = selectEnemyMove(enemyData, enemy.mana, state);
  res.json({ moveName, state });
});

app.listen(3000, () =>
  console.log("Game server running on http://localhost:3000"),
);
