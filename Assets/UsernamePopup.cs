using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UsernamePopup : MonoBehaviour
{
    public GameObject popup;          // isi dengan 'grup username'
    public GameObject grupLogin;      // isi dengan 'grup login'
    public TMP_InputField input;
    public Button confirmButton;
    public TMP_Text errorText;        // boleh dikosongkan

    Action onDone;

    void Awake()
    {
        input.characterLimit = 15;
        confirmButton.onClick.AddListener(OnConfirm);
        if (errorText) errorText.text = "";
        popup.SetActive(false);
        if (grupLogin) grupLogin.SetActive(true);
    }

    // Dipanggil setelah login berhasil.
    // Username sudah ada -> langsung selesai. Belum -> tukar isi bingkai ke form username.
    public void ShowIfNeeded(Action done)
    {
        onDone = done;

        var gd = GameData.Instance;
        if (gd != null && gd.HasUsername)
        {
            onDone?.Invoke();
            return;
        }

        if (grupLogin) grupLogin.SetActive(false);
        popup.SetActive(true);
    }

    void OnConfirm()
    {
        string name = input.text.Trim();
        if (name.Length < 3)
        {
            if (errorText) errorText.text = "Minimal 3 huruf";
            return;
        }

        GameData.Instance.SetUsername(name);
        popup.SetActive(false);
        onDone?.Invoke();
    }
}