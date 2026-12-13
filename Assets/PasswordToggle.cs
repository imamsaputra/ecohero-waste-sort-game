using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
[RequireComponent(typeof(Image))]
public class PasswordToggle : MonoBehaviour
{
    public TMP_InputField input;     // kolom kata sandi
    public Sprite hiddenSprite;      // mata silang (sandi tersembunyi)
    public Sprite visibleSprite;     // mata (sandi terlihat)

    Image icon;
    bool visible;

    void Awake()
    {
        icon = GetComponent<Image>();
        GetComponent<Button>().onClick.AddListener(Toggle);
        Apply();
    }

    void OnEnable()
    {
        visible = false;   // setiap tampilan dibuka, sandi kembali tersembunyi
        Apply();
    }

    void Toggle()
    {
        visible = !visible;
        Apply();
    }

    void Apply()
    {
        input.contentType = visible
            ? TMP_InputField.ContentType.Standard
            : TMP_InputField.ContentType.Password;
        input.ForceLabelUpdate();
        icon.sprite = visible ? visibleSprite : hiddenSprite;
    }
}