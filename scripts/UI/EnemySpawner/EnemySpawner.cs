using System.Collections.Generic;
using Godot;

public partial class EnemySpawner : Node
{
    [Export] private PackedScene EnemyScene;
    [Export] private Control SlotsContainer;
    [Export] private CombatantStats MonkeStats;
    [Export] private CombatantStats MonkeButBiggerStats;
    [Export] private CombatantStats ThiefStats;

    private readonly List<Combatant> _spawnedEnemies = new();
    public IReadOnlyList<Combatant> SpawnedEnemies => _spawnedEnemies;
    
    
    public void SpawnEncounter(EncounterDefinition encounter)
    {
        GD.Print($"SpawnEncounter called for section {encounter?.Section}");
        ClearEncounter();

        if (encounter == null)
            return;

        foreach (EnemySpawnDefinition spawn in encounter.Enemies)
        {
            GD.Print($"Trying to spawn '{spawn.Id}' in slot {spawn.Slot}");
            if (!TryGetSlot(spawn.Slot, out Control slot))
            {
                GD.PushWarning(
                    $"Encounter {encounter.Section} uses invalid slot {spawn.Slot}.");
                continue;
            }

            if (slot.GetChildCount() > 0)
            {
                GD.PushWarning(
                    $"Slot {spawn.Slot} is already occupied.");
                continue;
            }

            CombatantStats stats = GetStats(spawn.Id);
            if (stats == null)
            {
                GD.PushWarning(
                    $"Unknown enemy ID '{spawn.Id}' in section {encounter.Section}.");
                continue;
            }

            Combatant enemy = EnemyScene.Instantiate<Combatant>();
            enemy.Data = stats;
            enemy.MaxHp = stats == GetStats("MonkeButBigger")
                ? 160
                : stats == GetStats("Thief")
                    ? 300
                    : 100;
            enemy.CurrentHp = enemy.MaxHp;

            slot.AddChild(enemy);
            
            // Centers the enemy inside the slot.
            enemy.AnchorLeft = 0.5f;
            enemy.AnchorTop = 0.5f;
            enemy.AnchorRight = 0.5f;
            enemy.AnchorBottom = 0.5f;
            enemy.Position = Vector2.Zero;

            _spawnedEnemies.Add(enemy);
        }
    }

    public void ClearEncounter()
    {
        foreach (Combatant enemy in _spawnedEnemies)
        {
            if (IsInstanceValid(enemy))
                enemy.QueueFree();
        }

        _spawnedEnemies.Clear();

        foreach (Node slot in SlotsContainer.GetChildren())
        {
            foreach (Node child in slot.GetChildren())
            {
                if (child is Combatant)
                    child.QueueFree();
            }
        }
    }

    private bool TryGetSlot(int slotNumber, out Control slot)
    {
        slot = null;

        if (slotNumber < 0 || slotNumber >= SlotsContainer.GetChildCount())
            return false;

        slot = SlotsContainer.GetChild(slotNumber) as Control;
        return slot != null;
    }

    private CombatantStats GetStats(string enemyId)
    {
        return enemyId switch
        {
            "Monke" => MonkeStats,
            "MonkeButBigger" => MonkeButBiggerStats,
            "Thief" => ThiefStats,
            _ => null
        };
    }
}