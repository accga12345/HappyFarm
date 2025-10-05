using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;
using Firebase.Auth;
using Firebase.Database;
using Newtonsoft.Json;
using Firebase.Extensions;

public class TileMapManager : MonoBehaviour
{
    [SerializeField] private Tilemap tm_ground;
    [SerializeField] private Tilemap tm_grass;
    [SerializeField] private Tilemap tm_forest;
    [SerializeField] private TileBase tb_forest;
    private Map map;
    private FireBaseDatabaseManager firebaseDatabaseManager;
    private FirebaseUser user;
    private DatabaseReference reference;
    void Start()
    {
        map = new Map();
        firebaseDatabaseManager = FindAnyObjectByType<FireBaseDatabaseManager>();
        user = FirebaseAuth.DefaultInstance.CurrentUser;
        //WriteAllTileMapToFirebase();
        reference = FirebaseDatabase.DefaultInstance.RootReference;
        LoadMapForUser();

    }

    public void WriteAllTileMapToFirebase()
    {
        List<TileMap> tileMaps = new List<TileMap>();
        for (int x = tm_ground.cellBounds.xMin; x < tm_ground.cellBounds.xMax; x++)
        {
            for (int y = tm_ground.cellBounds.yMin; y < tm_ground.cellBounds.yMax; y++)
            {
                TileMap tileMap = new TileMap(x, y, TileMapState.Grass);
                tileMaps.Add(tileMap);
               
            }
        }
        map = new Map(tileMaps);
        Debug.Log(map.ToString());
        firebaseDatabaseManager.WriteDatabase(user.UserId + "/map", map.ToString());
    }
    public void LoadMapForUser()
    {
        reference.Child("Users").Child(user.UserId).Child("map").GetValueAsync().ContinueWithOnMainThread(task =>
        {
            if (task.IsCompleted)
            {
                DataSnapshot snapshot = task.Result;
                Debug.Log("Read Success: " + snapshot.Value.ToString());
                map = JsonConvert.DeserializeObject<Map>(snapshot.Value.ToString());
                Debug.Log("Map Size: " + map.GetMapSize());
                MapToUI(map);
            }
            else
            {
                Debug.Log("Failed " + task.Exception);
            }
        });

    }
    public void TileMapToTiseBase(TileMap tileMap)
    {
        Vector3Int pos = new Vector3Int(tileMap.x, tileMap.y, 0);
        if(tileMap.tileMapState == TileMapState.Ground)
        {
            tm_grass.SetTile(pos, null);
            tm_forest.SetTile(pos, null);
        }else if(tileMap.tileMapState == TileMapState.Grass)
        {
            tm_forest.SetTile(pos, null);
        }else if(tileMap.tileMapState == TileMapState.Forest)
        {
            tm_grass.SetTile(pos, null);
            tm_forest.SetTile(pos, tb_forest);

        }
    }

    public void MapToUI(Map map)
    {
        for(int i = 0; i < map.GetMapSize(); i++)
        {
            TileMapToTiseBase(map.ListTileMapDetail[i]);
        }
    }

    public void SetSateForTileMapDetail(int x, int y, TileMapState tileMapState)
    {
        for(int i = 0; i < map.GetMapSize(); i++)
        {
            if(map.ListTileMapDetail[i].x == x && map.ListTileMapDetail[i].y == y)
            {
                map.ListTileMapDetail[i].tileMapState = tileMapState;
                firebaseDatabaseManager.WriteDatabase(user.UserId + "/map", map.ToString());
                Debug.Log("Save Map to Firebase Success");
            }
        }
    }
}
