using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SimpleExportItem : SimpleIngradientItem
{

    public RequestRenderer RequestObject;
    public ExportMenu Menu;

    [SerializeField] private GameObject exportButton;

    public void ExportItem()
    {
        RequestObject.ExportItem(base.item);
        ExportMenu.CloseMenu();
    }


    public new void UpdateElement()
    {
        base.UpdateElement();

        if (base.item.totalCount > 0)
            exportButton.SetActive(true);
        else
            exportButton.SetActive(false);
    }


    private void OnDisable() => Menu.ReturnObject(this);


}
