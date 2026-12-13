using System;
using System.Collections.Generic;
using UnityEngine;

public class GameData : MonoBehaviour
{
    public static GameData Instance { get; private set; }
    public event Action OnChanged;

    public string username = "";
    public int totalCoins;
    public int lastScore;
    public int highScore;
    public string equippedSet = "default";
    HashSet<string> owned = new HashSet<string> { "default" };

    public string Uid { get; private set; } = "";
    public bool HasUsername => !string.IsNullOrWhiteSpace(username);
    string Prefix => (string.IsNullOrEmpty(Uid) ? "guest" : Uid) + "_";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void AutoCreate()
    {
        var go = new GameObject("GameData");
        DontDestroyOnLoad(go);
        Instance = go.AddComponent<GameData>();
        Instance.Load();
    }

    // Dipanggil setelah login/daftar berhasil
    public void LoginAs(string uid, string displayName)
    {
        Uid = uid;
        Load();
        if (!HasUsername && !string.IsNullOrWhiteSpace(displayName))
            username = displayName;
        Save();
    }

    // Dipanggil saat log out
    public void Logout()
    {
        Uid = "";
        ResetData();
        OnChanged?.Invoke();
    }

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
        PlayerPrefs.SetString(Prefix + "username", username);
        PlayerPrefs.SetInt(Prefix + "coins", totalCoins);
        PlayerPrefs.SetInt(Prefix + "last", lastScore);
        PlayerPrefs.SetInt(Prefix + "high", highScore);
        PlayerPrefs.SetString(Prefix + "equipped", equippedSet);
        PlayerPrefs.SetString(Prefix + "owned", string.Join(",", owned));
        PlayerPrefs.Save();
        OnChanged?.Invoke();
        // NANTI: di sini juga kirim ke Firestore
    }

    void Load()
    {
        username = PlayerPrefs.GetString(Prefix + "username", "");
        totalCoins = PlayerPrefs.GetInt(Prefix + "coins", 0);
        lastScore = PlayerPrefs.GetInt(Prefix + "last", 0);
        highScore = PlayerPrefs.GetInt(Prefix + "high", 0);
        equippedSet = PlayerPrefs.GetString(Prefix + "equipped", "default");
        owned = new HashSet<string>(PlayerPrefs.GetString(Prefix + "owned", "default").Split(','));
        OnChanged?.Invoke();
    }

    void ResetData()
    {
        username = "";
        totalCoins = lastScore = highScore = 0;
        equippedSet = "default";
        owned = new HashSet<string> { "default" };
    }
}