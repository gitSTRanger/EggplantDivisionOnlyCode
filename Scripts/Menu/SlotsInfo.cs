using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;
using System.IO;

public class SlotsInfo : MonoBehaviour
{
    [SerializeField] private VerticalSwipeScroll swipeScroll;
    [SerializeField] private Image infoBtnImage, deleteBtnImage;
    private int previousPage;
    private GameSlot slot;

    private Color infoColor, deleteColor;

    [Header("Слот Инфо Меню")]
    [SerializeField] private Text infoTitleText;
    [SerializeField] private Text infoText;

    private void Start()
    {
        infoColor = infoBtnImage.color;
        deleteColor = deleteBtnImage.color;
    }

    private void LateUpdate()
    {
        if(previousPage != swipeScroll.CurrentPage)
        {
            ButtonApperance();
            AtachButtonsToSlot(swipeScroll.CurrentPage);
            previousPage = swipeScroll.CurrentPage;
        }
    }

    private void HideButtons()
    {
        Color emptyColor = new Color(1, 1, 1, 0);
        infoBtnImage.color = emptyColor;
        deleteBtnImage.color = emptyColor;

        infoBtnImage.gameObject.SetActive(false);
        deleteBtnImage.gameObject.SetActive(false);
    }

    private void ButtonApperance()
    {
        infoBtnImage.gameObject.SetActive(true);
        deleteBtnImage.gameObject.SetActive(true);

        LeanTween.color(infoBtnImage.rectTransform, infoColor, swipeScroll.TweenTime);
        LeanTween.color(deleteBtnImage.rectTransform, deleteColor, swipeScroll.TweenTime);
    }

    private void AtachButtonsToSlot(int slotId)
    {
        HideButtons();

        slot = swipeScroll.contentRect.GetChild(slotId-1).GetComponent<GameSlot>();

        if (!slot.isEmptySlot)
            ButtonApperance();
    }

    public void ShowInfo()
    {
        infoTitleText.text = Settings.Language switch
        {
            Settings.Languages.Russian => "Слот " + slot.slotID,
            Settings.Languages.English => "Slot " + slot.slotID,
            _ => "Unkwnown Language"
        };

        SlotData s = slot.Data;

        int countryCount = 0;

        foreach (var c in s.Countries)
        {
            if (!c.IsDead)
                countryCount++;
        }


        float labUpgradePercent = (s.BuddingLevel + s.CellLimitLevel + s.SpeedDivisionLevel) / (Laboratory.MAX_BUDDING_LEVEL + Laboratory.MAX_CELL_LIMIT_LEVEL + Laboratory.MAX_SPEED_DIVISION_LEVEL) * 100;
        

        infoText.text = Settings.Language switch
        {

            Settings.Languages.Russian => "Дней: " + s.Ticks +

            "\n\nКлеток:" + s.CellsCount +
            "\nДенег:" + s.MoneyCount +
            "\nМолекул:" + s.MoleculeCount +

            "\n\nСтран:" + countryCount +

            "\n\nПрокачка Лаборатории: " + (int)labUpgradePercent + "%",

            // ENGLISH

            Settings.Languages.English => "Days: " + s.Ticks +

            "\n\nCells:" + s.CellsCount +
            "\nMoney:" + s.MoneyCount +
            "\nMolecules:" + s.MoleculeCount +

            "\n\nCountries:" + countryCount +

            "\n\nLab Upgrade: " + (int)labUpgradePercent + "%",

            _ => "Unkwnown Language"
        };
    }

    public void DeleteSlot()
    {
        slot.Data = new SlotData();

        if (File.Exists(Application.persistentDataPath + "/" + slot.slotID + ".json"))
            File.Delete(Application.persistentDataPath + "/" + slot.slotID + ".json");

        slot.UpdateSlot();
        HideButtons();
    }

}
