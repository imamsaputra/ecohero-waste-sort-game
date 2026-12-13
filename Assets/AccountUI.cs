using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class AccountUI : MonoBehaviour
{
    public TMP_InputField nameInput;
    public Button editButton;      // tombol pensil
    public Button logoutButton;    // tombol LOG OUT
    public TMP_Text coinText, lastScoreText, highScoreText;

    float endedAt = -10f;

    void Awake()
    {
        nameInput.characterLimit = 15;
        nameInput.onEndEdit.AddListener(OnNameChanged);
        if (editButton) editButton.onClick.AddListener(OnEditClicked);
        if (logoutButton) logoutButton.onClick.AddListener(OnLogout);
    }

    void OnEnable()
    {
        nameInput.interactable = false;   // selalu terkunci saat panel dibuka
        if (GameData.Instance != null)
            GameData.Instance.OnChanged += Refresh;
        Refresh();
    }

    void OnDisable()
    {
        if (GameData.Instance != null)
            GameData.Instance.OnChanged -= Refresh;
    }

    void OnEditClicked()
    {
        // Kalau sentuhan ini baru saja menutup editing, jangan dibuka lagi
        if (Time.unscaledTime - endedAt < 0.3f) return;

        nameInput.interactable = true;
        nameInput.Select();
        nameInput.ActivateInputField();
        nameInput.caretPosition = nameInput.text.Length;
    }

    void OnNameChanged(string value)
    {
        endedAt = Time.unscaledTime;

        // Kunci di frame berikutnya (mengunci langsung di sini memicu error di Console)
        if (isActiveAndEnabled) StartCoroutine(LockNextFrame());

        var gd = GameData.Instance;
        if (gd == null) return;

        value = value.Trim();
        if (value.Length < 3)      // terlalu pendek: kembali ke nama lama
        {
            Refresh();
            return;
        }
        gd.SetUsername(value);
        Refresh();
    }

    IEnumerator LockNextFrame()
    {
        yield return null;
        nameInput.interactable = false;
    }

    void OnLogout()
    {
        Firebase.Auth.FirebaseAuth.DefaultInstance.SignOut();
        if (GameData.Instance != null) GameData.Instance.Logout();
        SceneManager.LoadScene("Scene_00_Login");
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