using System.Collections;
using System.Collections.Generic;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine;


public class Division : MonoBehaviour
{

    public int CURRENT_POOL_SIZE;

    [SerializeField] private GameObject eggplantCellPref, cellsParent;
    [SerializeField] private Item eggplantCellItem;
    // Pool
    private Queue<GameObject> unusedCellPool = new Queue<GameObject>();
    private Queue<GameObject> usedCellPool = new Queue<GameObject>();
    
   

    [SerializeField] private Text counter;

    //понадобится потом [SerializeField]private GameObject _eggplant;

    public delegate void DivisionDelegate();
    public static DivisionDelegate OnDivision;
   
    // Clicker
    private int taps;
    [SerializeField] private ParticleSystem tapEffect;
    [SerializeField] private ShockWave distortionWave;

    public int Count {
        get{   return eggpt_item.totalCount;    }   

        set
        {
            if (value <= 0)
                eggpt_item.totalCount = Laboratory.EP_MinCount;

            if (value > 0 && value <= Laboratory.CellLimitCount)
                eggpt_item.totalCount = value;

            if (value > Laboratory.CellLimitCount)
                value = Laboratory.CellLimitCount;
                //eggpt_item.totalCount = Laboratory.EP_MaxCount;

            counter.text = Count.ToString();
        }
    }

    [SerializeField] Item eggpt_item;

    [Header("Цвет вспылвающих цифр при делении")]
    [SerializeField] private Color numColor;


    private void Awake()
    {
        OnDivision = null;
    }

    public void Launch()
    {

        //if (GameDataManager.CURRENT_SLOT == null)
        //Count = Laboratory.EP_MinCount;
        //else
        Count = GameDataManager.CURRENT_SLOT.CellsCount;


        StartCoroutine(AddEggplant());
        StartCoroutine(UpdateCells());
        //CURRENT_POOL_SIZE = MAX_POOL_SIZE;
        GameBootstrap.OnUpdate += GetTap;
    }


    private void GetTap()
    {
        if (Count >= Laboratory.CellLimitCount)
            return;

        if (Input.GetMouseButtonDown(0) && !IsPointerOverUIObject())
        {
            taps++;
            tapEffect.Play();
            
            if(Settings.EnableTapWave)
                distortionWave.InstantiateShockwave();

            Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            mousePos.z = 0;
            tapEffect.transform.position = mousePos;
        }
        if(taps >= Laboratory.TapsLimit)
        {
            taps = 0;
            Count++;
            GameBootstrap.SpawnNum(1, numColor);
        }
    }

    private bool IsPointerOverUIObject()
    {
        return EventSystem.current.IsPointerOverGameObject();
    }

    public void CountCondition(string operation)
    {
        if(operation == "+")
            Count += Laboratory.EP_CountAddOnce;
        if (operation == "-")
            Count--;
    }

    IEnumerator AddEggplant()
    {
        while (true)
        {
            yield return new WaitForSeconds(Laboratory.EP_respawnCooldown);
            Count += Laboratory.EP_CountAddOnce;

            

            OnDivision.Invoke();
        }
       
    }



    private IEnumerator UpdateCells()
    {
        while (true)
        {
            yield return new WaitForSeconds(0.3f);

            int targetActive = eggplantCellItem.totalCount;

            // Activate or spawn as needed
            while (usedCellPool.Count < targetActive)
            {
                if (unusedCellPool.Count > 0)
                {
                    ActivateFromPool();
                }
                else if (CURRENT_POOL_SIZE < Settings.MAX_EGGPANT_CELLS_POOl_SIZE)
                {
                    SpawnNewCell();
                }
                else
                {
                    // Can't activate more due to capacity limit
                    break;
                }
            }

            // Deactivate extra if too many are active
            while (usedCellPool.Count > targetActive)
            {
                DeactivateToPool();
            }
        }
    }

    private void SpawnNewCell()
    {
        GameObject newObj = Instantiate(eggplantCellPref, cellsParent.transform);
        newObj.SetActive(true);
        usedCellPool.Enqueue(newObj);
        CURRENT_POOL_SIZE++;
    }

    private void ActivateFromPool()
    {
        GameObject obj = unusedCellPool.Dequeue();
        obj.SetActive(true);
        usedCellPool.Enqueue(obj);
    }

    private void DeactivateToPool()
    {
        GameObject obj = usedCellPool.Dequeue();
        obj.SetActive(false);
        unusedCellPool.Enqueue(obj);
    }
}

