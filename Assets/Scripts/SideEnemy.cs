using UnityEngine;
using System.Collections;

public class SideEnemy : MonoBehaviour
{
    [Header("Enemy Positions")]
    public Transform leftSpawn;
    public Transform leftAttack;
    public Transform rightSpawn;
    public Transform rightAttack;

    [Header("Movement Settings")]
    [Min(0f)] public float initialSpawnDelay = 5f;
    [Min(0.01f)] public float moveSpeed = 4f;
    [Min(0f)] public float shootDelay = 2f;
    [Min(0f)] public float respawnTime = 5f;

    [Header("Bullet Settings")]
    public GameObject ballPrefab;
    [Min(0.01f)] public float bulletSpeed = 5f;
    [Min(1)] public int bulletCount = 3;
    public float spreadAngle = 15f;
    public float bulletSpacing = 0.2f;
    public float fireOffset = 0.5f;

    private Audio_Manager audioManager;
    private UI_Manager UI;
    private SpriteRenderer enemySprite;
    private Collider2D enemyCollider;
    private bool isDead;

    void Start()
    {
        audioManager = FindAnyObjectByType<Audio_Manager>();
        UI = GameObject.Find("UI_Manager").GetComponent<UI_Manager>();

        enemySprite = GetComponent<SpriteRenderer>();
        enemyCollider = GetComponent<Collider2D>();

        if (leftSpawn == null || leftAttack == null ||
            rightSpawn == null || rightAttack == null ||
            ballPrefab == null || enemySprite == null || enemyCollider == null)
        {
            Debug.LogError("SideEnemy: Assign all positions, the ball prefab, sprite and collider.", this);
            enabled = false;
            return;
        }

        SetVisible(false);
        StartCoroutine(AttackRoutine());
    }

    IEnumerator AttackRoutine()
    {
        yield return new WaitForSeconds(initialSpawnDelay);

        while (true)
        {
            // Randomly choose which side the enemy appears on.
            bool fromLeft = Random.Range(0, 2) == 0;
            Transform spawn = fromLeft ? leftSpawn : rightSpawn;
            Transform attack = fromLeft ? leftAttack : rightAttack;

            isDead = false;
            transform.position = spawn.position;
            SetVisible(true);

            // Fly down to the attack position.
            yield return StartCoroutine(MoveTo(attack.position));

            // Wait before shooting, unless the enemy is destroyed.
            float timer = 0f;
            while (!isDead && timer < shootDelay)
            {
                timer += Time.deltaTime;
                yield return null;
            }

            if (!isDead)
            {
                ShootSpread(fromLeft);
                yield return StartCoroutine(MoveTo(spawn.position));
            }

            SetVisible(false);
            GameObject explosion = Instantiate(UI.Boom, transform.position, transform.rotation);
            Destroy(explosion, 0.5f);
            yield return new WaitForSeconds(respawnTime);
        }
    }

    IEnumerator MoveTo(Vector3 target)
    {
        while (!isDead && Vector3.Distance(transform.position, target) > 0.01f)
        {
            transform.position = Vector3.MoveTowards(
                transform.position, target, moveSpeed * Time.deltaTime);
            yield return null;
        }

        if (!isDead)
            transform.position = target;
    }

    void ShootSpread(bool fromLeft)
    {
        // Aim inward and downward from whichever side we spawned on.
        float centerAngle = fromLeft ? 300f : 240f;
        int count = Mathf.Max(1, bulletCount);

        if (audioManager != null)
            audioManager.PlayFire();

        for (int i = 0; i < count; i++)
        {
            float offset = i - (count - 1) / 2f;
            float angle = centerAngle + offset * spreadAngle;

            Vector3 spawnPosition = transform.position
                + Vector3.down * fireOffset
                + Vector3.right * offset * bulletSpacing;

            GameObject newBall = Instantiate(ballPrefab, spawnPosition, Quaternion.identity);
            newBall.GetComponent<BallBehaviour>().ShootAtAngle(angle, bulletSpeed);
        }
    }

    void SetVisible(bool visible)
    {
        enemySprite.enabled = visible;
        enemyCollider.enabled = visible;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (isDead || !collision.gameObject.CompareTag("Ball") ||
            collision.gameObject.layer != LayerMask.NameToLayer("Kill Ball Layer"))
            return;

        BallBehaviour ball = collision.gameObject.GetComponent<BallBehaviour>();
        if (ball == null)
            return;

        // Use the same reflected-ball behavior as the original enemy.
        ball.PreservedVerticalVelocity = -ball.PreservedVerticalVelocity;
        isDead = true;
        SetVisible(false);

        if (audioManager != null)
            audioManager.PlayEnemyExplode();
    }
}
