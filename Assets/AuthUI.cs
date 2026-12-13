using Firebase;
using Firebase.Auth;
using Firebase.Extensions;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class AuthUI : MonoBehaviour
{
    [Header("Tiga tampilan")]
    public GameObject grupLogin, grupDaftar, grupLupa;

    [Header("Log In")]
    public TMP_InputField loginEmail, loginPassword;
    public Button loginButton, toDaftarButton, toLupaButton;
    public TMP_Text loginMessage;

    [Header("Daftar")]
    public TMP_InputField regEmail, regUsername, regPassword, regConfirm;
    public Button regButton, daftarToLoginButton;
    public TMP_Text regMessage;

    [Header("Lupa Kata Sandi")]
    public TMP_InputField lupaEmail;
    public Button kirimButton, lupaToLoginButton;
    public TMP_Text lupaMessage;

    FirebaseAuth auth;
    bool ready;

    static readonly Color Merah = new Color(0.82f, 0.18f, 0.18f);
    static readonly Color Hijau = new Color(0.15f, 0.5f, 0.25f);

    void Awake()
    {
        loginButton.onClick.AddListener(DoLogin);
        toDaftarButton.onClick.AddListener(ShowDaftar);
        toLupaButton.onClick.AddListener(ShowLupa);

        regButton.onClick.AddListener(DoRegister);
        daftarToLoginButton.onClick.AddListener(ShowLogin);

        kirimButton.onClick.AddListener(DoReset);
        lupaToLoginButton.onClick.AddListener(ShowLogin);

        ShowLogin();
    }

    void Start()
    {
        SetBusy(true);
        Tampil(loginMessage, "Memuat...", false);

        FirebaseApp.CheckAndFixDependenciesAsync().ContinueWithOnMainThread(task =>
        {
            if (task.Result != DependencyStatus.Available)
            {
                Tampil(loginMessage, "Firebase belum siap: " + task.Result, true);
                return;
            }

            auth = FirebaseAuth.DefaultInstance;
            ready = true;
            SetBusy(false);
            Tampil(loginMessage, "", false);

            // Sudah pernah login -> langsung masuk
            if (auth.CurrentUser != null) EnterGame(auth.CurrentUser, null);
        });
    }

    // ---------- Pindah tampilan ----------
    void ShowLogin()  { Aktifkan(grupLogin);  Bersihkan(); }
    void ShowDaftar() { Aktifkan(grupDaftar); Bersihkan(); }
    void ShowLupa()   { Aktifkan(grupLupa);   Bersihkan(); }

    void Aktifkan(GameObject g)
    {
        grupLogin.SetActive(g == grupLogin);
        grupDaftar.SetActive(g == grupDaftar);
        grupLupa.SetActive(g == grupLupa);
    }

    void Bersihkan()
    {
        Tampil(loginMessage, "", false);
        Tampil(regMessage, "", false);
        Tampil(lupaMessage, "", false);
        loginPassword.text = "";
        regPassword.text = "";
        regConfirm.text = "";
    }

    // ---------- Log In ----------
    void DoLogin()
    {
        if (!ready) return;
        string email = loginEmail.text.Trim();
        string pass = loginPassword.text;

        if (!EmailValid(email)) { Tampil(loginMessage, "Format email tidak valid", true); return; }
        if (pass.Length == 0)   { Tampil(loginMessage, "Kata sandi belum diisi", true); return; }

        SetBusy(true);
        Tampil(loginMessage, "Sedang masuk...", false);

        auth.SignInWithEmailAndPasswordAsync(email, pass).ContinueWithOnMainThread(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                SetBusy(false);
                Tampil(loginMessage, Pesan(task.Exception), true);
                return;
            }
            EnterGame(task.Result.User, null);
        });
    }

    // ---------- Daftar ----------
    void DoRegister()
    {
        if (!ready) return;
        string email = regEmail.text.Trim();
        string username = regUsername.text.Trim();
        string pass = regPassword.text;

        if (!EmailValid(email))        { Tampil(regMessage, "Format email tidak valid", true); return; }
        if (username.Length < 3)       { Tampil(regMessage, "Username minimal 3 huruf", true); return; }
        if (pass.Length < 6)           { Tampil(regMessage, "Kata sandi minimal 6 karakter", true); return; }
        if (pass != regConfirm.text)   { Tampil(regMessage, "Kata sandi tidak sama", true); return; }

        SetBusy(true);
        Tampil(regMessage, "Mendaftar...", false);

        auth.CreateUserWithEmailAndPasswordAsync(email, pass).ContinueWithOnMainThread(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                SetBusy(false);
                Tampil(regMessage, Pesan(task.Exception), true);
                return;
            }

            var user = task.Result.User;
            // Simpan username di profil akun. Kalau gagal pun, username tetap tersimpan lokal.
            user.UpdateUserProfileAsync(new UserProfile { DisplayName = username })
                .ContinueWithOnMainThread(_ => EnterGame(user, username));
        });
    }

    // ---------- Lupa kata sandi ----------
    void DoReset()
    {
        if (!ready) return;
        string email = lupaEmail.text.Trim();
        if (!EmailValid(email)) { Tampil(lupaMessage, "Format email tidak valid", true); return; }

        SetBusy(true);
        Tampil(lupaMessage, "Mengirim...", false);

        auth.SendPasswordResetEmailAsync(email).ContinueWithOnMainThread(task =>
        {
            SetBusy(false);
            if (task.IsCanceled || task.IsFaulted)
            {
                Tampil(lupaMessage, Pesan(task.Exception), true);
                return;
            }
            Tampil(lupaMessage, "Tautan reset dikirim. Cek email dan folder spam.", false);
        });
    }

    // ---------- Masuk ke game ----------
    void EnterGame(FirebaseUser user, string displayName)
    {
        string nama = string.IsNullOrEmpty(displayName) ? user.DisplayName : displayName;
        GameData.Instance.LoginAs(user.UserId, nama);
        SceneManager.LoadScene("Scene_01_Welcome");
    }

    // ---------- Pembantu ----------
    void SetBusy(bool busy)
    {
        bool on = !busy;
        loginButton.interactable = on;
        regButton.interactable = on;
        kirimButton.interactable = on;
    }

    static bool EmailValid(string e) =>
        e.Length >= 5 && e.Contains("@") && e.IndexOf('.', e.IndexOf('@')) > 0;

    static void Tampil(TMP_Text t, string s, bool error)
    {
        if (!t) return;
        t.text = s;
        t.color = error ? Merah : Hijau;
    }

    static string Pesan(System.Exception ex)
    {
        var fe = ex == null ? null : ex.GetBaseException() as FirebaseException;
        if (fe == null) return "Terjadi kesalahan, coba lagi";

        switch ((AuthError)fe.ErrorCode)
        {
            case AuthError.EmailAlreadyInUse: return "Email sudah terdaftar";
            case AuthError.InvalidEmail:
            case AuthError.MissingEmail: return "Format email tidak valid";
            case AuthError.WrongPassword:
            case AuthError.UserNotFound:
            case AuthError.InvalidCredential: return "Email atau kata sandi salah";
            case AuthError.WeakPassword: return "Kata sandi terlalu lemah (minimal 6 karakter)";
            case AuthError.MissingPassword: return "Kata sandi belum diisi";
            case AuthError.NetworkRequestFailed: return "Periksa koneksi internet";
            case AuthError.TooManyRequests: return "Terlalu banyak percobaan, coba lagi nanti";
            case AuthError.UserDisabled: return "Akun ini dinonaktifkan";
            default: return "Gagal (" + (AuthError)fe.ErrorCode + ")";
        }
    }
}