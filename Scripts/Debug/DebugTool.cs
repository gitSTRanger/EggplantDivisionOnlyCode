using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;

public class DebugTool : MonoBehaviour
{

    [SerializeField] private CraftMenu craftMenu;
    [SerializeField] private GameObject inventoryMenu, laboratoryMenu, countryMenu, newsMenu;

    [Space(30)]

    [SerializeField] private ItemStorage inventory;
    [SerializeField] private CountriesSimulation simulation;

    [Header("Слайдеры")]
    [SerializeField]private Slider addItemCountSlider;
    [SerializeField] private Slider timeScaleSlider;

    [Header("Выпадающие меню")]
    [SerializeField] private Dropdown itemSelector;
    [SerializeField] private Dropdown countrySelector;
    [SerializeField] private Dropdown offendingSelector, defendingSelector;

    [Header("Поля для Ввода")]
    [SerializeField] private InputField inputfieldNewsTitle;
    [SerializeField] private InputField inputfieldNewsDescription;

    [Space(50)]
    [SerializeField] private DebugCommandLine commandline;

    private void Start()
    {
        GameBootstrap.OnUpdate += DebugInput;
        DrawAllDropdownOptions();
    }

    public void SwitchObjectActive(GameObject obj) => obj.SetActive(!obj.activeSelf);

    private void DebugInput()
    {
        Time.timeScale = timeScaleSlider.value;


        if (Input.GetKeyDown(KeyCode.Escape))
        {
            craftMenu.CloseCraftMenu();
            inventoryMenu.SetActive(false);
            laboratoryMenu.SetActive(false);
            countryMenu.SetActive(false);
            newsMenu.SetActive(false);
        }
    }

    public void SimulationTick() => simulation.GloabalTick();
   

    private void DrawAllDropdownOptions()
    {
        itemSelector.ClearOptions();
        countrySelector.ClearOptions();
        offendingSelector.ClearOptions();
        defendingSelector.ClearOptions();

        List<string> options = new List<string>();

        //Items
        foreach (Item item in inventory.Storage)
        {
            options.Add(item.Name);
        }
        itemSelector.AddOptions(options);

        options.Clear();

        //Country
        foreach (Country country in CountriesSimulation.Countries)
        {
            options.Add(country.Name);
        }
        countrySelector.AddOptions(options);
        offendingSelector.AddOptions(options);
        defendingSelector.AddOptions(options);

    }


    public void SetDropdownCountry() => commandline.TargetCountry = CountriesSimulation.Countries[countrySelector.value];
    
    // INVENTORY

    public void GiveItem()
    {
      Item foundItem = inventory.Storage.Find(i => i.Name == itemSelector.options[itemSelector.value].text);

      inventory.FindItem(foundItem).totalCount += (int)addItemCountSlider.value;
    }

    public void ResetItemCount()
    {
        Item foundItem = inventory.Storage.Find(i => i.Name == itemSelector.options[itemSelector.value].text);

        inventory.FindItem(foundItem).totalCount = 0;
    }


    // NEWS

    public void WriteNews() => NewsMenu.UpdateNews(new NewsArticle(inputfieldNewsTitle.text, inputfieldNewsDescription.text));


    // CONFLICTS

    public void BeginConflict()
    {
        var conflict = new CountryWarConflict(offendingSelector.value, defendingSelector.value);
        conflict.Begin();
    }

    public void SwapConfilctSides()
    {
        if(CountriesSimulation.Countries[offendingSelector.value].currentWar != null)
            CountriesSimulation.Countries[offendingSelector.value].currentWar.SwapSides();
    }


    public void EndAllConflicts()
    {
        foreach (var country in CountriesSimulation.Countries)
        {
            if(country.currentWar != null)
                country.currentWar.End();
        }
    }

    public void EndSelectedConflict()
    {
        if(CountriesSimulation.Countries[defendingSelector.value].currentWar != null)
            CountriesSimulation.Countries[defendingSelector.value].currentWar.End();
    }


}
