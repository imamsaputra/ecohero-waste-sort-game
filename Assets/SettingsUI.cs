using UnityEngine;
using UnityEngine.UI;

public class SettingsUI : MonoBehaviour
{
    public Slider musicSlider, sfxSlider;

    void OnEnable()
    {
        var am = AudioManager.Instance;
        if (am == null) return;

        musicSlider.SetValueWithoutNotify(am.MusicVolume);
        sfxSlider.SetValueWithoutNotify(am.SfxVolume);
        musicSlider.onValueChanged.AddListener(am.SetMusicVolume);
        sfxSlider.onValueChanged.AddListener(am.SetSfxVolume);
    }

    void OnDisable()
    {
        var am = AudioManager.Instance;
        if (am == null) return;

        musicSlider.onValueChanged.RemoveListener(am.SetMusicVolume);
        sfxSlider.onValueChanged.RemoveListener(am.SetSfxVolume);
        am.SaveVolumes();
    }
}