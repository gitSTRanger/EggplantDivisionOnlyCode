using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;

public class GameBootstrap : MonoBehaviour
{

    public delegate void UpdateDelegate();
    public static UpdateDelegate OnUpdate;


    [SerializeField] private Text moneyCounter, moleculeCounter, eggplentUnicellularCounter;
    [SerializeField] private Item money, molecule, eggplantUnicellular;

    //Num Pool
    [SerializeField] private GameObject NumContainer;
    [Header("Всплывающие цифры")]
    [SerializeField] private FlashingNumber flashingNumPref;
    private static Queue<FlashingNumber> numPool = new Queue<FlashingNumber>();

    public delegate void SpawnNumDelelgate(int num, Color color);
    public static SpawnNumDelelgate SpawnNum;
    public delegate void SpawnLabelDelegate(string text, Color color);
    public static SpawnLabelDelegate SpawnLabel;

    private void Awake()
    {
        OnUpdate = UpdateCounters;
        SpawnNum = GetNumObject;
        SpawnLabel = GetLabelObject;
    }


    void Start()
    {
        Application.targetFrameRate = 90;
    }


    void Update() => OnUpdate.Invoke();
    

    private void UpdateCounters()
    {
        moneyCounter.text = money.totalCount.ToString();
        moleculeCounter.text = molecule.totalCount.ToString();
        eggplentUnicellularCounter.text = eggplantUnicellular.totalCount.ToString();
    }


    // NUM POOL

   

    public void GetNumObject(int num, Color color)
    {
        if (!Settings.EnableNum)
            return;


        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        if (numPool.Count > 0)
        {
            FlashingNumber numObj = numPool.Dequeue();
            numObj.numText.text = "+" + num;
            numObj.numText.color = color;
            numObj.transform.position = mousePos;
            numObj.gameObject.SetActive(true);
            return;
        }
        
        FlashingNumber newNumObj = Instantiate(flashingNumPref, mousePos, Quaternion.identity, NumContainer.transform);
        newNumObj.numText.text = "+" + num;
        newNumObj.numText.color = color;

        return;
    }

    public void GetLabelObject(string text, Color color)
    {
        //if (!Settings.EnableNum)
            //return;


        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        if (numPool.Count > 0)
        {
            FlashingNumber numObj = numPool.Dequeue();
            numObj.numText.text = text;
            numObj.numText.color = color;
            numObj.transform.position = mousePos;
            numObj.gameObject.SetActive(true);
            return;
        }

        FlashingNumber newNumObj = Instantiate(flashingNumPref, mousePos, Quaternion.identity, NumContainer.transform);
        newNumObj.numText.text = text;
        newNumObj.numText.color = color;

        return;
    }

    public static void ReturnNumObject(FlashingNumber numObj)
    {
        numObj.gameObject.SetActive(false);
        numPool.Enqueue(numObj);
    }
}
