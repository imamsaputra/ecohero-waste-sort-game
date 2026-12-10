using TMPro;
using UnityEngine;

public class AccountUI : MonoBehaviour
{
    public TMP_InputField nameInput;
    public TMP_Text coinText, lastScoreText, highScoreText;

    void Awake()
    {
        nameInput.characterLimit = 15;
        nameInput.onEndEdit.AddListener(OnNameChanged);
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

    void OnNameChanged(string value)
    {
        var gd = GameData.Instance;
        if (gd == null) return;

        value = value.Trim();
        if (value.Length == 0) value = gd.username;
        gd.SetUsername(value);
        Refresh();
    }

    void Refresh()
    {
        var gd = GameData.Instance;
        if (gd == null) return;

        if (!nameInput.isFocused) nameInput.text = gd.username;
        if (coinText) coinText.text = gd.totalCoins.ToString();
        if (lastScoreText) lastScoreText.text = gd.lastScore.ToString();
        if (highScoreText) highScoreText.text = gd.highScore.ToString();
    }
}