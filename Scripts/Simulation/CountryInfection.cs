using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class KnownInfections
{
	public enum InfectionsName
	{
		Smallpox,
		Measles,
		Anthrax,
		Ebola,
		Plague,
		BlackPlague,
		HIV,
		Flu,
		EggplantFlu,
		David19,
		ZombieVirus,
	}

	public static List<CountryInfection> Infections = new()
	{
		new CountryInfection("Оспа", "Smallpox"),
		new CountryInfection("Корь", "Measles"),
		new CountryInfection("Сибирская Язва", "Anthrax", 0.50d),
		new CountryInfection("Эбола", "Ebola"),
		new CountryInfection("Чума", "Plague", 0.20d),
		new CountryInfection("Черная Чума", "Black Plague", 0.50d),
		new CountryInfection("ВИЧ", "HIV", 0.20d),
		new CountryInfection("Грипп", "Flu"),
		new CountryInfection("Баклажановый Грипп", "Eggplant Flu", 0.30d),
		new CountryInfection("Давид-19","David-19", 0.30d),
		new CountryInfection("Зомби-Вирус", "Zombie-Virus", 0.85d),
	};
}

[System.Serializable]
public class CountryInfection
{
	
	public delegate void NoArgEvent(CountryInfection sender);


	public string Name
	{
		get
		{
			return Settings.Language switch
			{
				Settings.Languages.English => NameEng,
				Settings.Languages.Russian => NameRus,
				_ => "Unknown Language"

			};
		}
	}

	public string NameRus, NameEng;

	// "Процент" заразности
	public double contagiousness = 0.10d;

	public int countryId;
	public double fractionInfected = 0.01d; // 0.01d - стартовый 1% заражения 


	// Ивенты
	public ManualEvent<NoArgEvent> Started= new();
	public ManualEvent<NoArgEvent> Cured = new();
	public ManualEvent<NoArgEvent> HalfInfected = new();
	public ManualEvent<NoArgEvent> FullyInfected = new();

	public Country country => CountriesSimulation.Countries[countryId];

	public CountryInfection(int countryId, string nameRus = "", string nameEng = "", double contagiousness = 0.10d)
	{
		this.countryId = countryId;
		this.NameEng = nameEng;
		this.NameRus = nameRus;
		this.contagiousness = contagiousness;
	}

	public CountryInfection(string nameRus = "", string nameEng = "", double contagiousness = 0.10d)
	{
		this.NameEng = nameEng;
		this.NameRus = nameRus;
		this.contagiousness = contagiousness;
	}

	public void Tick()
	{
		fractionInfected = MathD.Clamp(value: fractionInfected + (fractionInfected * contagiousness), min: 0d, max: 1d);
		SignalEvents();
	}

	public void Begin()
	{
		if (country.infections.Contains(this))
        {
			Debug.Log($"У страны '{country.Name}' уже активна эпидемия вируса '{Name}'");
			return;
		}

		// ЧЕРЕП !!!
		// При создании сохранений переподписывать все евенты заражений из списка инфекций страны
		Started.Subscribe((_) => NewsMenu.SetNewsTemplate(country, (int)NewsMenu.AllNewsList.BeginPandemic, this));
		HalfInfected.Subscribe((_) => NewsMenu.SetNewsTemplate(country, (int)NewsMenu.AllNewsList.Halfinfected, this));
		FullyInfected.Subscribe((_) => NewsMenu.SetNewsTemplate(country, (int)NewsMenu.AllNewsList.FullyInfected, this));
		Cured.Subscribe((_) => NewsMenu.SetNewsTemplate(country, (int)NewsMenu.AllNewsList.CuredInfection, this));


		Started.Invoke(this);
		country.infections.Add(this);
	}

	public void End()
	{
		country.infections.Remove(this);
		Cured.Invoke(this);
	}

	private void SignalEvents()
	{
		//if (fractionInfected <= 0.00d)
			//Cured.Invoke(this);
		//else
			//Cured.Reset();

		if (fractionInfected >= 0.50d)
			HalfInfected.Invoke(this);
		else
			HalfInfected.Reset();

		if (fractionInfected >= 1.00d)
			FullyInfected.Invoke(this);
		else
			FullyInfected.Reset();
	}
}
