using UnityEngine;
using UnityEngine.UI;

public class CanSkinApplier : MonoBehaviour
{
    [Tooltip("Centang kalau ini tong ORGANIK, kosongkan kalau ANORGANIK")]
    public bool isOrganik = true;

    Image img;

    void Awake()
    {
        img = GetComponent<Image>();
        if (img == null) img = GetComponentInChildren<Image>();
        // Ukuran kotak tong tidak berubah, gambar menyesuaikan di dalamnya,
        // jadi area tangkap sampah tetap sama untuk semua set.
        if (img != null) img.preserveAspect = true;
    }

    void OnEnable()
    {
        if (GameData.Instance != null)
            GameData.Instance.OnChanged += Apply;
        Apply();
    }

    void OnDisable()
    {
        if (GameData.Instance != null)
            GameData.Instance.OnChanged -= Apply;
    }

    void Apply()
    {
        if (img == null || GameData.Instance == null) return;
        var db = CanSetDatabase.Instance;
        if (db == null) return;

        var set = db.Get(GameData.Instance.equippedSet);
        if (set == null) return;

        Sprite s = isOrganik ? set.organik : set.anorganik;
        if (s != null) img.sprite = s;
    }
}