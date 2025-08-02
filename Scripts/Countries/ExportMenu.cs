using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExportMenu : MonoBehaviour
{
    [SerializeField]private SimpleExportItem exportItemPref;
    [SerializeField] private GameObject itemContent;

    private Queue<SimpleExportItem> exportPool = new Queue<SimpleExportItem>();

    public delegate void CloseExportMenuDelegate();
    public static CloseExportMenuDelegate CloseMenu;
    public delegate void OpenExportMenuDelegate(RequestRenderer requestRender);
    public static OpenExportMenuDelegate OpenMenu;



    [SerializeField] private GameObject MenuObject;




    private void Start()
    {
        CloseMenu = () => MenuObject.SetActive(false);
        OpenMenu = OpenExportMenu;
    }


    public void OpenExportMenu(RequestRenderer requestObj)
    {
        MenuObject.SetActive(true);

        for (int i = 0; i < requestObj.Request.RequestedItems.Count; i++)
        {
            SimpleExportItem exportItem = GetObject();
            exportItem.item = requestObj.Request.RequestedItems[i];
            exportItem.RequestObject = requestObj;
            exportItem.UpdateElement();
        }
    }

    public SimpleExportItem GetObject()
    {
        if (exportPool.Count > 0)
        {
            SimpleExportItem exportItem = exportPool.Dequeue();
            exportItem.gameObject.SetActive(true);
            return exportItem;
        }

        SimpleExportItem newExportItem = Instantiate(exportItemPref, itemContent.transform);
        newExportItem.Menu = this;
        return newExportItem;
    }

    public void ReturnObject(SimpleExportItem exportItem)
    {
        exportItem.gameObject.SetActive(false);
        exportPool.Enqueue(exportItem);
    }

}
