using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;

public class InfectionMenu : MonoBehaviour
{
    [SerializeField] private bool isVaccineMenu;
    [Header("Вирус/Вакцина")]
    [SerializeField] private Item craftitem;
    
    [Space(30)]
    [SerializeField] private Dropdown countrySelector, virusSelector;

    [Header("Для меню вакцины необязательно задавать")]
    [SerializeField] private GameObject propetiesContainer;
    [SerializeField] private InputField customName;
    [SerializeField] private Slider contagiousnessSlider;
    [Header("Цвет для вылетающих надписей")]
    [SerializeField] private Color exceptionLalelColor;

    private bool customVirus;

    [SerializeField] private Item moneyCurrency;
    // ЧЕРЕП !!! на всякий чтоб не потерять
    private int vaccineRewardAmount = 1000;
    
    private void OnEnable()
    {
        SetCountryDropdownOptions();
        SetVirusDropdownOptions();
        CheckCustomSelect();
    }


    public void CheckCustomSelect()
    {
        // Защита
        if (isVaccineMenu)
            return;

        if (virusSelector.value == virusSelector.options.Count - 1)
            customVirus = true;
        else
            customVirus = false;

        
        propetiesContainer.SetActive(customVirus);
    }

    public void CreateVirus()
    {
        // Защита
        if (isVaccineMenu)
            return;

        if (customVirus)
        {
            if (string.IsNullOrWhiteSpace(customName.text))
            {
                string exception = Settings.Language switch
                {
                    Settings.Languages.Russian => $"введите название",
                    Settings.Languages.English => $"Enter name",
                    _ => "Unknown Language"
                };

                GameBootstrap.SpawnLabel(exception, exceptionLalelColor);
                return;
            }

            CountryInfection virus = new (customName.text, customName.text, contagiousnessSlider.value);
            //если такой вирус уже есть
            if (KnownInfections.Infections.Find(v => v.Name == virus.Name) != null)
            {
                string exception = Settings.Language switch
                {
                    Settings.Languages.Russian => $"такой вирус уже есть",
                    Settings.Languages.English => $"such a virus already exists",
                    _ => "Unknown Language"
                };

                GameBootstrap.SpawnLabel(exception, exceptionLalelColor);
                return;
            }    

            KnownInfections.Infections.Add(virus);

            virus.countryId = countrySelector.value;
            virus.Begin();
        }
        else
        {
            CountryInfection virus = KnownInfections.Infections[virusSelector.value];
            virus.countryId = countrySelector.value;

            //если такой вирус уже есть на стране
            if (virus.country.infections.Find(v => v.Name == virus.Name) != null)
            {
                string exception = Settings.Language switch {
                    Settings.Languages.Russian => $"{virus.country.Name} уже заражена {virus.Name}",
                    Settings.Languages.English => $"{virus.country.Name} is already infected with {virus.Name}",
                    _ => "Unknown Language"};

                GameBootstrap.SpawnLabel(exception, exceptionLalelColor);
                return;
            }

            virus.Begin();
            
        }
        ConsumeIngredients();
        gameObject.SetActive(false);
    }

    public void CreateVaccine()
    {
        // Защита + баг фикс
        if (!isVaccineMenu || CountriesSimulation.Countries[countrySelector.value].infections.Count == 0)
            return;


        // Вознагрождение за Вакцину
        moneyCurrency.totalCount += vaccineRewardAmount;
        Country country = CountriesSimulation.Countries[countrySelector.value];
        NewsMenu.SetNewsTemplate(country, (int)NewsMenu.AllNewsList.VaccineReward, vaccineRewardAmount, country.infections[virusSelector.value]);


        //старый код на всякий(просто он жрет много ресурсов)
        //CountryInfection selectedInfection = CountriesSimulation.Countries[countrySelector.value].infections.Find(virus => virus.Name == KnownInfections.Infections[virusSelector.value].Name);
        //selectedInfection.End();

        CountriesSimulation.Countries[countrySelector.value].infections[virusSelector.value].End();
        ConsumeIngredients();

        gameObject.SetActive(false);
    }

    private void ConsumeIngredients()
    {
        for (int i = 0; i < craftitem.Ingradients.Count; i++)
            craftitem.Ingradients[i].ingradient.totalCount -= craftitem.Ingradients[i].count;
    }



    private void SetCountryDropdownOptions()
    {
        countrySelector.ClearOptions();

        List<string> options = new();

        foreach (Country country in CountriesSimulation.Countries)
        {
            if(!country.IsDead)
                options.Add(country.Name);
        }

        countrySelector.AddOptions(options);
    }

    public void SetVirusDropdownOptions()
    {
        virusSelector.ClearOptions();
        List<string> options = new();

        if (isVaccineMenu)
        {
            foreach (CountryInfection virus in CountriesSimulation.Countries[countrySelector.value].infections)
                options.Add(virus.Name);
        }
        else
        {
            foreach (CountryInfection virus in KnownInfections.Infections)
                options.Add(virus.Name);


            string optionCustom = Settings.Language switch
            {
                Settings.Languages.Russian => "<color=#f70>Свой вирус</color>",
                Settings.Languages.English => "<color=#f70>Сustom</color>",
                _ => "<color=#B08364>Все крафты</color>",
            };
            options.Add(optionCustom);
        }

        virusSelector.AddOptions(options);
    }

}
