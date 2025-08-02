using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;
using System.Linq;
using System;

public class CountriesMenu : MonoBehaviour
{
    

    //Tabs button
    [SerializeField] private Button tabButtonPref;
    [SerializeField] private GameObject tabsContainer, emptyLabel;

    // для цветогово выделения выбранной страны
    [SerializeField]private List<Image> tabImages = new List<Image>();
    [SerializeField] private Color selectedColor, unselectedColor, unmetRequestsColor;

    // Pool Requests
    [SerializeField] private RequestRenderer requestObjPref;
    [SerializeField] private GameObject requestContainer;
    private Queue<RequestRenderer> requestPool = new Queue<RequestRenderer>();


    public int currentSelectedCountry;

    [Header("Статистика")]
    [SerializeField] private Text countryStatsInfoText;
    [SerializeField] private Color selectedStatsColor, unselectedStatsColor;
    [SerializeField] private Image statsBtnImage;
    [SerializeField] private GameObject countryStatsContainer, countryRequestContainer;
    private bool isStatsOpen;

    public delegate void UpdateAllRequestsDelegate();
    public static UpdateAllRequestsDelegate UpdateAllRequests;

    private float colorTweenSpeed = 0.15f;


    // ручной запуск старта
    public void Launch()
    {
        UpdateAllRequests = null;

        // ЧЕРЕП !!! когда буду удалять InitiCountriesList перенести этот код в начальную инициализацию Стран
        //Подписываемся на Евенты для новостей
        foreach (var country in CountriesSimulation.Countries)
        {
            country.Died.Subscribe((_) => NewsMenu.SetNewsTemplate(country, (int)NewsMenu.AllNewsList.Died));

            country.FoodEnded.Subscribe((_) => {
                    int randomFoodNews = UnityEngine.Random.Range((int)NewsMenu.AllNewsList.Famine, (int)NewsMenu.AllNewsList.Famine2);
                    NewsMenu.SetNewsTemplate(country, randomFoodNews);
                });

            country.MedicineEnded.Subscribe((_) => {
                int randomFoodNews = UnityEngine.Random.Range((int)NewsMenu.AllNewsList.Sickness1, (int)NewsMenu.AllNewsList.Sickness3);
                NewsMenu.SetNewsTemplate(country, randomFoodNews);
            });

            country.BuildSuppliesEnded.Subscribe((_) => NewsMenu.SetNewsTemplate(country, (int)NewsMenu.AllNewsList.BuildEnded));

            country.WorkSuppliesEnded.Subscribe((_) => {
                int randomFoodNews = UnityEngine.Random.Range((int)NewsMenu.AllNewsList.Unemployment1, (int)NewsMenu.AllNewsList.Unemployment3);
                NewsMenu.SetNewsTemplate(country, randomFoodNews);
            });

            country.PopulationShortage.Subscribe((_) => NewsMenu.SetNewsTemplate(country, (int)NewsMenu.AllNewsList.PopulationDying));
            country.EggplantConquer.Subscribe((_,eggplantFraction) => NewsMenu.SetNewsTemplate(country, (int)NewsMenu.AllNewsList.EggplantConquer, eggplantFraction));
            country.NewPresident.Subscribe((_ ,oldName, newName) => NewsMenu.SetNewsTemplate(country, (int)NewsMenu.AllNewsList.PresidentChanged, oldName, newName));
            country.FirstSupermenApperance.Subscribe((_) => NewsMenu.SetNewsTemplate(country, (int)NewsMenu.AllNewsList.FirstSupermenApperance));
            country.AngrySupermens.Subscribe((_) => NewsMenu.SetNewsTemplate(country, (int)NewsMenu.AllNewsList.AngrySupermens));
            
            //Недовольства Наслеления
            country.MaxAngerFamine.Subscribe((_) => NewsMenu.SetNewsTemplate(country, (int)NewsMenu.AllNewsList.AngerFamine));
            country.MaxAngerSickness.Subscribe((_) => NewsMenu.SetNewsTemplate(country, (int)NewsMenu.AllNewsList.AngerSickness));
            country.MaxAngerOverpopulation.Subscribe((_) => NewsMenu.SetNewsTemplate(country, (int)NewsMenu.AllNewsList.AngerOverpopulation));
            country.MaxAngerUnemployment.Subscribe((_) => NewsMenu.SetNewsTemplate(country, (int)NewsMenu.AllNewsList.AngerUnemployment));
            country.MaxAngerMigrants.Subscribe((_) => NewsMenu.SetNewsTemplate(country, (int)NewsMenu.AllNewsList.AngerMigrants));
            country.MaxAngerSupermen.Subscribe((_) => NewsMenu.SetNewsTemplate(country, (int)NewsMenu.AllNewsList.AngerSupermen));
        }
        DrawTabs();
        OpenCountryRequests(0);
    }

   


    public void ChangeStatsStatus()
    {
        isStatsOpen = !isStatsOpen;

        if (isStatsOpen)
        {
            LeanTween.color(statsBtnImage.rectTransform, selectedStatsColor, colorTweenSpeed);

            countryStatsContainer.SetActive(true);
            countryRequestContainer.SetActive(false);

            DrawStats(CountriesSimulation.Countries[currentSelectedCountry]);
        }
        else
        {
            LeanTween.color(statsBtnImage.rectTransform, unselectedStatsColor, colorTweenSpeed);

            countryStatsContainer.SetActive(false);
            countryRequestContainer.SetActive(true);

            ExternalOpenCurrentTab();
        }
    }

    private void DrawStats(Country country)
    {
        countryStatsInfoText.text = Settings.Language switch
        {
            // RUSSIAN

            Settings.Languages.Russian => $"<color=#fff>{country.Name}</color>\n" +

            $"\nВ Конфликте с: {((country.currentWar != null) ? country.currentWar.OppositeSide(country).Name : "Никем")}\n" +

            $"\nПрезидент: {country.presidentName}" +

            
            (country.infections.Count == 0
            ? ""
            : "\n\n<color=#008209>Заражения:</color>\n\n" + string.Join(",\n", from infection in country.infections select $"{infection.Name} ({Math.Round(infection.fractionInfected * 100, 2)}%)")) +



            $"\n\n<color=#A4936D>Демография:</color>\n" +

            $"\nНаселение: {Math.Round(country.TotalPopulation + country.supermanPopulation)} Тыс. Чел." +
            $"\n<color=#0a0>[Debug]</color>Люди Баклажаны: {country.eggplantPopulation}" + //Потом удалить
            $"\n<color=#0a0>[Debug]</color>Супермены: {country.supermanPopulation}" + //Потом удалить
            $"\n<color=#0a0>[Debug]</color>Доброта Суперменов: {country.supermenKindness}" + //Потом удалить
            $"\nСмертность: {Math.Round(country.TotalMortality * 100)}%" +
            $"\nРождаемость: {country.Birthrate * 100}%" +

            $"\n\n<color=#A4936D>Активы:</color>\n" +

            $"\nГорода: {country.cities}" +
            $"\nКомпании: {Math.Round(country.companies)}" +

            $"\n\n<color=#A4936D>Ресурсы:</color>\n" +

            $"\nПродовольствие: {Math.Round(country.TotalFood, 1)}" +
            $"\n<size={countryStatsInfoText.fontSize - 5}><color=#D7425C>Потребление: {Math.Round(country.FoodRequired, 3)}</color></size>\n" +

            $"\nМедицина: {Math.Round(country.medicineSupplies, 1)}" +
            $"\n<size={countryStatsInfoText.fontSize - 5}><color=#D7425C>Потребление: {Math.Round(country.MedicineRequired, 3)}</color></size>\n" +

            $"\nСтрой Материалы: {Math.Round(country.buildSupplies, 1)}" +
            $"\n<size={countryStatsInfoText.fontSize - 5}><color=#D7425C>Потребление: {Math.Round(country.BuildSuppliesRequired, 3)}</color></size>" +

            $"\n\n<color=#A4936D>Недовольства(Проблемы):</color>\n" +

            $"\n<color=#D7425C>Голод: {country.angerFamine}</color>" +
            $"\n<color=#D7425C>Болезни: {country.angerSickness}</color>" +
            $"\n<color=#D7425C>Безработица: {country.angerUnemployment}</color>" +
            $"\n<color=#D7425C>Перенаселение: {country.angerOverpopulation}</color>",
            //$"\n<color=#D7425C>Расизм: {country.angerMigrants + country.angerSupermen}</color>\n",

            // ENGLISH


            Settings.Languages.English => $"<color=#fff>{country.Name}</color>\n" +

            $"\nIn conflict with: {((country.currentWar != null) ? country.currentWar.OppositeSide(country).Name : "No One")}\n" +

            $"\nPresident: {country.presidentName}" +

            (country.infections.Count == 0
            ? ""
            : "\n\n<color=#008209>Infections:</color>\n\n" + string.Join(",\n", from infection in country.infections select $"{infection.Name} ({Math.Round(infection.fractionInfected * 100, 2)}%)")) +

            $"\n\n<color=#A4936D>Demography:</color>\n" +

            $"\nPopulation: {Math.Round(country.TotalPopulation + country.supermanPopulation)}k. ppl" +
            $"\n<color=#0a0>[Debug]</color>Eggplant Population: {country.eggplantPopulation}" + //Потом удалить
            $"\n<color=#0a0>[Debug]</color>Supermen Population: {country.supermanPopulation}" + //Потом удалить
            $"\n<color=#0a0>[Debug]</color>supermens kindness: {country.supermenKindness}" + //Потом удалить
            $"\nMortality: {Math.Round(country.TotalMortality * 100)}%" +
            $"\nBirthrate: {country.Birthrate * 100}%" +

            $"\n\n<color=#A4936D>Assets:</color>\n" +

            $"\nCities: {country.cities}" +
            $"\nCompanies: {Math.Round(country.companies)}" +

            $"\n\n<color=#A4936D>Resources:</color>\n" +

            $"\nFood Supplies: {Math.Round(country.TotalFood, 1)}" +
            $"\n<size={countryStatsInfoText.fontSize - 5}><color=#D7425C>Consumption: {Math.Round(country.FoodRequired, 3)}</color></size>\n" +

            $"\nMedicine Supplies: {Math.Round(country.medicineSupplies, 1)}" +
            $"\n<size={countryStatsInfoText.fontSize - 5}><color=#D7425C>Consumption: {Math.Round(country.MedicineRequired, 3)}</color></size>\n" +

            $"\nConstruction Materials: {Math.Round(country.buildSupplies, 1)}" +
            $"\n<size={countryStatsInfoText.fontSize - 5}><color=#D7425C>Consumption: {Math.Round(country.BuildSuppliesRequired, 3)}</color></size>" +

            $"\n\n<color=#A4936D>Problems:</color>\n" +

            $"\n<color=#D7425C>Famine: {country.angerFamine}</color>" +
            $"\n<color=#D7425C>Sickness: {country.angerSickness}</color>" +
            $"\n<color=#D7425C>Uneployment: {country.angerUnemployment}</color>" +
            $"\n<color=#D7425C>Overpopulation: {country.angerOverpopulation}</color>",
            //$"\n<color=#D7425C>Racism: {country.angerMigrants + country.angerSupermen}</color>",


            _ => "Nothing"
        };
            
    }

    private void DrawTabs()
    {
        for (int i = 0; i < CountriesSimulation.Countries.Count; i++)
        {
            Button tabBtn = Instantiate(tabButtonPref, tabsContainer.transform);
            tabBtn.GetComponentInChildren<Text>().text = CountriesSimulation.Countries[i].Name;
            int id = i;
            tabBtn.onClick.AddListener(() => OpenCountryRequests(id));
            Image image = tabBtn.GetComponent<Image>();
            tabImages.Add(image);
        }
    }

    private void SetTabColor(int tab_id, Color color) => LeanTween.color(tabImages[tab_id].rectTransform, color, colorTweenSpeed);

    public void ExternalOpenCurrentTab() => OpenCountryRequests(currentSelectedCountry);
    

    public void OpenCountryRequests(int countryId)
    {
     

        currentSelectedCountry = countryId;

        // Изменение Цвета Вкладок Стран
        for (int i = 0; i < tabImages.Count; i++)
        {
            if (CountriesSimulation.Countries[i].FetchRequests.Count > 0)
                SetTabColor(i, unmetRequestsColor);
            else
                SetTabColor(i, unselectedColor);
                
        }

        //SetTabColor(countryId, selectedColor); // предыдущий цвет (по дефолту)
        SetTabColor(countryId, selectedStatsColor);

        //Подсвечивать Красным Мертвую Страну
        if (CountriesSimulation.Countries[countryId].IsDead)
            tabImages[countryId].GetComponentInChildren<Text>().color = Color.red;


        if (isStatsOpen)
        {
            DrawStats(CountriesSimulation.Countries[countryId]);
            return;
        }




        foreach (Transform item in requestContainer.transform)
            item.gameObject.SetActive(false);


        if (CountriesSimulation.Countries[countryId].FetchRequests.Count == 0)
            emptyLabel.SetActive(true);
        else
        {
            emptyLabel.SetActive(false);

            

            for (int i = 0; i < CountriesSimulation.Countries[countryId].FetchRequests.Count; i++)
            {
                CountryRequest request = CountriesSimulation.Countries[countryId].FetchRequests[i];
                
                RequestRenderer requestObj = GetObject();
                requestObj.SetRequest(CountriesSimulation.Countries[countryId] ,request);

                
            }
            
        }

    }



    public RequestRenderer GetObject()
    {
        
        if(requestPool.Count > 0)
        {
            //Debug.Log("<color=#fd0>Переиспользую</color>");
            RequestRenderer obj = requestPool.Dequeue();
            obj.gameObject.SetActive(true);
            return obj;
        }
        //Debug.Log("<color=#0f0>Спавню</color>");
        RequestRenderer reqObj = Instantiate(requestObjPref, requestContainer.transform);
        reqObj.Pool = this;
        UpdateAllRequests += reqObj.UpdateRequest;

        return reqObj;
    }

    public void ReturnObject(RequestRenderer request)
    {
        request.gameObject.SetActive(false);
        requestPool.Enqueue(request);
    }

}


