using UnityEngine;
using PolyAndCode.UI;
using UnityEngine.UI;

public class CellItemData : MonoBehaviour, ICell
{
    //UI
    public Text nameLabel;
    public Text descriptionLabel;

    //Model 
    private InventoryItems _contactInfo;
    private int _cellIndex;

    public void ConfigureCell(InventoryItems iventoryItems, int cellIndex)
    {
        _contactInfo = iventoryItems;
        _cellIndex = cellIndex;

        nameLabel.text = iventoryItems.name;
        descriptionLabel.text = iventoryItems.description;
       
    }    
}