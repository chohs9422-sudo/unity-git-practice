using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    public float speed = 5f;
    public GameObject BulletPrefab;
    public float BulletSpeed = 500f;

    [Header("방향별 애니메이션 프레임 (각 4장씩)")]
    public Sprite[] idleSprites;  // 정면 4장 (계속 반복)
    public Sprite[] leftSprites;  // 왼쪽 4장 (4번째에서 멈춤)
    public Sprite[] rightSprites; // 오른쪽 4장 (4번째에서 멈춤)
    public float frameDelay = 0.08f;

    private SpriteRenderer spriteRenderer;
    private Sprite[] lastSprites;
    private float animTimer;
    private int frameIndex;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        Sprite[] currentSprites = idleSprites;

        if (Input.GetKey(KeyCode.W)) transform.Translate(0, speed * Time.deltaTime, 0);
        if (Input.GetKey(KeyCode.S)) transform.Translate(0, -speed * Time.deltaTime, 0);

        if (Input.GetKey(KeyCode.A))
        {
            transform.Translate(-speed * Time.deltaTime, 0, 0);
            currentSprites = leftSprites;
        }

        if (Input.GetKey(KeyCode.D))
        {
            transform.Translate(speed * Time.deltaTime, 0, 0);
            currentSprites = rightSprites;
        }

        if (currentSprites != lastSprites)
        {
            lastSprites = currentSprites;
            frameIndex = 0;
            animTimer = 0f;
        }

        if (currentSprites != null && currentSprites.Length > 0)
        {
            animTimer += Time.deltaTime;
            if (animTimer >= frameDelay)
            {
                animTimer = 0f;
                if (currentSprites == idleSprites)
                {
                    frameIndex = (frameIndex + 1) % currentSprites.Length;
                }
                else if (frameIndex < currentSprites.Length - 1)
                {
                    frameIndex++;
                }
            }
            spriteRenderer.sprite = currentSprites[frameIndex];
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            GameObject Bullet = Instantiate(BulletPrefab, transform.position, Quaternion.identity);
            Bullet.GetComponent<Rigidbody2D>().AddForce(Vector2.up * BulletSpeed);
        }
    }
}