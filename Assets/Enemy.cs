using System.Collections;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public int maxHp = 3;
    public GameObject explosionPrefab;
    public float explosionScale = 1f;

    private SpriteRenderer spriteRenderer; 
    private Color originalColor;
    private int currentHp;

    public float moveSpeed = 2f;
    public float changeTime = 1f;
    public float minX = -2f;
    public float maxX = 2f;

    private int dir;
    private float timer;

    void Start()
    {
        currentHp = maxHp;

        spriteRenderer = GetComponent<SpriteRenderer>();
        originalColor = spriteRenderer.color;

        dir = Random.Range(-1, 2);
    }

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= changeTime)
        {
            dir = Random.Range(-1, 2);
            timer = 0f;
        }

        Vector3 pos = transform.position;
        pos.x += dir * moveSpeed * Time.deltaTime;

        if (pos.x <= minX)
        {
            pos.x = minX;
            dir = 1;
        }
        else if (pos.x >= maxX)
        {
            pos.x = maxX;
            dir = -1;
        }

        transform.position = pos;
    }

    public void TakeDamage(int damage)
    {
        currentHp -= damage;

        StopAllCoroutines();
        StartCoroutine(HitFlash());

        if (currentHp <= 0)
        {
            Die();
        }
    }

IEnumerator HitFlash()
    {
        for (int i = 0; i < 2; i++)
        {
            spriteRenderer.color = new Color(10f, 10f, 10f, 1f); 
            yield return new WaitForSeconds(0.1f);    

            spriteRenderer.color = originalColor; 
            yield return new WaitForSeconds(0.1f);   
        }
    }

    void Die()
    {
        if (explosionPrefab != null)
        {
            GameObject boom = Instantiate(explosionPrefab, transform.position, Quaternion.identity);
            boom.transform.localScale = Vector3.one * explosionScale; // 설정한 배율만큼 폭발 크기 변경
        }
        Destroy(gameObject);
    }
}