using System;
using System.Collections.Generic;
using UnityEngine;

public class GameData : MonoBehaviour
{
    public static GameData Instance { get; private set; }
    public event Action OnChanged;

    public string username = "Pemain";
    public int totalCoins;
    public int lastScore;
    public int highScore;
    public string equippedSet = "default";
    HashSet<string> owned = new HashSet<string> { "default" };

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void AutoCreate()
    {
        var go = new GameObject("GameData");
        DontDestroyOnLoad(go);
        Instance = go.AddComponent<GameData>();
        Instance.Load();
    }

    // Dipanggil saat game selesai (menang ATAU gagal)
    public void FinishRun(int score)
    {
        lastScore = score;
        if (score > highScore) highScore = score;
        totalCoins += score;
        Save();
    }

    public bool Owns(string setId) => owned.Contains(setId);

    public bool TryBuy(string setId, int price)
    {
        if (owned.Contains(setId) || totalCoins < price) return false;
        totalCoins -= price;
        owned.Add(setId);
        Save();
        return true;
    }

    public void Equip(string setId)
    {
        if (!owned.Contains(setId)) return;
        equippedSet = setId;
        Save();
    }

    public void SetUsername(string name)
    {
        username = name;
        Save();
    }

    public void Save()
    {
        PlayerPrefs.SetString("username", username);
        PlayerPrefs.SetInt("coins", totalCoins);
        PlayerPrefs.SetInt("last", lastScore);
        PlayerPrefs.SetInt("high", highScore);
        PlayerPrefs.SetString("equipped", equippedSet);
        PlayerPrefs.SetString("owned", string.Join(",", owned));
        PlayerPrefs.Save();
        OnChanged?.Invoke();
        // NANTI: di sini juga kirim ke Firestore
    }

    void Load()
    {
        username = PlayerPrefs.GetString("username", "Pemain");
        totalCoins = PlayerPrefs.GetInt("coins", 0);
        lastScore = PlayerPrefs.GetInt("last", 0);
        highScore = PlayerPrefs.GetInt("high", 0);
        equippedSet = PlayerPrefs.GetString("equipped", "default");
        owned = new HashSet<string>(PlayerPrefs.GetString("owned", "default").Split(','));
    }
}