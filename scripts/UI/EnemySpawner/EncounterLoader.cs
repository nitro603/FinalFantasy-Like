using System;
using System.Linq;
using System.Text.Json;
using Godot;

public partial class EncounterLoader : Node
{
    private const string EncounterFilePath =
        "res://data/LayoutDATAAA.json";

    private EncounterFile _encounters;

    public override void _Ready()
    {
        LoadEncounters();

        // Temporary test: print which enemies are configured for section 1.
        EncounterDefinition section = GetEncounter(1);
        if (section != null)
        {
            foreach (EnemySpawnDefinition enemy in section.Enemies)
                GD.Print($"Section {section.Section}: {enemy.Id} in slot {enemy.Slot}");
        }
    }

   public void LoadEncounters()
    {
        if (!FileAccess.FileExists(EncounterFilePath))
        {
            GD.PushError($"Encounter file not found: {EncounterFilePath}");
            return;
        }

        string json = FileAccess.GetFileAsString(EncounterFilePath);

        try
        {
            _encounters = JsonSerializer.Deserialize<EncounterFile>(json);

            if (_encounters?.Sections == null)
                GD.PushError("Encounter JSON has no sections array.");
        }
        catch (JsonException exception)
        {
            GD.PushError($"Could not parse encounter JSON: {exception.Message}");
        }
    }

    public EncounterDefinition GetEncounter(int sectionNumber)
    {
        return _encounters?.Sections
            .FirstOrDefault(section => section.Section == sectionNumber);
    }
}