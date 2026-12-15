using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class TileControl : MonoBehaviour
{
    Tilemap tilemap;
    Bounds bounds;
    public Transform Char;
    public bool isSpraying;
    private HashSet<Vector3Int> hasarliKareler = new HashSet<Vector3Int>();
    void Start()
    {
      tilemap = GetComponent<Tilemap>();
        HaritayiTara();
    }

    // Update is called once per frame
    void Update()
    {
        // Listeyi tersten dönüyoruz ki iþlem biteni listeden silebilelim
        // HashSet'i listeye çevirip dönmek daha güvenlidir
        List<Vector3Int> islenecekler = new List<Vector3Int>(hasarliKareler);

        foreach (var pos in islenecekler)
        {
            // 1. Karakterin ve Karenin Dünya Pozisyonunu Bul
            // (Tile'ýn merkezi için +0.5 ekliyoruz, yoksa sol alt köþeyi baz alýr)
            Vector3 tileDunyaKonumu = tilemap.CellToWorld(pos) + new Vector3(0.5f, 0.5f, 0);

            // 2. Mesafeyi Ölç
            float mesafe = Vector3.Distance(Char.position, tileDunyaKonumu);

            // 3. Karakter yeterince uzaksa iþlem yap
            if (mesafe > 3 || !isSpraying )
            {
                IyilesmeIslemi(pos);
            }
        }
    }

    void IyilesmeIslemi(Vector3Int pos)
    {
        Color renk = tilemap.GetColor(pos);

        // Alpha'yý artýr
        renk.a += 1 * Time.deltaTime;

        // Alpha 1'i geçerse veya 1 olursa
        if (renk.a >= 1f)
        {
            renk.a = 1f;
            tilemap.SetColor(pos, renk);

            // Tamamen iyileþti, artýk takip etmeyi býrak
            hasarliKareler.Remove(pos);
        }
        else
        {
            // Hala iyileþiyor, rengi güncelle
            tilemap.SetColor(pos, renk);
        }
    }
    public void HasarliKareEkle(Vector3Int pos)
    {
        if (!hasarliKareler.Contains(pos))
        {
            hasarliKareler.Add(pos);
        }
    }

    // Oyun baþýnda veya gerekirse manuel çaðrýlacak tam tarama
    public void HaritayiTara()
    {
        foreach (var pos in tilemap.cellBounds.allPositionsWithin)
        {
            if (tilemap.HasTile(pos))
            {
                // Kilidi açmayý garantiye alalým
                tilemap.SetTileFlags(pos, TileFlags.None);

                Color renk = tilemap.GetColor(pos);
                if (renk.a < 1f) // Alphasý 1 olmayanlarý bul
                {
                    if (!hasarliKareler.Contains(pos))
                    {
                        hasarliKareler.Add(pos);
                    }
                }
            }
        }
    }
}
