using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;
using System.IO;

public class GameDataManager : MonoBehaviour
{
    public static SlotData CURRENT_SLOT; // текущий запущенный слот
    public static int CurrentSlotID = 1; // по дефолту если запустить игру не с меню, то игра будет использовать слот 1 для сохранений
    
    [SerializeField] private SaveManager saveManager;

    [Header("обьект Канваса")]
    [SerializeField] private GameObject canvas;

    [Header("все нужные экземпляры для сбора данных в SlotData")]

    [SerializeField] private ItemStorage inventory;
    [SerializeField] private Item money, cells, molecule;

    [SerializeField] private NewsMenu news;

    [Header("Для последовательного запуска скриптов игры")]
    [SerializeField] private CountriesSimulation simulation;
    [SerializeField] private Division division;
    [SerializeField] private CraftMenu craftMenu;

    
    private bool isNewGame;

    private void OnApplicationQuit() => SaveCurrentSlot();


    private void Awake()
    {
        if(CURRENT_SLOT == null)
        {
            Debug.Log("<color=#f00>Текущий Слот Сохранений Пустой</color>, Выберете Слот Через Меню!");
            return;
        }

        string fileName = CurrentSlotID.ToString();

        //Загрузка Слота Сохранений
        if (File.Exists(Application.persistentDataPath + "/" + fileName + ".json"))
        {
            LoadSlot(CurrentSlotID);
            Debug.Log($"Загрузка Слота Сохранений: {CurrentSlotID}");
        }
        //Если файла сохранения нет, подогнать слот под стартовые значения (под Новую Игру)
        else
        {
            CURRENT_SLOT.InventoryData = WriteDefaultInventoryData(inventory); // присваеваем слоту пустой инвентарь
            isNewGame = true;
            Debug.Log($"Стартовые значения присвоены. Слот: {CurrentSlotID}");
        }
        UnpackSlotData();
        StartCoroutine(SequentialLaunch());
        // автосохранения (подписка)
        CountriesSimulation.OnTick += SaveCurrentSlot;
    }

    IEnumerator SequentialLaunch()
    {
        canvas.SetActive(false);

        // Start delay
        yield return new WaitForSeconds(.1f);

        //1. Запуск Симуляции и рендер вкладок стран
        if (isNewGame)
            simulation.LaunchNewGame();
        else
            simulation.LaunchSimulation();

        yield return new WaitForSeconds(1);

        //2. Запуск деления
        division.Launch();

        yield return new WaitForSeconds(1);

        //3. Запуск Спавна Рецептов и обновление дропдауна вкладок
        craftMenu.Launch();

        yield return new WaitForSeconds(.1f);

        //4. Запуск Новостей
        news.Launch();

        if(isNewGame)
            NewsMenu.SetNewsTemplate(new(), (int)NewsMenu.AllNewsList.StartMessage);

        if(CURRENT_SLOT.NewsData.Count > 0)
            news.LoadNewsFeed(CURRENT_SLOT.NewsData); // каждый елемент = 1 обьект Text

        yield return new WaitForSeconds(1);
        SaveCurrentSlot(); // на всякий
        canvas.SetActive(true);
    }

  

    public void LoadSlot(int slotId)
    {
        string fileName = CurrentSlotID.ToString();

        if (!File.Exists(Application.persistentDataPath + "/" + fileName + ".json"))
        {
            Debug.Log("<color=#f00>Файл не найден</color>");
            return;
        }

        string loadedJson = File.ReadAllText(Application.persistentDataPath + "/" + fileName + ".json");
        CURRENT_SLOT = JsonUtility.FromJson<SlotData>(loadedJson);
    }

    /// <summary>
    /// Записывает в файл значения из CURRENT_SLOT
    /// </summary>
  

    public void SaveCurrentSlot()
    {
        Time.timeScale = 0; // пауза перед сейвом

        string fileName = CurrentSlotID.ToString();

        WriteSlotDataInstance();


        string json_data = JsonUtility.ToJson(WriteSlotDataInstance());
        File.WriteAllText(Application.persistentDataPath + "/" + fileName + ".json", json_data);

        Debug.Log($"Игровой Слот Сохранен {Application.persistentDataPath + "/" + fileName + ".json"}");

        Time.timeScale = 1; // возврат времени после сейва
    }

    /// <summary>
    /// Применение параметров сохранения
    /// </summary>
    private void UnpackSlotData()
    {
        // Inventory Data

        inventory.Storage = CURRENT_SLOT.ConvertInventory(inventory.Storage);
        money.totalCount = CURRENT_SLOT.MoneyCount;
        molecule.totalCount = CURRENT_SLOT.MoleculeCount;
        cells.totalCount = CURRENT_SLOT.CellsCount;

        // Laboratory

        Laboratory.CellLimitCount = CURRENT_SLOT.CellLimitCount;
        Laboratory.EP_CountAddOnce = CURRENT_SLOT.EP_CountAddOnce;
        Laboratory.EP_respawnCooldown = CURRENT_SLOT.EP_respawnCooldown;

        Laboratory.CellLimitLevel = CURRENT_SLOT.CellLimitLevel;
        Laboratory.CellLimitPrice = CURRENT_SLOT.CellLimitPrice;

        Laboratory.SpeedDivisionLevel = CURRENT_SLOT.SpeedDivisionLevel;
        Laboratory.SpeedDivisionPrice = CURRENT_SLOT.SpeedDivisionPrice;

        Laboratory.BuddingLevel = CURRENT_SLOT.BuddingLevel;
        Laboratory.BuddingPrice = CURRENT_SLOT.BuddingPrice;

        Laboratory.TapsLimit = CURRENT_SLOT.TapsLimit;
        Laboratory.TapsPrice = CURRENT_SLOT.TapsPrice;

        // Simulation Data

        KnownInfections.Infections = CURRENT_SLOT.InfectionList;

        CountriesSimulation.ticks = CURRENT_SLOT.Ticks;

        CountriesSimulation.Countries = CURRENT_SLOT.Countries;

        // News Data Записываеться там же где и вызывается
    }

   /// <summary>
   /// Записывает Текущие значения инвентаря
   /// </summary>
   /// <param name="inv"></param>
   /// <returns></returns>
    private List<ItemData> WriteInventoryData(ItemStorage inv)
    {
        List<ItemData> writedStorage = new();

        foreach (var item in inventory.Storage)
            writedStorage.Add(new ItemData(item));

        return writedStorage;
    }

    /// <summary>
    /// Записывает дефолтные значения инвентаря (кол-во всех предметов 0)
    /// </summary>
    /// <param name="inv"></param>
    /// <returns></returns>
    private List<ItemData> WriteDefaultInventoryData(ItemStorage inv)
    {
        List<ItemData> writedStorage = new();

        foreach (var item in inventory.Storage)
            writedStorage.Add(new ItemData(item, 0));

        return writedStorage;
    }

    private List<string> WriteNewsFeedData(List<Text> newsFeed)
    {
        List<string> writedNewsFeed = new();

        foreach (var textObj in newsFeed)
        {
            writedNewsFeed.Add(textObj.text);
        }

        return writedNewsFeed;
    }


    /// <summary>
    /// Записывает текущии настройки игры в SlotData
    /// </summary>
    /// <returns></returns>
    SlotData WriteSlotDataInstance() => new()
    {
        // Inventory Data

        InventoryData = WriteInventoryData(inventory),
        MoneyCount = money.totalCount,
        MoleculeCount = molecule.totalCount,
        CellsCount = cells.totalCount,

        // Loboratory

        CellLimitCount = Laboratory.CellLimitCount,
        EP_CountAddOnce = Laboratory.EP_CountAddOnce,
        EP_respawnCooldown = Laboratory.EP_respawnCooldown,

        CellLimitLevel = Laboratory.CellLimitLevel,
        CellLimitPrice = Laboratory.CellLimitPrice,

        SpeedDivisionLevel = Laboratory.SpeedDivisionLevel,
        SpeedDivisionPrice = Laboratory.SpeedDivisionPrice,

        BuddingLevel = Laboratory.BuddingLevel,
        BuddingPrice = Laboratory.BuddingPrice,

        TapsLimit = Laboratory.TapsLimit,
        TapsPrice = Laboratory.TapsPrice,

        // Simulation Data

        InfectionList = KnownInfections.Infections,

        Ticks = CountriesSimulation.ticks,

        Countries = CountriesSimulation.Countries,

        // News Data

        NewsData = WriteNewsFeedData(news.newsFeed), // каждый елемент = 1 обьект Text
    };

}
