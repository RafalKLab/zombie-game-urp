using System;
using System.IO;
using UnityEngine;

/// <summary>Pliki zapisow na dysku, jeden na slot. Przy zapisie poprzednia wersja zostaje jako kopia .bak.</summary>
public static class SaveFiles
{
    public const int SlotCount = 5;
    /// <summary>Osobny plik na zapis automatyczny. Gracz nie wybiera go przy zapisie.</summary>
    public const int AutoSlot = SlotCount;

    /// <summary>Folder zapisow. Testy moga podac inny, zeby nie ruszac zapisow gracza.</summary>
    public static string Folder { get; set; } = Path.Combine(Application.persistentDataPath, "Saves");

    private static string PathOf(int slot) => Path.Combine(Folder, slot == AutoSlot ? "autosave.json" : $"slot{slot + 1}.json");
    private static string BackupOf(int slot) => PathOf(slot) + ".bak";

    public static bool Exists(int slot) => File.Exists(PathOf(slot)) || File.Exists(BackupOf(slot));

    public static bool TryWrite(int slot, SaveData data)
    {
        string path = PathOf(slot);
        string temporary = path + ".tmp";
        try
        {
            Directory.CreateDirectory(Folder);
            // najpierw obok, zeby przerwany zapis nie zniszczyl dobrego pliku
            File.WriteAllText(temporary, JsonUtility.ToJson(data));

            // zepsuty plik nie moze zastapic dobrej kopii
            if (TryReadFile(path, out _))
            {
                File.Replace(temporary, path, BackupOf(slot));
            }
            else
            {
                File.Delete(path);
                File.Move(temporary, path);
            }

            // kopia innej gry udawalaby pozniej te gre
            if (TryReadFile(BackupOf(slot), out SaveData backup) && backup.gameId != data.gameId) File.Delete(BackupOf(slot));
            return true;
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            Debug.LogError($"Saving slot {slot + 1} failed: {error.Message}");
            return false;
        }
    }

    /// <summary>Gdy glowny plik jest zepsuty, czyta kopie.</summary>
    public static bool TryRead(int slot, out SaveData data) => TryReadFile(PathOf(slot), out data) || TryReadFile(BackupOf(slot), out data);

    public static bool TryDelete(int slot)
    {
        try
        {
            // najpierw kopia, inaczej po bledzie wrocilaby na liste jako stary zapis
            File.Delete(BackupOf(slot));
            File.Delete(PathOf(slot));
            return true;
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            Debug.LogError($"Deleting slot {slot + 1} failed: {error.Message}");
            return false;
        }
    }

    /// <summary>Slot z najnowszym zapisem, takze automatycznym, albo -1.</summary>
    public static int FindNewest()
    {
        int newest = -1;
        DateTime newestTime = DateTime.MinValue;
        for (int slot = 0; slot <= AutoSlot; slot++)
        {
            if (!TryRead(slot, out SaveData data)) continue;

            DateTime time = TimeOf(data);
            if (newest >= 0 && time <= newestTime) continue;
            newest = slot;
            newestTime = time;
        }
        return newest;
    }

    public static DateTime TimeOf(SaveData data) =>
        DateTime.TryParse(data.savedAt, null, System.Globalization.DateTimeStyles.RoundtripKind, out DateTime time) ? time : DateTime.MinValue;

    private static bool TryReadFile(string path, out SaveData data)
    {
        data = null;
        if (!File.Exists(path)) return false;

        try
        {
            data = JsonUtility.FromJson<SaveData>(File.ReadAllText(path));
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or ArgumentException)
        {
            Debug.LogWarning($"Cannot read save {path}: {error.Message}");
        }

        if (data != null && !string.IsNullOrEmpty(data.scene) && data.version <= SaveData.CurrentVersion) return true;
        data = null;
        return false;
    }
}
