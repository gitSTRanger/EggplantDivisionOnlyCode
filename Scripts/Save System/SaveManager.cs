using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;

public class SaveManager: MonoBehaviour
{
    private string settingsFileName = "GameSettings";


    private void Awake()
    {
        LoadSettings();
    }

    private void OnApplicationQuit()
    {
        SaveSettings();
    }

    public void LoadSettings()
    {
        if (!File.Exists(Application.persistentDataPath + "/" + settingsFileName + ".json"))
        {
            SaveSettings();
            LoadSettings();
            return;
        }

        string loadedJson = File.ReadAllText(Application.persistentDataPath + "/" + settingsFileName + ".json");
        SettingsData loadedData = JsonUtility.FromJson<SettingsData>(loadedJson);

        SetSettings(loadedData);
    }

    public void SaveSettings()
    {
        string json_data = JsonUtility.ToJson(WritedSettingsInstance);
        File.WriteAllText(Application.persistentDataPath + "/" + settingsFileName + ".json", json_data);

        Debug.Log("Найстройки Сохранены");
    }

    /// <summary>
    /// Перезаписывает значения Settings из экземпляра SettingsData
    /// </summary>
    /// <param name="data"></param>
    private void SetSettings(SettingsData data)
    {
        Settings.Language = data._Language;
        Settings.MAX_EGGPANT_CELLS_POOl_SIZE = data._MAX_EGGPANT_CELLS_POOl_SIZE;
        Settings.EnabledSounds = data._EnabledSounds;
        Settings.EnableNum = data._EnableNum;
        Settings.EnableTapWave = data._EnableTapWave;
    }

    /// <summary>
    /// Записывает-Сохраняет все параментры Settings в отдельный экземпляр
    /// </summary>
    SettingsData WritedSettingsInstance => new()
    {
        _MAX_EGGPANT_CELLS_POOl_SIZE = Settings.MAX_EGGPANT_CELLS_POOl_SIZE,
        _Language = Settings.Language,
        _EnabledSounds = Settings.EnabledSounds,
        _EnableNum = Settings.EnableNum,
        _EnableTapWave = Settings.EnableTapWave
    };

    

}

class SettingsData
{
    public Settings.Languages _Language;

    public int _MAX_EGGPANT_CELLS_POOl_SIZE;

    public bool _EnabledSounds;
    public bool _EnableNum;
    public bool _EnableTapWave;
}

[System.Serializable]
public class SlotData
{

    //Inventory Data

    public List<ItemData> InventoryData = new(); // Storage
    public int MoneyCount = 200, MoleculeCount, CellsCount = 6; //стартовые значения расходников

    //Laboratory Data
    
    public int CellLimitCount = 100, EP_CountAddOnce = 1;
    public float EP_respawnCooldown = 2.5f;

    public int CellLimitLevel = 1, CellLimitPrice = 50;
    public int SpeedDivisionLevel = 1, SpeedDivisionPrice = 20;
    public int BuddingLevel = 1, BuddingPrice = 30;
    public int TapsLimit = 10, TapsPrice = 15;


    //Simulation Data

    public List<CountryInfection> InfectionList = new(KnownInfections.Infections);

    public int Ticks = 1;
    
    public List<Country> Countries = Settings.Language switch{
        Settings.Languages.Russian => new()
        {
            new Country("Страна 1"),
            new Country("Страна 2"),
            new Country("Страна 3"),
        },
        Settings.Languages.English => new()
        {
            new Country("Country 1"),
            new Country("Country 2"),
            new Country("Country 3"),
        },
        _ => new()
        {
            new Country("c1"),
            new Country("c2"),
            new Country("c3"),
        }
    };

    

    // News Data

    public List<string> NewsData = new(); // каждый елемент = 1 обьект Text


    
   


    /// <summary>
    /// Конвертирует InventoryData в нормальный инвентарь в игре (Scriptable Object "ItemStorage")
    /// </summary>
    /// <param name="storage"></param>
    public List<Item> ConvertInventory(List<Item> storage)
    {
        for (int i = 0; i < storage.Count; i++)
            storage[i] = InventoryData[i].ConvertToItem();

        return storage;
    }
}


[System.Serializable]
public class ItemData
{
    public Item SavedItem;
    public int TotalCount;


    public ItemData(Item item)
    {
        SavedItem = item;
        TotalCount = SavedItem.totalCount;
    }

    public ItemData(Item item, int count)
    {
        SavedItem = item;
        TotalCount = count;
    }

    public Item ConvertToItem()
    {
        Item i = SavedItem;
        i.totalCount = TotalCount;
        return i;
    }

}