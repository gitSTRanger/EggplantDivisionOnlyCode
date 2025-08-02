using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;

public class Laboratory : MonoBehaviour
{
    public static int EP_MinCount = 1, CellLimitCount = 100, EP_CountAddOnce = 1;
    public static float EP_respawnCooldown = 2.5f; //2.5f стартовае значение

    // Макс Кол-во клеток
    public static int CellLimitLevel = 1, CellLimitPrice = 50;
    public const int CELL_LIMIT_PRICE_INCREASE = 10,MAX_CELL_LIMIT_LEVEL = 5;

    // Скорость деления
    public static int SpeedDivisionLevel = 1, SpeedDivisionPrice = 20;
    public const int SPEED_DIVISION_PRICE_INCREASE = 10, MAX_SPEED_DIVISION_LEVEL = 4;

    // Почкование Клеток
    public static int BuddingLevel = 1, BuddingPrice = 30;
    public const int BUDDING_PRICE_INCREASE = 15, MAX_BUDDING_LEVEL = 4;

    // Тапы
    public static int TapsLimit = 10, TapsPrice = 15; // стартовое значение кол-во тапов по экрану
    public const int TAPS_PRICE_INCREASE = 10, MIN_TAPS_LIMIT= 2;

    

    [SerializeField] private Item moleculeCurrency;

    public void UpgradeDivisionSpeed()
    {
        if (moleculeCurrency.totalCount < SpeedDivisionPrice || SpeedDivisionLevel >= MAX_SPEED_DIVISION_LEVEL)
            return;

        

        moleculeCurrency.totalCount -= SpeedDivisionPrice;
        SpeedDivisionPrice += SPEED_DIVISION_PRICE_INCREASE;
        SpeedDivisionLevel++;

        EP_respawnCooldown = EP_respawnCooldown - 0.5f;
    }

    public void UpgradeDoubleDivision()
    {
        if (moleculeCurrency.totalCount < BuddingPrice || BuddingLevel >= MAX_BUDDING_LEVEL)
            return;

        moleculeCurrency.totalCount -= BuddingPrice;
        BuddingPrice += BUDDING_PRICE_INCREASE;
        BuddingLevel++;


        EP_CountAddOnce = BuddingLevel;
    }


    public void UpgradeTaps()
    {
        if (moleculeCurrency.totalCount < TapsPrice || TapsLimit <= MIN_TAPS_LIMIT)
            return;

        moleculeCurrency.totalCount -= TapsPrice;
        TapsLimit -=2;
        TapsPrice += TAPS_PRICE_INCREASE;
    }

    public void UpgradeCellLimit()
    {
        if (moleculeCurrency.totalCount < CellLimitPrice || CellLimitLevel >= MAX_CELL_LIMIT_LEVEL)
            return;

        moleculeCurrency.totalCount -= CellLimitPrice;
        CellLimitPrice += CELL_LIMIT_PRICE_INCREASE;
        CellLimitLevel++;


        CellLimitCount += 50;
    }



}
