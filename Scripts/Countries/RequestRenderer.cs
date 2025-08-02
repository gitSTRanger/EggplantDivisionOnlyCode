using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;

public class RequestRenderer : MonoBehaviour
{
    public Country CountryLink;
    public CountryRequest Request;

    [Header("визуальное отображение")]
    [SerializeField] private Image image;
    [SerializeField] private Sprite defaultSprite, greenSprite;
    [Space(30)]

    [SerializeField]private ItemStorage inventory;
    [SerializeField] private Item money;

    [SerializeField] private Text nameText, rewardText, descriptionText;
    [SerializeField] private Image buttonImage, requestedItemImage;
    [SerializeField] private Sprite downArrowSprite;

    [SerializeField] private Color _buttonCompleteColor;

    [HideInInspector]public CountriesMenu Pool;

    private Coroutine StartAnimation, CompleteAnimation;


    [Header("Все предметы на Экспорт")]

    [SerializeField] private Item I_Medicine;
    [SerializeField] private Item I_Food, I_Fast, I_Junk, I_SuperEggplant, I_GodEggplant;
    [SerializeField] private Item I_EcoPlastic, I_Paper, I_Furniture, I_Wood;
    [SerializeField] private Item I_HomeAppliances, I_PC;
    [SerializeField] private Item I_Car, I_ElectroCar, I_AtomicFuel, I_FuelDrum;
    [SerializeField] private Item I_EggplantPeople, I_EggplantSeeds;



    private void Start()
    {
        UpdateRequest();
    }


    private void OnDisable() => Pool.ReturnObject(this);


    private void OnEnable()
    {
        if (CompleteAnimation != null)
            StopCoroutine(CompleteAnimation);

        if (StartAnimation != null)
            StopCoroutine(StartAnimation);

        StartAnimation = StartCoroutine(PlayAppearanceAnimation());

    }

    

    public IEnumerator PlayAppearanceAnimation()
    {
        transform.localScale = Vector3.zero;
        while (transform.localScale.x < 1)
        {
            yield return new WaitForSeconds(.01f);
            transform.localScale = Vector3.Lerp(transform.localScale, Vector3.one, 15 * Time.deltaTime);
        }
        StartAnimation = null;
    }

    public IEnumerator PlayCompleteAnimation()
    {
        CountryLink.FetchRequests.Remove(Request);

        if (StartAnimation != null)
            StopCoroutine(StartAnimation);

        buttonImage.color = _buttonCompleteColor;

        yield return new WaitForSeconds(.2f);

        while (transform.localScale.x > .1f)
        {
            yield return new WaitForSeconds(.01f);
            transform.localScale = Vector3.Lerp(transform.localScale, Vector3.zero, 15 * Time.deltaTime);
        }
        Pool.ReturnObject(this);

        CompleteAnimation = null;
    }




    public void CompleteRequest()
    {

        if (Request.RequestedItems.Count != 1)
            ExportMenu.OpenMenu.Invoke(this);
        else
            ExportItem(inventory.FindItem(Request.RequestedItems[0]));



    }

    public void ExportItem(Item item)
    {
        if (item.totalCount <= 0)
            return;

        item.totalCount--;
        money.totalCount += Request.rewardCount;
        CountriesMenu.UpdateAllRequests();
        CountriesSimulation.StartSumulationOnce.Invoke(); // срабатывает единажды
        CompleteAnimation = StartCoroutine(PlayCompleteAnimation());

        Country country = CountryLink;

        if (item == I_Food)
        {
            country.regularFood+= country.FoodRequired * 3;
            return;
        }
        if (item == I_Fast)
        {
            country.fastFood += country.FoodRequired * 3;
            return;
        }
        if (item == I_Junk)
        {
            country.junkFood += country.FoodRequired * 3;
            return;
        }
        if (item == I_SuperEggplant)
        {
            country.regularFood += country.FoodRequired * 2;
            country.supermanPopulation += Random.Range(1, 3);
            return;
        }
        if (item == I_GodEggplant)
        {
            country.regularFood+= 99_999;
            // TODO
            // дает бессконечную еду
            return;
        }
        if (item == I_Medicine)
        {
            country.medicineSupplies += (country.MedicineRequired * 2) + 1;
            return;
        }
        if (item == I_Paper)
        {
            country.workSupplies+= 3;
            return;
        }
        if (item == I_Furniture || item == I_EcoPlastic || item == I_Wood)
        {
            //country.buildSupplies++;
            country.buildSupplies+= 3; //сразу на 3 города (пока ради теста)
            return;
        }
        if (item == I_EggplantPeople)
        {
            country.eggplantPopulation+= country.ratio;
            return;
        }


    }


    public void SetRequest(Country country, CountryRequest request)
    {
        CountryLink = country;
        Request = request;

        UpdateRequest();
    }

    public void UpdateRequest()
    {
        nameText.text = Request.Name;
        rewardText.text = Request.rewardCount.ToString();
        descriptionText.text = Request.Description;

        buttonImage.color = Color.white;
        

        if (Request.RequestedItems.Count == 1)
            requestedItemImage.sprite = Request.RequestedItems[0].Image;
        else
            requestedItemImage.sprite = downArrowSprite;

        // Визуальное отображение какие запросы уже можно выполнить

        foreach (var item in Request.RequestedItems)
        {
            if(item.totalCount > 0)
            {
                image.sprite = greenSprite;
                return;
            }
        }

        image.sprite = defaultSprite;
       

    }




}
