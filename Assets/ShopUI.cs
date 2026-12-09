using TMPro;
using UnityEngine;

public class ShopUI : MonoBehaviour
{
    public TMP_Text coinText;

    void OnEnable()
    {
        if (GameData.Instance != null)
            GameData.Instance.OnChanged += Refresh;
        Refresh();
    }

    void OnDisable()
    {
        if (GameData.Instance != null)
            GameData.Instance.OnChanged -= Refresh;
    }

    void Refresh()
    {
        if (coinText && GameData.Instance != null)
            coinText.text = GameData.Instance.totalCoins.ToString();
    }

    // Khusus tes: klik titik tiga di komponen ini saat Play, pilih menu ini
    [ContextMenu("Tambah 100 koin (tes)")]
    void TambahKoinTes()
    {
        if (GameData.Instance == null) return;
        GameData.Instance.totalCoins += 100;
        GameData.Instance.Save();
    }
}