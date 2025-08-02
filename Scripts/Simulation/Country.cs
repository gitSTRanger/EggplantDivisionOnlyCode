using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

[System.Serializable]
public sealed class Country
{
	public delegate void NoArgEvent(Country sender);
	public delegate void EggplantConquerEvent(Country sender, double fraction);
	public delegate void NewPresidentEvent(Country sender, string oldName, string newName);

	public Country()
	{ }

	public Country(string name)
	{
		Name = name;
	}

	public string Name = "Unnamed Country";
	public uint populationHardCap = 1_000_000u;

	// Формулы масштабирования
	public uint ratio = 1000u;
	public double foodRatio = 0.75d;
	public double medicineRatio = 0.50d;
	public double buildSuppliesRatio = 0.80d;
	public double workSuppliesRatio = 1.00d;

	// Фактор скорости приближения требований до их максимального значения
	// (чем меньше, тем больше требования со старта)
	public double curvature = 2d;
	// Максимальные ограничения требований
	public double foodDemandCap = 1.5d;
	public double medicineDemandCap = 1.25d;
	// buildSuppliesDemandCap не уместен
	public double workSuppliesDemandCap = 0.50d;

	public double angerMax = 10.0d;
	public double angerIncrease = 1.0d;
	public double angerDecrease = 0.5d;

	// Жизнидеятельность
	public double cities = 0d;
	public double companies = 0d;

	// Население
	public double regularPopulation = 1000d;
	public double eggplantPopulation = 0d;
	public double supermanPopulation = 0d;

	// Ресурсы расходники
	public double regularFood = 4d;
	public double fastFood = 4d;
	public double junkFood = 4d;

	public double medicineSupplies = 10d;
	public double buildSupplies = 5d;
	public double workSupplies = 5d;

	// Уровни Недовльства
	public double angerFamine { get; private set; } = 0.0d; // Еда
	public double angerSickness { get; private set; } = 0.0d; // Медицина
	public double angerOverpopulation { get; private set; } = 0.0d; // Перенаселение
	public double angerUnemployment { get; private set; } = 0.0d; // Безработица
	public double angerMigrants { get; private set; } = 0.0d; // Мигранты
	public double angerSupermen { get; private set; } = 0.0d; // Супер люди

	// Ивенты
	public ManualEvent<NoArgEvent> Died = new();
	public ManualEvent<NoArgEvent> FoodEnded = new();
	public ManualEvent<NoArgEvent> MedicineEnded = new();
	public ManualEvent<NoArgEvent> BuildSuppliesEnded = new();
	public ManualEvent<NoArgEvent> WorkSuppliesEnded = new();
	public ManualEvent<NoArgEvent> PopulationShortage = new();
	public ManualEvent<EggplantConquerEvent> EggplantConquer = new();
	public ManualEvent<NewPresidentEvent> NewPresident = new();

	public ManualEvent<NoArgEvent> FirstSupermenApperance = new();
	public ManualEvent<NoArgEvent> AngrySupermens = new();

	public ManualEvent<NoArgEvent> MaxAngerFamine = new();
	public ManualEvent<NoArgEvent> MaxAngerSickness = new();
	public ManualEvent<NoArgEvent> MaxAngerOverpopulation = new();
	public ManualEvent<NoArgEvent> MaxAngerUnemployment = new();
	public ManualEvent<NoArgEvent> MaxAngerMigrants = new();
	public ManualEvent<NoArgEvent> MaxAngerSupermen = new();

	// Прочее
	public CountryWarConflict currentWar = null;
	public string presidentName = String.Empty;
	public List<CountryInfection> infections = new();

	public float supermenKindnessMax = 10f;
	public float supermenKindness = 10f;

	public List<CountryRequest> FetchRequests = new();


	public double TotalPopulation
	{
		get => regularPopulation + eggplantPopulation;
	}

	public double MaxPopulation
	{
		get => cities * ratio;
	}

	public double Birthrate
	{
		get
		{
			if (TotalPopulation <= 0d)
				return 0.00d;

			if (TotalPopulation >= populationHardCap)
				return 0.00d;

			bool isOverpopulated = TotalPopulation >= (MaxPopulation + ratio);
			bool enoughFood = TotalFood >= FoodRequired;
			bool enoughMedicine = medicineSupplies >= MedicineRequired;
			bool enoughBuildSupplies = buildSupplies >= BuildSuppliesRequired;
			bool enoughWorkSupplies = workSupplies >= WorkSuppliesRequired;

			// Если все условия соблюдены, то рождаемость высокая
			// Если не соблюдено одно из условий, то рождаемость снижается
			double birthrate = 0.20d;

			if (!enoughFood)
				birthrate *= 0.50d;

			if (!enoughMedicine)
				birthrate *= 0.50d;

			if (!enoughBuildSupplies)
				birthrate *= 0.75d;

			if (!enoughWorkSupplies)
				birthrate *= 0.75d;

			// Количество население упирается в потолок, поэтому рождаемость падает
			if (isOverpopulated)
				birthrate = MathD.Lerp(birthrate, 0.00d, MathD.Clamp(value: TotalPopulation / (MaxPopulation + ratio), min: 0d, max: 1d));

			return birthrate;
		}
	}

	public double RegularMortality
	{
		get
		{
			if (regularPopulation <= 0d)
				return 0.00d;

			double regularMortality = 0.10d;

			if (TotalFood == 0d)
				regularMortality *= 1.50d;

			if (medicineSupplies == 0d)
				regularMortality *= 2.00d;

			if (currentWar != null)
			{
				regularMortality *= currentWar.IsOffending(this)
					? 1.50d
					: 2.50d;
			}

			return regularMortality;
		}
	}

	public double EggplantMortality
	{
		get
		{
			if (eggplantPopulation <= 0d)
				return 0.00d;

			double eggplantMortality = 0.00d;

			if (TotalFood == 0d)
				eggplantMortality = 0.25d;

			if (currentWar != null)
			{
				eggplantMortality = currentWar.IsOffending(this)
					? 0.25d
					: 0.50d;
			}

			return eggplantMortality;
		}
	}

	public double TotalMortality
	{
		get
		{
			if (TotalPopulation <= 0d)
				return 0d;

			double regularDeaths = regularPopulation * RegularMortality;
			double eggplantDeaths = eggplantPopulation * EggplantMortality;

			return (regularDeaths + eggplantDeaths) / TotalPopulation;
		}
	}

	public bool IsDead
	{
		get => TotalPopulation + supermanPopulation <= 0.4d; //чтобы число жителей при мертвой стране всегда было 0
	}

	public double TotalFood
	{
		get => regularFood + fastFood + junkFood;
	}

	public double FoodRequired
	{
		get
		{
			double requirement = foodDemandCap * (1 - MathD.Exp(-TotalPopulation / (ratio * curvature))) * foodRatio;

			if (currentWar != null)
				requirement *= 2.0d;

			return requirement;
		}
	}

	public double MedicineRequired
	{
		get
		{
			double requirement = medicineDemandCap * (1 - MathD.Exp(-regularPopulation / (ratio * curvature))) * medicineRatio;

			if (currentWar != null)
				requirement *= 2.0d;

			if (infections.Count > 0)
					 requirement += regularPopulation * InfectionFraction * infections.Count / ratio;

			return requirement;
		}
	}

	public double BuildSuppliesRequired
	{
		get
		{
			double maxPopulation = MaxPopulation;
			double totalPopulation = TotalPopulation;

			// Не требовать стройматериалы если лимит превышен
			if (totalPopulation >= populationHardCap)
				return 0d;

			// Высчитываем из разницы населения требуемое кол-во новых городов
			// + ratio чтобы было место разгуляться
			double populationDifference = totalPopulation + ratio - maxPopulation;
			if (populationDifference <= 0d)
				return 0d;

			double requiredNewCities = MathD.Ceiling(populationDifference / ratio);
			// Преобразуем в кол-во стройматериалов
			return requiredNewCities * buildSuppliesRatio;
		}
	}

	public double WorkSuppliesRequired
	{
		get => (currentWar == null)
			? workSuppliesDemandCap * (1 - MathD.Exp(-TotalPopulation / (ratio * curvature * 2d))) * workSuppliesRatio /* умножается на 2 из-за расчета кол-ва компаний */
			: 0d;
	}

	public double TotalAnger
	{
		get => angerFamine + angerSickness + angerOverpopulation + angerUnemployment + angerMigrants + angerSupermen;
	}

	public double InfectionFraction
	{
		get
		{
			var highestFraction = 0.00d;

			foreach (var infection in infections)
			{
				if (infection.fractionInfected > highestFraction)
					highestFraction = infection.fractionInfected;
			}

			return highestFraction;
		}
	}

	public void RandomizeStats()
	{
		regularPopulation = UnityEngine.Random.Range(ratio, ratio * 3);

		

		regularFood = UnityEngine.Random.Range(1, 2 * (float)FoodRequired);
		fastFood = UnityEngine.Random.Range(0, (float)FoodRequired);
		junkFood = UnityEngine.Random.Range(0, (float)FoodRequired);

		medicineSupplies = UnityEngine.Random.Range((float)MedicineRequired, 8 * (float)MedicineRequired);
		buildSupplies = UnityEngine.Random.Range(3, 6);
		workSupplies = UnityEngine.Random.Range(5, 8);
	}

	public void Tick()
	{
		KillOff();
		ConsumeFood();
		Reproduce();
		BuildCities();
		Work();
		Fight();
		SignalEvents();

		infections.ForEach(i => i.Tick());


		// Спермены
		if (supermanPopulation > 0d)
		{
			supermenKindness = Math.Clamp(
				value: supermenKindness + UnityEngine.Random.Range(-1.5f, 1.5f),
				min: 0f,
				max: supermenKindnessMax
			);

			if (supermenKindnessMax - supermenKindness > supermenKindnessMax / 2f)
            {
				angerSupermen = MathD.Clamp(value: angerSupermen + angerIncrease, min: 0d, max: angerMax);
				cities--;
			}
			else
				angerSupermen = MathD.Clamp(value: angerSupermen - angerDecrease, min: 0d, max: angerMax);
		}
		else
		{
			supermenKindness = supermenKindnessMax;
		}
	}



	public void KillOff()
	{
		double regularMortality = RegularMortality;
		double eggplantMortality = EggplantMortality;

		// Негодование обычных людей о болезнях
		if (regularPopulation >= 1d)
		{
			double medicineRequired = MedicineRequired;
			medicineSupplies = MathD.Max(medicineSupplies - medicineRequired, 0d);

			if ((medicineRequired > 0d) && (medicineSupplies == 0d))
				angerSickness = MathD.Clamp(value: angerSickness + angerIncrease, min: 0d, max: angerMax);
			else
				angerSickness = MathD.Clamp(value: angerSickness - angerDecrease, min: 0d, max: angerMax);
		}
		else supermanPopulation = 0;

		// Смерть обычных
		if (regularPopulation > 10d)
			regularPopulation -= MathD.Floor(regularPopulation * regularMortality);
		else
			regularPopulation = MathD.Max(regularPopulation - 2d, 0d);

		// Смерть баклажановых
		if (eggplantPopulation > 10d)
			eggplantPopulation -= MathD.Floor(eggplantPopulation * eggplantMortality);
		else
			eggplantPopulation = MathD.Max(eggplantPopulation - 1d, 0d);

		// Нет президента если страна мертва
		if (IsDead)
			presidentName = NameStorage.SetNone(Settings.Language);
	}

	private void ConsumeFood()
	{
		double remainder = FoodRequired;

		if ((regularFood > 0d) && (remainder > 0d))
		{
			double consumeAmount = MathD.Min(regularFood, remainder);
			regularFood -= consumeAmount;
			remainder -= consumeAmount;
		}

		if ((fastFood > 0d) && (remainder > 0d))
		{
			double consumeAmount = MathD.Min(fastFood, remainder);
			fastFood -= consumeAmount;
			remainder -= consumeAmount;
		}

		if ((junkFood > 0d) && (remainder > 0d))
		{
			double consumeAmount = MathD.Min(junkFood, remainder);
			junkFood -= consumeAmount;
			remainder -= consumeAmount;
		}

		// Негодование если нужда еды удовлетворена не полностью
		if (remainder > 0d)
			angerFamine = MathD.Clamp(value: angerFamine + angerIncrease, min: 0d, max: angerMax);
		else
			angerFamine = MathD.Clamp(value: angerFamine - angerDecrease, min: 0d, max: angerMax);
	}

	private void Reproduce()
	{
		if (TotalFood == 0d)
			return;

		double birthrate = Birthrate;

		// Негодовать только если не превышен лимит населения
		if ((birthrate <= 0.05d) && (TotalPopulation < populationHardCap))
			angerOverpopulation = MathD.Clamp(value: angerOverpopulation + angerIncrease, min: 0d, max: angerMax);
		else
			angerOverpopulation = MathD.Clamp(value: angerOverpopulation - angerDecrease, min: 0d, max: angerMax);

		regularPopulation += regularPopulation * birthrate;
		eggplantPopulation += eggplantPopulation * birthrate;
	}

	private void BuildCities()
	{
		double suppliesRequired = BuildSuppliesRequired;

		if (suppliesRequired == 0d)
			return;

		if (buildSupplies <= suppliesRequired)
		{
			cities += MathD.Floor(buildSupplies / buildSuppliesRatio);
			buildSupplies = 0d;
			return;
		}

		cities += suppliesRequired / buildSuppliesRatio;
		buildSupplies -= suppliesRequired;
	}

	private void Work()
	{
		double suppliesRequired = WorkSuppliesRequired;

		companies = TotalPopulation / ratio / 2d;
		workSupplies = MathD.Max(workSupplies - suppliesRequired, 0d);

		if ((workSupplies < suppliesRequired) && (suppliesRequired != 0d))
			angerUnemployment = MathD.Clamp(value: angerUnemployment + angerIncrease, min: 0d, max: angerMax);
		else
			angerUnemployment = MathD.Clamp(value: angerUnemployment - angerDecrease, min: 0d, max: angerMax);
	}

	private void Fight()
	{
		// Воевать тогда и только тогда когда есть с кем воевать ☝
		if (currentWar == null) return;

		currentWar.Tick(this);

		// Если противоположная сторона умерла, войну можно считать оконченой
		// и ресурсы противника можно забирать
		var opposite = currentWar.OppositeSide(this);
		if (opposite.IsDead)
		{
			currentWar.TakeResources(this);
			currentWar.OnWarEnded(this);
			currentWar.End();
		}
	}

	public void SignalEvents()
	{
		const double ChillThreshold = 2.0d;

		

		// Если страна умерла, то на что они еще могут жаловаться?
		if (IsDead)
		{
			Died.Invoke(this);
			return;
		}
		else
			Died.Reset();

		if (TotalFood < FoodRequired)
			if (TotalFood <= 0d)
			FoodEnded.Invoke(this);
		else if (TotalFood >= FoodRequired)
			FoodEnded.Reset();

		if (medicineSupplies < MedicineRequired)
			if (medicineSupplies <= 0d)
				MedicineEnded.Invoke(this);
			else if (medicineSupplies >= MedicineRequired)
				MedicineEnded.Reset();

		if (buildSupplies < BuildSuppliesRequired)
			if (buildSupplies <= 0d)
				BuildSuppliesEnded.Invoke(this);
			else if (buildSupplies >= BuildSuppliesRequired)
				BuildSuppliesEnded.Reset();

		if (workSupplies < WorkSuppliesRequired)
			if (workSupplies <= 0d)
				WorkSuppliesEnded.Invoke(this);
			else if (workSupplies >= WorkSuppliesRequired)
				WorkSuppliesEnded.Reset();

		if (TotalPopulation <= ratio / 10d)
			PopulationShortage.Invoke(this);
		else
			PopulationShortage.Reset();

		double eggplantFraction = eggplantPopulation / TotalPopulation;
		// Вызов ивента если баклажанов больше половины всего населения
		// Шанс повтора такого события минимален, поэтому без сброса
		if (eggplantFraction >= 0.5d)
			EggplantConquer.Invoke(this, eggplantFraction);

		if ((TotalAnger >= angerMax) && !NewPresident.HasSignaled)
		{
			var oldName = presidentName;
			var newName = NameStorage.RandomFullName(Settings.Language);

			presidentName = newName;
			NewPresident.Invoke(this, oldName, newName);
		}
		else if (TotalAnger <= angerMax / 2d)
			NewPresident.Reset();

		if (angerFamine >= angerMax)
			MaxAngerFamine.Invoke(this);
		else if (angerFamine <= angerMax / ChillThreshold)
			MaxAngerFamine.Reset();

		if (angerSickness >= angerMax)
			MaxAngerSickness.Invoke(this);
		else if (angerSickness <= angerMax / ChillThreshold)
			MaxAngerSickness.Reset();

		if (angerOverpopulation >= angerMax)
			MaxAngerOverpopulation.Invoke(this);
		else if (angerOverpopulation <= angerMax / ChillThreshold)
			MaxAngerOverpopulation.Reset();

		if (angerUnemployment >= angerMax)
			MaxAngerUnemployment.Invoke(this);
		else if (angerUnemployment <= angerMax / ChillThreshold)
			MaxAngerUnemployment.Reset();

		if (angerMigrants >= angerMax)
			MaxAngerMigrants.Invoke(this);
		else if (angerMigrants <= angerMax / ChillThreshold)
			MaxAngerMigrants.Reset();

		if (angerSupermen >= angerMax)
			MaxAngerSupermen.Invoke(this);
		else if (angerSupermen <= angerMax / ChillThreshold)
			MaxAngerSupermen.Reset();

		if (supermenKindness < (supermenKindnessMax / 2))
			AngrySupermens.Invoke(this);
		else
			AngrySupermens.Reset();

		if (supermanPopulation > 1)
			FirstSupermenApperance.Invoke(this);
		else
			FirstSupermenApperance.Reset();
	
	}
}


public sealed class ManualEvent<TDelegate> where TDelegate : Delegate
{
	private TDelegate eventDelegate;
	private bool signaled = false;
	private readonly object sync = new();

	public bool HasSignaled => signaled;

	public void Invoke(params object[] args)
	{
		lock (sync)
		{
			if (signaled) return;

			signaled = true;
			eventDelegate?.DynamicInvoke(args);
		}
	}

	public void Reset()
	{
		lock (sync)
			signaled = false;
	}

	public void Subscribe(TDelegate handler)
	{
		lock (sync)
			eventDelegate = (TDelegate)Delegate.Combine(eventDelegate, handler);
	}

	public void Unsubscribe(TDelegate handler)
	{
		lock (sync)
			eventDelegate = (TDelegate)Delegate.Remove(eventDelegate, handler);
	}
}



public static class NameStorage
{
	private static readonly List<string> FirstNamesRus = new()
	{
		"Александр",
		"Дмитрий",
		"Сергей",
		"Андрей",
		"Владимир",
		"Михаил",
		"Юрий",
		"Николай",
		"Евгений",
		"Иван",
		"Олег",
		"Вадим",
		"Артем",
		"Игорь",
		"Роберт",
		"Роман",
		"Анатолий",
		"Борис",
		"Богдан",
		"Павел",
		"Петр",
		"Савелий",
		"Лаврентий",
		"Константин",
		"Валентин",
		"Григорий",
		"Виталий",
		"Владислав",
		"Георгий",
		"Федор",
		"Митрофан",
		"Кузьма",
		"Василий",
		"Валерий",
		"Кирилл"
	};

	public static readonly List<string> LastNamesRus = new()
	{
		"Смирнов",
		"Иванов",
		"Кузнецов",
		"Попов",
		"Васильев",
		"Петров",
		"Соколов",
		"Михайлов",
		"Новиков",
		"Фёдоров",
		"Морозов",
		"Волков",
		"Алексеев",
		"Лебедев",
		"Семёнов",
		"Егоров",
		"Павлов",
		"Козлов",
		"Степанов",
		"Николаев",
		"Миронов",
		"Руденко",
		"Доенко",
		"Ермоленко",
		"Поповян",
		"Дегтярев",
		"Зайцев",
		"Барсуков",
		"Малышев",
		"Поводырев",
		"Злобин",
		"Зотов",
		"Зоткин",
		"Зубов",
		"Джалагония",
		"Голубев",
		"Голиков",
		"Воронин",
		"Ковалев",
		"Булгаков",
		"Бычков",
		"Пушкин",
		"Балака",
		"Борщ",
		"Смаркалов",
		"Пузиков",
		"Сосков",
		"Череп",
		"Противень",
		"Худяков",
		"Бледнов",
		"Кеян",
		"Триус",
		"Скорик",
		"Косоногов",
		"Гунько",
		"Григорьев",
		"Бурда",
		"Ковабанга",
		"Киселев",
		"Мякиш",
		"Интралигатор",
		"Баклажанов",
		"Гойда",
		"Степанец",
		"Великий",
		"Федорец"
	};

	private static readonly List<string> FirstNames = new()
	{
		"James",
		"John",
		"Robert",
		"Michael",
		"William",
		"David",
		"Richard",
		"Charles",
		"Joseph",
		"Thomas",
		"Mary",
		"Mike",
		"Chester", // In the end It doesn't even matter
		"Jennifer",
		"Linda",
		"Patricia",
		"Elizabeth",
		"Susan",
		"Jessica",
		"Sarah",
		"Karen",
		"Nancy",
		"Walter",
		"Borsch",
		"Darryl",
		"Rick"
	};

	private static readonly List<string> LastNames = new()
	{
		"Smith",
		"Johnson",
		"Williams",
		"Brown",
		"Jones",
		"Garcia",
		"Miller",
		"Davis",
		"Rodriguez",
		"Martinez",
		"Anderson",
		"Wilson",
		"Taylor",
		"Moore",
		"Jackson",
		"Martin",
		"Lee",
		"Perez",
		"Thompson",
		"White",
		"Asshole",
		"Dickson",
		"Grimes",
		"Bennington", // Breaking the Habbits
		"Shinoda"
	};

	public static string RandomFullName(Settings.Languages language)
	{
		var firstNameList = language switch
		{
			Settings.Languages.Russian => FirstNamesRus,
			Settings.Languages.English => FirstNames,
			_ => throw new Exception($"Неизвестный язык '{language}'")
		};

		var lastNameList = language switch
		{
			Settings.Languages.Russian => LastNamesRus,
			Settings.Languages.English => LastNames,
			_ => throw new Exception($"Неизвестный язык '{language}'")
		};

		var firstName = firstNameList[UnityEngine.Random.Range(0, firstNameList.Count)];
		var lastName = lastNameList[UnityEngine.Random.Range(0, lastNameList.Count)];

		return $"{firstName} {lastName}";
		
	}

	public static string SetNone(Settings.Languages languages)
    {
		string nonePresident = Settings.Language switch
		{
			Settings.Languages.Russian => "Нет",
			Settings.Languages.English => "None",
			_ => ""
		};

		return nonePresident;
    }


}