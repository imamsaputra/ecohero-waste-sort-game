using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
[RequireComponent(typeof(Image))]
public class ShopItemButton : MonoBehaviour
{
    [Tooltip("Harus sama dengan Id di CanSetDatabase: emo / coquette / polmed")]
    public string setId;
    public Sprite spriteApply;
    public Sprite spriteEquipped;

    Image img;
    Sprite spriteBuy;   // gambar BELI asli, diambil otomatis dari tombol

    void Awake()
    {
        img = GetComponent<Image>();
        spriteBuy = img.sprite;
        GetComponent<Button>().onClick.AddListener(OnClick);
    }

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

    void OnClick()
    {
        var gd = GameData.Instance;
        if (gd == null) return;

        if (!gd.Owns(setId))
        {
            var set = CanSetDatabase.Instance.Get(setId);
            gd.TryBuy(setId, set.price);   // gagal otomatis kalau koin kurang
        }
        else if (gd.equippedSet != setId)
        {
            gd.Equip(setId);
        }
    }

    void Refresh()
    {
        var gd = GameData.Instance;
        if (gd == null) return;

        if (!gd.Owns(setId)) img.sprite = spriteBuy;
        else if (gd.equippedSet == setId) img.sprite = spriteEquipped;
        else img.sprite = spriteApply;
    }
}