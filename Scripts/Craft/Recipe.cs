using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;
using System.Threading.Tasks;

public class Recipe : MonoBehaviour
{

    public Item craftItem;
    [SerializeField] private Image _iImage;
    [SerializeField] private Text _iName,_amountMayCraft, _craftAmount;

    [SerializeField] private SimpleIngradientItem ingradientPref;
    [SerializeField] private List<SimpleIngradientItem> ingradientItems;
    [SerializeField] private GameObject ingradientGrid;

    [Header("анимация появления")]
    [SerializeField] private LeanTweenType animationType;
    [Range(.1f, .5f)]
    [SerializeField] private float animationSpeed;

    private void Start()
    {

        _iImage.sprite = craftItem.Image;
        _iName.text = craftItem.Name;
        
        if(craftItem.craftEmount > 1)
            _craftAmount.text = "+" + craftItem.craftEmount;

        DrawIngredients();

        CraftMenu.UpdateAllRecipes += UpdateIngredients;
    }

    private void OnEnable() => AppearanceAnimation();
    private void AppearanceAnimation()
    {
        Vector3 targetScale = gameObject.transform.localScale;
        gameObject.transform.localScale = Vector3.zero;
        LeanTween.scale(gameObject, targetScale, animationSpeed).setEase(animationType);
    }

    private void DrawIngredients()
    {
        SimpleIngradientItem spawnItem;
        foreach (Ingradient ingradient in craftItem.Ingradients)
        {
            spawnItem = Instantiate(ingradientPref, transform.position, Quaternion.identity, ingradientGrid.transform);
            spawnItem.item = ingradient.ingradient;
            spawnItem.needAmount = ingradient.count;
            ingradientItems.Add(spawnItem);

        }
    }


    
    

    public void UpdateIngredients()
    {
        for (int i = 0; i < ingradientItems.Count; i++)
        {
            ingradientItems[i].UpdateElement();
        }
    }


    public void CraftItem()
    {

        for (int i = 0; i < ingradientItems.Count; i++)
        {
            if (ingradientItems[i].item.totalCount < ingradientItems[i].needAmount)
                return; // не хватает ингредиентов
        }

        //Особый способ крафта через отдельные меню
        if(craftItem.NameENG == "Virus")
        {
            CraftMenu.OpenVirusMenu.Invoke();
            return;
        }
        if(craftItem.NameENG == "Vaccine")
        {
            CraftMenu.OpenVaccineMenu.Invoke();
            return;
        }

        //когда хватает - отнять ингредиенты, добавить предмет в инвентарь
        for (int i = 0; i < ingradientItems.Count; i++)
        {
            ingradientItems[i].item.totalCount -= ingradientItems[i].needAmount;
        }




        craftItem.totalCount += craftItem.craftEmount;
        GameBootstrap.SpawnNum(craftItem.craftEmount, Color.white);



        CraftMenu.UpdateTabCrafts.Invoke();
        UpdateIngredients();
    }


    

    

}
