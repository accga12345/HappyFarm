using UnityEngine;
using UnityEngine.Tilemaps;

public class PlayerFramController : MonoBehaviour
{
    [SerializeField] Tilemap tm_ground;
    [SerializeField] Tilemap tm_grass;
    [SerializeField] Tilemap tm_forest;

    [SerializeField] TileBase tb_grass;
    [SerializeField] TileBase tb_forest;
    [SerializeField] TileBase tb_ground;
    private RecyclableInventoryManager recyclaleInventoryManager;
    [SerializeField] TileMapManager tileMapManager;

    void Start()
    {
        recyclaleInventoryManager = FindAnyObjectByType<RecyclableInventoryManager>(); 
    }

    // Update is called once per frame
    void Update()
    {
        HandleFrameAction();
    }

    public void HandleFrameAction()
    {
        if (Input.GetKeyDown(KeyCode.Z))
        {
            Vector3Int playerCell = tm_ground.WorldToCell(transform.position);
            TileBase currentTile = tm_grass.GetTile(playerCell);

            if (currentTile == tb_grass)
            {
                tm_grass.SetTile(playerCell, null);
                tileMapManager.SetSateForTileMapDetail(playerCell.x, playerCell.y, TileMapState.Ground);
            }
        }

        if (Input.GetKeyDown(KeyCode.X))
        {
            Vector3Int playerCell = tm_ground.WorldToCell(transform.position);
            TileBase currentTile = tm_grass.GetTile(playerCell);

            if (currentTile == null)
            {
                tm_forest.SetTile(playerCell, tb_forest);
                tileMapManager.SetSateForTileMapDetail(playerCell.x, playerCell.y, TileMapState.Forest);
            }
        }

        if (Input.GetKeyDown(KeyCode.E))
        {
            Vector3Int playerCell = tm_ground.WorldToCell(transform.position);
            TileBase currentTile = tm_forest.GetTile(playerCell);

            if (currentTile != null)
            {
                // Xoá hoa, tr?ng l?i c?
                tm_grass.SetTile(playerCell, tb_grass);
                tm_forest.SetTile(playerCell, null);

                // T?o v?t ph?m thu ???c
                InventoryItems inventoryItem = new InventoryItems();
                inventoryItem.name = "Hoa h?ng tím";
                inventoryItem.description = "Dùng Cho Trang Trí";

                Debug.Log("Thu ho?ch: " + inventoryItem.name);
                recyclaleInventoryManager.AddInventoryItem(inventoryItem);

                // C?p nh?t l?i tr?ng thái map trong d? li?u 
                tileMapManager.SetSateForTileMapDetail(playerCell.x, playerCell.y, TileMapState.Grass);
            }
        }

    }


}
