using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class Inventory : MonoBehaviour
{

    [SerializeField] GameObject inventoryUI, itemPrefab, content;


    public ItemStorage inventory;


    [SerializeField]private List<GameObject> inventoryElements = new();


    private void Start()
    {
        HideItems();
    }

    public void ShowItems() => StartCoroutine(UpdateInventoryCells());

    public IEnumerator UpdateInventoryCells()
    {
        inventoryUI.SetActive(true);

        if (inventoryElements.Count == 0)
        {
            for (int i = 0; i < inventory.Storage.Count; i++)
            {
                yield return null;
                itemPrefab.GetComponent<SimpleIngradientItem>().item = (Item)inventory.Storage[i];
                inventoryElements.Add(Instantiate(itemPrefab, content.transform.position, Quaternion.identity, content.transform));
                inventoryElements[i].SetActive(false);
            }
            
        }

        for (int i = 0; i < inventoryElements.Count; i++)
        {
            SimpleIngradientItem elem = inventoryElements[i].GetComponent<SimpleIngradientItem>();
            yield return null;
            if (elem.item.totalCount == 0)
                inventoryElements[i].SetActive(false);
            else
                inventoryElements[i].SetActive(true);

            elem.UpdateElement();
        }
    }

    public void HideItems()
    {
        inventoryUI.SetActive(false);
    }
   

}
  