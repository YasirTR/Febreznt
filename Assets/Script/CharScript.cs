using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Tilemaps;
using TMPro;
using UnityEngine.SceneManagement;

public class CharScript : MonoBehaviour
{
    public TextMeshProUGUI[] texts;
    public TextMeshProUGUI SprayT,DeodorantT;

    Rigidbody2D rb;
    public float speed,spreyFactor;
    public int sprayPower,DeodorantCount,killed;
    Vector2 move,angle;
    public float health,sprayAmount, maxSprayAmount;
    public Vector2 boxSize;
    public LayerMask hitLayers;
    public Tilemap tilemap;
    public Image bar,bar2,SpreyImage;
    public bool isInSafeArea,isInSkunkArea,isInSmell;
    public GameObject coll, finalPanel;
    public ParticleSystem pS;
    RespawnScript Respawn;
    public Animator Animator;
    public Slider spreyBar;
    public TileControl tc;
    Vector2 mousepos;
    public AudioClip collectSound,spray;
    public AudioSource audioSource;

    public void Sound1()
    {
        audioSource.loop = false;
        audioSource.PlayOneShot(collectSound, 1);
    }
    void FixedUpdate()
    {
        // 1. Y�n Vekt�r�n� Bul (Hedef - Mevcut Konum)
        Vector2 lookDir = rb.position- mousepos;

        // 2. A��y� Hesapla (Radyan cinsinden gelir, Dereceye �eviririz)
        // Mathf.Atan2(y, x) bize x ekseniyle yap�lan a��y� verir.
        float angle = Mathf.Atan2(lookDir.y, lookDir.x) * Mathf.Rad2Deg;

        // 3. Rigidbody'ye A��y� Uygula
        rb.rotation = angle;
    }
    void Start()
    {
        foreach (var pos in tilemap.cellBounds.allPositionsWithin)
        {
            // E�er o koordinatta bir kare varsa
            if (tilemap.HasTile(pos))
            {
                // K�L�D� KIR: Art�k bu karenin rengi/yap�s� �zg�r
                tilemap.SetTileFlags(pos, TileFlags.None);
            }
        }
        rb =GetComponent<Rigidbody2D>();
        Respawn = GetComponent<RespawnScript>();
        spreyBar.maxValue = maxSprayAmount;
    }
    IEnumerator wait()
    {
        yield return new WaitForSeconds(.5f);
        health = 0;
       
    }
    private Dictionary<Vector3Int, float> hasarliKareler = new Dictionary<Vector3Int, float>();
    private HashSet<Vector3Int> oluKareler = new HashSet<Vector3Int>();

    void Update()
    {
      
        SprayT.text = sprayAmount.ToString("F1") + "/" + maxSprayAmount;
        DeodorantT.text= DeodorantCount.ToString();
        bar.rectTransform.sizeDelta = new Vector2(100, 100-health);
        bar2.color = new Color32(0, 0, 0, (byte)(health*2.55f));
        spreyBar.value = sprayAmount;
        if (isInSmell && health<=100)
        {
            health += Time.deltaTime * 150;
        }
        if(health>0 && !isInSmell)
        {
            health -= Time.deltaTime * 10;
           
        }
        if (health >=100)
        {
            health = 100;
            StartCoroutine(wait());
            Respawn.reSpan();
            sprayAmount = maxSprayAmount;
           
        }
        move.x = Input.GetAxis("Horizontal") * speed;
        move.y = Input.GetAxis("Vertical") * speed;
        rb.velocity = move;
        if (move.x!=0 || move.y!=0)
        {
            Animator.SetBool("Walking", true);
        }
        if (move.x == 0 && move.y == 0)
        {
            Animator.SetBool("Walking", false);
        }

         mousepos = Camera.main.ScreenToWorldPoint(Input.mousePosition);       
        if(Input.GetMouseButtonUp(0))
        {
          
            var main = pS.main;
            main.loop = true;
            pS.Stop();
            tc.isSpraying = false;

            audioSource.loop = false;
            audioSource.Stop();
        }
        if (Input.GetMouseButtonDown(0))
        {
            if (sprayAmount>0)
            {
                var main = pS.main;
                main.loop = true;
                pS.Play();
                tc.isSpraying = true;
                audioSource.loop = true;
                audioSource.PlayOneShot(spray, 1);
            }
           
        }
        if (Input.GetMouseButton(0) && sprayAmount>0)
        {
            sprayAmount -= Time.deltaTime* spreyFactor;
           

            Vector3Int merkezKoordinat = tilemap.WorldToCell(transform.position - transform.right);


            BoundsInt alan = new BoundsInt(
                merkezKoordinat.x - (int)boxSize.x,
                merkezKoordinat.y - (int)boxSize.y,
                merkezKoordinat.z,
                ((int)boxSize.x * 2) + 1, ((int)boxSize.y * 2) + 1, 1
            );
            float num = 0;
            foreach (var pozisyon in alan.allPositionsWithin)
            {
                TileBase tile = tilemap.GetTile(pozisyon);

                if (tile != null)
                {
                    float.TryParse(tile.name, out num);
                    if (num < sprayPower)
                    {
                        Color renk = tilemap.GetColor(pozisyon);
                        renk.a -= 2 * Time.deltaTime;
                        tc.HasarliKareEkle(pozisyon);
                        // ADIM 4: Yeni rengi ata
                        tilemap.SetColor(pozisyon, renk);

                        if (renk.a <= 0.1f)
                        {
                            tilemap.SetTile(pozisyon, null);
                            StartCoroutine(WaitForCell(pozisyon, tile,10-num*2));
                            
                        }
                    }

                }
            }

        }
        if (Input.GetKeyDown(KeyCode.E) && coll !=null&& coll.CompareTag("Deo"))
        {
            SpreyScripts ss = coll.GetComponent<SpreyScripts>();
            if (!ss.isInfinate)
            {
                float a = maxSprayAmount - sprayAmount;
                Respawn.Point.Remove(coll.transform);
                Respawn.Point.Add(coll.transform);
                if (a <= ss.spreyAmounts)
                {
                    ss.spreyAmounts -= maxSprayAmount - sprayAmount;
                    sprayAmount = maxSprayAmount;
                }
                else
                {
                    sprayAmount += ss.spreyAmounts;
                    ss.spreyAmounts = 0;
                    coll.gameObject.SetActive(false);
                }
                
            }
            else
            {
                Respawn.Point.Remove(coll.transform);
                Respawn.Point.Add(coll.transform);
                sprayAmount = maxSprayAmount;
            }
        }
        if (Input.GetKeyDown(KeyCode.Q) && coll!= null && coll.CompareTag("Skunk") && DeodorantCount>0)
        {
            
            coll.GetComponent<SkunkScript>().killed(tilemap);
            killed++;
            if (killed>=3)
            {
               finalPanel.gameObject.SetActive(true);

            }
        }
    }
  
    public void LoadScene(int num)
    {
        SceneManager.LoadScene(num);
    }
  

    
    IEnumerator WaitForCell(Vector3Int vec,TileBase tile,float time)
    {        
        yield return new WaitForSeconds(time);
    
        Color renk = tilemap.GetColor(vec);
        tilemap.SetColor(vec, renk);
        renk.a = 0;
        tilemap.SetTile(vec, tile);
        while (renk.a<=0.95)
        {
            renk.a += 1 * Time.deltaTime;
            tilemap.SetColor(vec, renk);
            yield return null;
        }
        renk.a = 1;
        tilemap.SetColor(vec, renk);
        tilemap.SetTile(vec, tile);

    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Smell"))
        {
            isInSmell = true;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Deo"))
        {
            isInSafeArea = true;
            coll = collision.gameObject;
            texts[1].gameObject.SetActive(true);
        }
        if (collision.CompareTag("Skunk"))
        {
            coll = collision.gameObject;
            isInSkunkArea = true;
            texts[0].gameObject.SetActive(true);
        }
        if (collision.CompareTag("Deodorand"))
        {
            Destroy(collision.gameObject);
            DeodorantCount++;
        }
        if(collision.name=="lvl3")
        {
            sprayPower = 4;
            SpreyImage.sprite = collision.GetComponent<SpriteRenderer>().sprite;
            Destroy(collision.gameObject);
            Sound1();
        }
        if (collision.name == "lvl2")
        {
            sprayPower = 3;
            SpreyImage.sprite = collision.GetComponent<SpriteRenderer>().sprite;
            Destroy(collision.gameObject);
            Sound1();
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Deo"))
        {
            isInSafeArea = false;
            coll = null;
            texts[1].gameObject.SetActive(false);
        }
        if (collision.CompareTag("Smell"))
        {
            isInSmell = false;
       

        }
        if (collision.CompareTag("Skunk"))
        {
            isInSkunkArea = false;
            texts[0].gameObject.SetActive(false);
        }
       
    }
    
}
