using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class SkunkScript : MonoBehaviour
{
    public int lvl;
    public GameObject safeArea;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

   public void killed(Tilemap tilemap)
    {
        tilemap.CompressBounds();
        BoundsInt sinirlar = tilemap.cellBounds;

        foreach (Vector3Int pos in sinirlar.allPositionsWithin)
        {
            TileBase tile = tilemap.GetTile(pos);

            if (tile != null)
            {
                if (tile.name == lvl.ToString())
                {
                    tilemap.SetTile(pos, null);
                }
                /*
                 * belirli bir seviyeden öncesini kapatmak için
                float.TryParse(tile.name, out num);
                if (lvl < sprayPower)
                {
                 tilemap.SetTile(pos, null);
                }
                */

            }
        }
        GameObject a= Instantiate(safeArea,transform.position,Quaternion.identity);
        a.GetComponent<SpreyScripts>().lvl = lvl;
        StartCoroutine(a.GetComponent<SpreyScripts>().waitAndAgin(tilemap));
        Destroy(gameObject);
    }

  
}
