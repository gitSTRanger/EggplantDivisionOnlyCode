using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

[System.Serializable]
public sealed class CountryWarConflict
{
	public delegate void WarEndedEvent(CountryWarConflict sender, Country won);

	public int offendingId;
	public int defendingId;
	public ManualEvent<WarEndedEvent> WarEnded = new();

	public Country offending => CountriesSimulation.Countries[offendingId];
	public Country defending => CountriesSimulation.Countries[defendingId];

	public CountryWarConflict(int offendingId, int defendingId)
    {
		this.offendingId = offendingId;
		this.defendingId = defendingId;
	}

	public void Tick(Country side)
	{
		var opposite = OppositeSide(side);
		opposite.cities = MathD.Max(opposite.cities - opposite.buildSuppliesRatio, 0d);
		opposite.supermanPopulation = MathD.Max(opposite.supermanPopulation - UnityEngine.Random.Range(0, (float)(opposite.supermanPopulation / 2d)), 0d);
		opposite.KillOff();
	}

	public void Begin()
	{
		if (offending.currentWar != null)
			throw new Exception($"У нападающей страны '{offending.Name}' уже идет война со страной '{offending.currentWar.OppositeSide(offending).Name}'");
		offending.currentWar = this;

		if (defending.currentWar != null)
			throw new Exception($"У обороняющей страны '{defending.Name}' уже идет война со страной '{defending.currentWar.OppositeSide(defending).Name}'");
		defending.currentWar = this;
	}

	public void End()
	{
		if (offending.currentWar == this)
			offending.currentWar = null;

		if (defending.currentWar == this)
			defending.currentWar = null;
	}

	public bool IsOffending(Country side)
	{
		return side == offending;
	}

	public bool IsDefending(Country side)
	{
		return side == defending;
	}

	public Country OppositeSide(Country side)
	{
		return IsOffending(side) ? defending : offending;
	}

	public void TakeResources(Country current)
	{
		var opposite = OppositeSide(current);

		// На случай если соотношения разные,
		// важно переводить кол-во припасов в наше соотношение
		current.cities += opposite.cities / opposite.buildSuppliesRatio * current.buildSuppliesRatio;
		opposite.cities = 0;

		current.regularFood += opposite.regularFood / opposite.foodRatio * current.foodRatio;
		opposite.regularFood = 0;

		current.fastFood += opposite.fastFood / opposite.foodRatio * current.foodRatio;
		opposite.fastFood = 0;

		current.junkFood += opposite.junkFood / opposite.foodRatio * current.foodRatio;
		opposite.junkFood = 0;

		current.medicineSupplies += opposite.medicineSupplies / opposite.medicineRatio * current.medicineRatio;
		opposite.medicineSupplies = 0;

		current.buildSupplies += opposite.buildSupplies / opposite.buildSuppliesRatio * current.buildSuppliesRatio;
		opposite.buildSupplies = 0;

		current.workSupplies += opposite.workSupplies / opposite.workSuppliesRatio * current.workSuppliesRatio;
		opposite.workSupplies = 0;
	}

	public void SwapSides()
	{
		var _offendingId = offendingId;
		var _defendingId = defendingId;

		offendingId = _defendingId;
		defendingId = _offendingId;
	}

	public void OnWarEnded(Country won)
	{
		WarEnded.Invoke(this, won);
	}
}