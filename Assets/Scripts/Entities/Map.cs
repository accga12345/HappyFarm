using UnityEngine;
using UnityEngine.Tilemaps;          
using System.Collections.Generic;  
using Newtonsoft.Json;

public class Map
{
    public List<TileMap> ListTileMapDetail{ get; set; }

    public Map()
    {
    }
    public Map(List<TileMap> ListTileMapDetail)
    {
        this.ListTileMapDetail = ListTileMapDetail;
    }
    public override string ToString()
    {
        return JsonConvert.SerializeObject(this);
    }
    public int GetMapSize()
    {
        return ListTileMapDetail.Count;
    }
}
