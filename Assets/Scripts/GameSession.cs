using System;
using System.IO;
using UnityEngine;

public static class GameSession
{
    private static SaveData data;
    private static bool canWrite = true;
    public static event Action<int> CoinsChanged;
    public static string SavePath
    {
        get
        {
#if UNITY_EDITOR
            // Native Play Mode checks use a separate save, never the player's file.
            string testPath = UnityEditor.SessionState.GetString("Wissgame.TestSavePath", "");
            if (!string.IsNullOrEmpty(testPath)) return testPath;
#endif
            return Path.Combine(Application.persistentDataPath, "savefile.json");
        }
    }
    public static SaveData Data { get { EnsureLoaded(); return data; } }
    public static int Coins => Data.coins;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Reset() { data = null; canWrite = true; CoinsChanged = null; }

    static void EnsureLoaded()
    {
        if (data != null) return;
        if (!SaveFileStore.TryRead(SavePath, out data))
        {
            if (SaveFileStore.TryRead(SavePath + ".bak", out data)) Debug.LogWarning("Recovered save from backup.");
            else
            {
                canWrite = !File.Exists(SavePath) && !File.Exists(SavePath + ".bak");
                data = new SaveData();
                if (!canWrite) Debug.LogError("Save and backup could not be loaded. Original files are preserved; automatic disk saves are disabled for this session.");
            }
        }
    }
    public static bool AddCoins(int amount)
    {
        if (amount <= 0 || (long)Coins + amount > int.MaxValue) return false;
        Data.coins += amount; CoinsChanged?.Invoke(Coins); return true;
    }
    public static bool TrySpendCoins(int amount)
    {
        if (amount < 0 || Coins < amount) return false;
        Data.coins -= amount; CoinsChanged?.Invoke(Coins); return true;
    }
    public static void SetCoins(int amount) { Data.coins = Mathf.Max(0, amount); CoinsChanged?.Invoke(Coins); }
    public static bool Save() { EnsureLoaded(); return canWrite && SaveFileStore.Write(SavePath, data); }
    public static bool Reload()
    {
        if (!SaveFileStore.TryRead(SavePath, out var loaded) && !SaveFileStore.TryRead(SavePath + ".bak", out loaded)) return false;
        data = loaded; canWrite = true; CoinsChanged?.Invoke(Coins); return true;
    }
}
