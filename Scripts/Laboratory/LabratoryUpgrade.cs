using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;

public class LabratoryUpgrade : MonoBehaviour
{
    [SerializeField] private Text costText, levelText;
    [SerializeField] private GameObject upgradeButton;
    private enum upgradeType
    {
        maxQuantity,
        speedDivision,
        doubleDivision,
        taps,

    }

    [SerializeField] private upgradeType upgrade;



    void Start()
    {
        UpdateUpgrade();   
    }


    public void UpdateUpgrade()
    {
        int maxLevel = 0, currentLevel = 0;

        string levelWord = Settings.Language switch
        {
            Settings.Languages.Russian => "Ур.",
            Settings.Languages.English => "Lv.",
            _ => "Lv."
        };
        string tapsWord = Settings.Language switch
        {
            Settings.Languages.Russian => " Тапов",
            Settings.Languages.English => " Taps",
            _ => " Taps"
        };

        switch (upgrade)
        {
            case upgradeType.maxQuantity:

                costText.text = Laboratory.CellLimitPrice.ToString();
                levelText.text = levelWord + Laboratory.CellLimitLevel;

                maxLevel = Laboratory.MAX_CELL_LIMIT_LEVEL;
                currentLevel = Laboratory.CellLimitLevel;
                break;

            case upgradeType.speedDivision:
                costText.text = Laboratory.SpeedDivisionPrice.ToString();
                levelText.text = levelWord + Laboratory.SpeedDivisionLevel;

                maxLevel = Laboratory.MAX_SPEED_DIVISION_LEVEL;
                currentLevel = Laboratory.SpeedDivisionLevel;
                break;

            case upgradeType.doubleDivision:
                costText.text = Laboratory.BuddingPrice.ToString();
                levelText.text = levelWord + Laboratory.BuddingLevel;

                maxLevel = Laboratory.MAX_BUDDING_LEVEL;
                currentLevel = Laboratory.BuddingLevel;
                break;

            case upgradeType.taps:
                costText.text = Laboratory.TapsPrice.ToString();
                levelText.text = Laboratory.TapsLimit + tapsWord;

                maxLevel = Laboratory.MIN_TAPS_LIMIT;
                currentLevel = Laboratory.TapsLimit;
                break;
        }

        if (currentLevel == maxLevel)
            upgradeButton.SetActive(false);
    }


}
