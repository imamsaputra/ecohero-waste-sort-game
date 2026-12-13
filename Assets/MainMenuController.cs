using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    // Tombol "Play" di Scene_01_Welcome
    public void PlayGame()
    {
        SceneManager.LoadScene("scene_03_gameplay");
    }

    // Tombol "EXIT" di popup Failed / Finish
    public void GoToMainMenu()
    {
        SceneManager.LoadScene("Scene_01_Welcome");
    }

    // Tombol "REPLAY" (kalau masih dipakai)
    public void RestartGame()
    {
        SceneManager.LoadScene("scene_03_gameplay");
    }

    // Tombol "EXIT" di menu utama: keluar dari aplikasi
    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;   // di Editor: hentikan Play
#else
        Application.Quit();                                // di Android: tutup aplikasi
#endif
    }
}