using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Tilemaps;

public class SpreyScripts : MonoBehaviour
{
    public int taramaMenzili,lvl;
    public LayerMask hitLayers;
    public Tilemap tilemap;
    public float spreyAmounts;
    public bool isInfinate;
    List<TileBase> ClearedTile;
    public List<Vector3Int> vec3;
    void Start()
    {
        
    }
 
    private void OnEnable()
    {
       
        tilemap = GameObject.Find("Tilemap").GetComponent<Tilemap>();
        ClearedTile = new List<TileBase>();
        Vector3Int merkezKoordinat = tilemap.WorldToCell(transform.position);

        int boyut = (taramaMenzili * 2) + 1;

        BoundsInt alan = new BoundsInt(
            merkezKoordinat.x - taramaMenzili,
            merkezKoordinat.y - taramaMenzili,
            merkezKoordinat.z,
            boyut, boyut, 1
        );

        // 3. Bu alan içindeki tüm kareleri tek tek gez (X ve Y döngüsü)
        foreach (var pozisyon in alan.allPositionsWithin)
        {
            TileBase tile = tilemap.GetTile(pozisyon);

            if (tile != null)
            {
                if (!isInfinate)
                {
                    ClearedTile.Add(tilemap.GetTile(pozisyon));
                    vec3.Add(pozisyon);
                }
                tilemap.SetTile(pozisyon, null);                                             
            }
        }

    }
    public IEnumerator waitAndAgin(Tilemap tm)
    {
        yield return new WaitForSeconds(5);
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
    }

    private void OnDisable()
    {
        if (!isInfinate)
        {
            for (int i = 0; i < ClearedTile.Count; i++)
            {
                tilemap.SetTile(vec3[i], ClearedTile[i]);
            }
        }
        ClearedTile.Clear();
        vec3.Clear();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Smell"))
        {
            tilemap = GameObject.Find("Tilemap").GetComponent<Tilemap>();
            ClearedTile = new List<TileBase>();
            Vector3Int merkezKoordinat = tilemap.WorldToCell(transform.position);

            int boyut = (taramaMenzili * 2) + 1;

            BoundsInt alan = new BoundsInt(
                merkezKoordinat.x - taramaMenzili,
                merkezKoordinat.y - taramaMenzili,
                merkezKoordinat.z,
                boyut, boyut, 1
            );

            // 3. Bu alan içindeki tüm kareleri tek tek gez (X ve Y döngüsü)
            foreach (var pozisyon in alan.allPositionsWithin)
            {
                TileBase tile = tilemap.GetTile(pozisyon);

                if (tile != null)
                {
                    if (!isInfinate)
                    {
                        ClearedTile.Add(tilemap.GetTile(pozisyon));
                        vec3.Add(pozisyon);
                    }
                    tilemap.SetTile(pozisyon, null);
                }
            }
        }
    }


}
