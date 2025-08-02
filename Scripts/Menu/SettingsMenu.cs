using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;

public class SettingsMenu : MonoBehaviour
{
    [SerializeField] private Dropdown languageSelector;
    [SerializeField] private Slider maxCellCountSlider;
    [SerializeField] private Text maxCellText;

    [SerializeField] private Toggle soundsToggle, tapDistortionToggle, flashingNumToggle;


    void Awake() => Application.targetFrameRate = 90;

    private void OnEnable() => SetOptionsValue();

    private void Update()
    {
        Settings.EnabledSounds = soundsToggle.isOn;
        Settings.EnableTapWave = tapDistortionToggle.isOn;
        Settings.EnableNum = flashingNumToggle.isOn;

        Settings.MAX_EGGPANT_CELLS_POOl_SIZE = (int)maxCellCountSlider.value;
        maxCellText.text = maxCellCountSlider.value.ToString();

        Settings.Language = languageSelector.value switch
        {
            0 => Settings.Languages.Russian,
            1 => Settings.Languages.English,
            _ => Settings.Languages.Russian,
        };
    }

    private void SetOptionsValue()
    {
        maxCellCountSlider.value = Settings.MAX_EGGPANT_CELLS_POOl_SIZE;
        soundsToggle.isOn = Settings.EnabledSounds;
        tapDistortionToggle.isOn = Settings.EnableTapWave;
        flashingNumToggle.isOn = Settings.EnableNum;

        SetLanguageOptions();
    }


    public void SetLanguageOptions()
    {
        languageSelector.ClearOptions();

        List<string> options = Settings.Language switch
        {
           Settings.Languages.Russian => new()
           {
               "Русский",
               "Английский"
           },
           Settings.Languages.English => new()
           {
               "Russian",
               "English"
           },
           _ => new()

        };

        languageSelector.AddOptions(options);
        languageSelector.value =(int)Settings.Language;
    }

}
