using UnityEngine;
using PolyAndCode.UI;
using System.Collections.Generic;

public class RecyclableInventoryManager : MonoBehaviour, IRecyclableScrollRectDataSource
{
    [SerializeField] private RecyclableScrollRect _recyclableScrollRect;
    [SerializeField] private int _dataLength;
    [SerializeField] private GameObject inventoryGameObject; 

    private bool isBagEnabled = true;
    private Vector3 originalBagPosition;

    private List<InventoryItems> _inventoryItems = new List<InventoryItems>();

    private void Awake()
    {
        _recyclableScrollRect.DataSource = this;
    }

    public int GetItemCount()
    {
        return _inventoryItems.Count;
    }

    public void SetCell(ICell cell, int index)
    {
        var item = cell as CellItemData;
        if (item != null)
        {
            item.ConfigureCell(_inventoryItems[index], index);
        }
    }

    private void Start()
    {
        originalBagPosition = inventoryGameObject.transform.position;

    }

    private void Update()
    {

        if (Input.GetKeyDown(KeyCode.B))
        {
            var tr = inventoryGameObject.transform;
            if (isBagEnabled)
            {
                tr.position = originalBagPosition + new Vector3(0, -2000f, 0f);
                isBagEnabled = false;
            }
            else
            {
                tr.position = originalBagPosition;
                isBagEnabled = true;
            }
        }
    }

    public void AddInventoryItem(InventoryItems inventoryItem)
    {
        _inventoryItems.Add(inventoryItem);
        _recyclableScrollRect.ReloadData();
    }
}
