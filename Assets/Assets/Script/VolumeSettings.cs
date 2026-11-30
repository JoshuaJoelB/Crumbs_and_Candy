using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Audio;

public class VolumeSettings : MonoBehaviour
{
    [Header("Audio Mixer")]
    public AudioMixer audioMixer;

    [Header("UI")]
    public Slider volumeSlider;
    public TMP_Text volumeValueText;

    private const string VolumeParameter = "MasterVolume";

    private void Start()
    {
        float savedVolume = PlayerPrefs.GetFloat("MasterVolume", 0.75f);

        volumeSlider.value = savedVolume;

        SetVolume(savedVolume);

        volumeSlider.onValueChanged.AddListener(SetVolume);
    }

    public void SetVolume(float value)
    {
        // Convert linear slider value to decibels
        float volumeDB = value > 0.0001f ? Mathf.Log10(value) * 20f : -80f;

        audioMixer.SetFloat(VolumeParameter, volumeDB);

        // Display percentage
        if (volumeValueText != null)
        {
            volumeValueText.text = Mathf.RoundToInt(value * 100f) + "%";
        }

        //Saved 
        PlayerPrefs.SetFloat("MasterVolume", value);
        PlayerPrefs.Save();
    }
}
