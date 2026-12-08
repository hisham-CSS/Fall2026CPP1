using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;
using TMPro;
using System;

public class SettingsMenu : BaseMenu
{
    [SerializeField] private AudioMixer audioMixer;

    [SerializeField] private Slider masterVolSlider;
    [SerializeField] private Slider musicVolSlider;
    [SerializeField] private Slider sfxVolSlider;

    [SerializeField] private TMP_Text masterVolText;
    [SerializeField] private TMP_Text musicVolText;
    [SerializeField] private TMP_Text sfxVolText;

    public override void Initialize(MenuController context)
    {
        base.Initialize(context);
        menuState = MenuState.SettingsMenu;

        if (allButtons.Length == 0)
        {
            Debug.LogWarning($"No buttons found in {name}. Please ensure that buttons are assigned in the inspector.");
            return;
        }

        foreach (Button button in allButtons)
        {
            if (button == null) continue;
            switch (button.name)
            {
                case "Back":
                    button.onClick.AddListener(JumpBack);
                    break;
                case "Credits":
                    button.onClick.AddListener(() => JumpTo(MenuState.CreditsMenu));
                    break;
                default:
                    Debug.LogWarning($"Unrecognized button name {button.name} in {name}. Please ensure that buttons are named correctly.");
                    break;
            }
        }

        //set up our volume sliders here

        if (masterVolSlider && masterVolText)
        {
            SetupSliderInformation(masterVolSlider, masterVolText, "MasterVol");
        }

        if (musicVolSlider && musicVolText)
        {
            SetupSliderInformation(musicVolSlider, musicVolText, "MusicVol");
        }

        if (sfxVolSlider && sfxVolText)
        {
            SetupSliderInformation(sfxVolSlider, sfxVolText, "SFXVol");
        }
    }

    void SetupSliderInformation(Slider slider, TMP_Text text, string parameterName)
    {
        slider.onValueChanged.AddListener((value) => VolumeCallback(value, parameterName, text));
        VolumeCallback(slider.value, parameterName, text);
    }

    private void VolumeCallback(float value, string parameterName, TMP_Text text)
    {
        if (value == 0)
        {
            audioMixer.SetFloat(parameterName, -80f);
            text.text = "0%";

        }
        else
        {
            float dBValue = Mathf.Log10(value) * 20f;
            audioMixer.SetFloat(parameterName, dBValue);
            float percentage = Mathf.RoundToInt(value * 100f);
            text.text = $"{percentage}%";
        }
    }

    //two functions as helpers to generically set up all the volume sliders based on their volume type
}
