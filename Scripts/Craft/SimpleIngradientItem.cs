using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SimpleIngradientItem : MonoBehaviour
{

    private enum _Type
    {
        showCount,
        ShowRecipe
    }
    [SerializeField] private _Type _type;

    public int needAmount;
    public Item item;
    [SerializeField] private Text count_text, name_text;


    private void Start()
    {
        UpdateElement();
    }
    

    public void ShowIngredientName() => CraftMenu.ShowIngedientName.Invoke(this);


    public void UpdateElement()
    {
        GetComponent<Image>().sprite = item.Image;
        if(name_text != null)
            name_text.text = item.Name;

        if(_type == _Type.showCount)
        {
            count_text.text = item.totalCount.ToString();
            return;
        }

        if (item.totalCount >= needAmount)
            count_text.color = Color.green;
        else
            count_text.color = Color.white;
        count_text.text = item.totalCount.ToString() + "/" + needAmount;


    }
}
