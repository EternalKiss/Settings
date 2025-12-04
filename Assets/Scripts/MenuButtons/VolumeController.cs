using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Rendering;
using UnityEngine.UI;
using static UnityEngine.Rendering.DebugUI;

public enum VolumeType
{
    MasterVolume,
    ButtonMusic,
    BackgroundMusic
}

public class VolumeController : MonoBehaviour
{
    [SerializeField] private AudioMixerGroup Mixer;

    private void Awake()
    {
        gameObject.SetActive(false);
    }

    public void ToggleMusic(bool enabled)
    {
        float targetVolumeInDb;

        if (enabled)
        {
            targetVolumeInDb = -80f;
        }
        else
        {
            targetVolumeInDb = 0f;
        }

        Mixer.audioMixer.SetFloat("MasterVolume", targetVolumeInDb);
    }

    public void ChangeVolume(float value)
    {
        float volume;

        if (value <= 0.0001f)
        {
            volume = -80f;
        }
        else
        {
            volume = Mathf.Log10(value) * 20f;
        }

        Mixer.audioMixer.SetFloat("MasterVolume", volume);
        PlayerPrefs.SetFloat("MasterVolume", value);
    }
}
