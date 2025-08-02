using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine;
using System.IO;

public class GameSlot : MonoBehaviour
{
    [SerializeField] private Text slotText;
    [SerializeField] private Button playBtn;

    public int slotID;
    public SlotData Data;

    public bool isEmptySlot { get; private set; } = false;

    private void Awake()
    {
        string fileName = slotID.ToString();

        LoadSlotData();
        UpdateSlot();
    }

    public void RunSlot()
    {
        GameDataManager.CurrentSlotID = slotID;
        LoadSlotData();

        if (isEmptySlot)
            Debug.Log("ЧЕРЕП !!! открываеться меню настроки новой игры");
           

        GameDataManager.CURRENT_SLOT = Data;

        playBtn.gameObject.SetActive(false);
        ZoomSlot();
        StartCoroutine(WaitToChangeScene());

        
    }

    private void ZoomSlot() => LeanTween.scale(gameObject, new Vector3(6, 6, 6), 0.7f).setEase(LeanTweenType.easeInBack);

    public void UpdateSlot()
    {
        string fileName = slotID.ToString();

        if (!File.Exists(Application.persistentDataPath + "/" + fileName + ".json"))
            isEmptySlot = true;


        if (isEmptySlot)
        {
            slotText.text = Settings.Language switch
            {
                Settings.Languages.Russian => "Новая Игра",
                Settings.Languages.English => "New Game",
                _ => "+"
            };
        }
        else
        {
            slotText.text = Settings.Language switch
            {
                Settings.Languages.Russian => "Слот" + slotID,
                Settings.Languages.English => "Slot" + slotID,
                _ => slotID.ToString()
            };
        }
    }

    private void LoadSlotData()
    {
        string fileName = slotID.ToString();

        if (!File.Exists(Application.persistentDataPath + "/" + fileName + ".json"))
        {
            isEmptySlot = true;
            Data = new();
            Debug.Log("Новая игра");
            return;
            
        }

        string loadedJson = File.ReadAllText(Application.persistentDataPath + "/" + fileName + ".json");
        Data = JsonUtility.FromJson<SlotData>(loadedJson);
    }

    IEnumerator WaitToChangeScene()
    {
        yield return new WaitForSeconds(1);
        SceneManager.LoadScene(1); // загружает игру
    }
}
