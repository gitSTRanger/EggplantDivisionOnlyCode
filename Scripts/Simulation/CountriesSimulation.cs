using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;
using System;

public class CountriesSimulation : MonoBehaviour
{
	public static int TickSpeed = 35; // default 120
	private bool isStarted; //если симуляция запущена

	public delegate void StartSumulationOnceDelegate(); //запускает только 1 раз
	public static StartSumulationOnceDelegate StartSumulationOnce;

	[SerializeField] private CountriesMenu menu;

	public delegate void OnTickDelegate();
	public static OnTickDelegate OnTick;
	[Header("Счетчик тиков/дней")]
	[SerializeField] private Text dayCounter;
	[SerializeField] private Slider tickTimer;
	[SerializeField] private Image tickTimerFill; // сам заполняющийся кружок
	[Header("Запросы")]
	private CountryRequest _randomFoodRequest;
	[SerializeField] private CountryRequest r_medicine_shortage;
	[SerializeField] private CountryRequest r_food_shortage, r_fastfood_shortage, r_junkfood_shortage;
	[SerializeField] private CountryRequest r_work_supplies_shortage;
	[SerializeField] private CountryRequest r_migrants;
	[Header("Запросы с выбором")]
	[SerializeField] private CountryRequest r_acute_food_shortage;
	[SerializeField] private CountryRequest r_build_supplies_shortage;


	[Header("Страны")]
	public static List<Country> Countries;



	//Разрешения Эвентов в Симуляции
	public static int ticks = 1;

	public static bool AliensInvasionPermitted = false;
	public static bool InfectionPermitted = false;

	

	//На всякий
    private void Awake()
    {
		OnTick = null;
		StartSumulationOnce = StartSimulation;
    }


    private void Start()
	{
		UpdateDayCounter();
		tickTimer.maxValue = TickSpeed;
	}

	/// <summary>
	/// Запускать это если не новая игра
	/// </summary>
	public void LaunchSimulation()
    {
		OnTick += () => menu.OpenCountryRequests(menu.currentSelectedCountry);
		menu.Launch();

		if (ticks > 1)
			StartSimulation();

		Debug.Log("Запуск симуляции");
	}

	/// <summary>
	/// Запускать это при новой игре, в иных случаях запускать LaunchSimulation
	/// </summary>
	public void LaunchNewGame()
    {
		OnTick += () => menu.OpenCountryRequests(menu.currentSelectedCountry);

		Countries.ForEach(c => {
			c.presidentName = NameStorage.RandomFullName(Settings.Language);
			c.RandomizeStats();
		});

		//Стартовый Запрос на еду
		Countries[0].regularFood = 0.5d;
		Countries[0].fastFood = 0;
		Countries[0].junkFood = 0;
		Countries[0].FetchRequests.Add(r_food_shortage);

		menu.Launch();
	}
	
	private void StartSimulation()
    {
		if (isStarted)
			return;

		StartCoroutine(LifeTimeUpdate());
		isStarted = true;
    }

	public IEnumerator LifeTimeUpdate()
    {
        while (true)
        {
            yield return new WaitForSeconds(1);
			tickTimer.value ++;

			if(tickTimer.value == TickSpeed)
            {
				//анимация таймера
				LeanTween.color(tickTimerFill.rectTransform, new Color(1, 1, 1, 0), 1);
				yield return new WaitForSeconds(1);
				tickTimerFill.color = Color.white;

				tickTimer.value = 0;
				GloabalTick();
			}
        }
    }

	private void UpdateDayCounter()
    {
		dayCounter.text = Settings.Language switch
		{
			Settings.Languages.Russian => "День " + ticks,
			Settings.Languages.English => "Day " + ticks,
			_ => "Unknown Language",
		};
	}

	public void GloabalTick()
    {
		Debug.Log("<color=#0fb>Simulation has been updated</color>");
		ticks++;

		UpdateDayCounter();

		foreach (var country in Countries)
		{
			if (country.IsDead)
            {
				country.FetchRequests = new();
				country.SignalEvents();
				continue;
			}
			SetRandomFoodChoice();
			country.Tick();
			country.FetchRequests = FetchRequests(country);
		}
		OnTick.Invoke();
		CheckConflict();
		SetRandomCountryEvent();
	}

	private List<CountryRequest> FetchRequests(Country country)
	{

		var requestList = new List<CountryRequest>();

		if (country.IsDead) //на всякий
			return requestList;

		double totalFood = country.TotalFood;
		double totalPopulation = country.TotalPopulation;
		double maxPopulation = country.MaxPopulation;

		double foodRequired = country.FoodRequired;
		double medicineRequired = country.MedicineRequired;
		double buildSuppliesRequired = country.BuildSuppliesRequired;
		double workSuppliesRequired = country.WorkSuppliesRequired;

		if (totalFood <= 0d)
			requestList.Add(r_acute_food_shortage);
		else if (totalFood <= foodRequired)
			requestList.Add(_randomFoodRequest);

		if ((medicineRequired != 0d) && (country.medicineSupplies <= medicineRequired))
			requestList.Add(r_medicine_shortage);

		if ((buildSuppliesRequired != 0d) && (country.buildSupplies <= buildSuppliesRequired))
			requestList.Add(r_build_supplies_shortage);

		if ((workSuppliesRequired != 0d) && (country.workSupplies <= workSuppliesRequired))
			requestList.Add(r_work_supplies_shortage);

		if (totalPopulation < (maxPopulation / 10d))
			requestList.Add(r_migrants);

		return requestList;
	}


	public CountryWarConflict CheckConflict()
	{
		Country warOffendingCountry = null;
		Country warDefendingCountry = null;

		foreach (var country in Countries)
		{
			if (country.IsDead)
				continue;

			if ((warOffendingCountry == null) && (country.angerFamine >= country.angerMax) && (country.currentWar == null))
			{
				warOffendingCountry = country;
				continue;
			}

			// Поиск наиболее выгодной страны
			double victimFoodAvailable = warDefendingCountry?.TotalFood ?? 0d;

			if ((country.TotalFood > victimFoodAvailable) && (country.currentWar == null))
				warDefendingCountry = country;
		}

		// Если хотя бы одна из стран не была найдена или уже находится в войне, она идет нахуй
		if (warOffendingCountry == null) return null;
		if (warOffendingCountry.currentWar != null) return null;

		if (warDefendingCountry == null) return null;
		if (warDefendingCountry.currentWar != null) return null;

		// Если все хорошо, начинается война

		int offendingId = Countries.IndexOf(warOffendingCountry);
		int defendingId = Countries.IndexOf(warDefendingCountry);

		var conflict = new CountryWarConflict(offendingId, defendingId);
		conflict.Begin();

		
		NewsMenu.UpdateNews(new NewsArticle($"Вооруженный Конфликт Между {conflict.offending.Name} и {conflict.defending.Name}",
			$"Кровавые Новости! Срочное Включение" +
			$"\nВ настоящее время из-за нехватки ресурсов {conflict.offending.Name} начала военный" +
			$"\nВооруженный конфликт против {conflict.defending.Name}"));

		return conflict;
	}


	private void SetRandomCountryEvent()
    {
		//анлок евентов
		if (ticks > 15)
			InfectionPermitted = true;
		if (ticks > 25)
			AliensInvasionPermitted = true;



		int randomEvent = UnityEngine.Random.Range(0, 10);
		int randomCountryId = UnityEngine.Random.Range(0, Countries.Count);

        switch (randomEvent)
        {
			case 1:
				if (AliensInvasionPermitted)
					Debug.Log("ПРИШЕЛЬЦЫ У-У-У");
				break;
			case 2:
				if (InfectionPermitted)
                {
					if(Countries[randomCountryId].IsDead)
						randomCountryId = UnityEngine.Random.Range(0, Countries.Count); //Если и со второго раза выберет мертвую страну - увы :(

					InfectCountry(randomCountryId);
				}
					
				break;
		}

    }
	/// <summary>
	/// Заражает страну рандомным вирусом
	/// </summary>
	/// <param name="country"></param>
	private void InfectCountry(int countryId)
    {
		int randomVirus = UnityEngine.Random.Range(0, KnownInfections.Infections.Count);
		CountryInfection virus = KnownInfections.Infections[randomVirus];
		virus.countryId = countryId;


		virus.Begin();
	}

	private void SetRandomFoodChoice()
    {
		int randomFoodChoice = UnityEngine.Random.Range(0, 3);
		switch (randomFoodChoice)
		{
			case 0:
				_randomFoodRequest = r_food_shortage;
				break;

			case 1:
				_randomFoodRequest = r_fastfood_shortage;
				break;

			case 2:
				_randomFoodRequest = r_junkfood_shortage;
				break;

			default:
				throw new Exception($"Неверный диапазон случайного выбора еды. Ожидание: 0-2, реальность: {randomFoodChoice}");
		}
	}

}


/// <summary>
/// Math for type Double
/// Свой самописный Математический Класс для более быстрой адаптации кода симуляции
/// </summary>
public class MathD
{
	public static double Min(double a, double b) => (a <= b) ? a : b;

	public static double Max(double a, double b) => (a >= b) ? a : b;

	public static double Floor(double value) => Math.Floor(value);

	public static double Ceiling(double value) => Math.Ceiling(value);

	public static double Clamp(double value, double min, double max)
	{
		if (value < min)
			return min;
		else if (value > max)
			return max;

		return value;
	}

	public static double Exp(double value) => Math.Exp(value);

	public static double Lerp(double start, double end, double t) => start + (end - start) * t;
}
