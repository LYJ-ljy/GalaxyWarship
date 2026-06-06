using UnityEngine;

/// <summary>
/// 己方战机脚本：WSAD移动 + 鼠标左键发射炮弹（从顶点发射）
/// </summary>
public class PlayerMovement : MonoBehaviour
{
    [Header("移动参数")]
    public float moveSpeed = 30f;
    public float leftBoundary = -600f;
    public float rightBoundary = 600f;
    public float bottomBoundary = -320f;
    public float topBoundary = 320f;

    [Header("炮弹发射参数")]
    public GameObject bulletPrefab; // 炮弹预制体引用
    public Transform firePoint; // 炮弹发射点（三角形顶点）

    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        HandleMovement();
        HandleShooting();
    }

    /// <summary>
    /// 战机移动逻辑
    /// </summary>
    private void HandleMovement()
    {
        float horizontalInput = Input.GetAxis("Horizontal");
        float verticalInput = Input.GetAxis("Vertical");
        Vector2 moveDirection = new Vector2(horizontalInput, verticalInput).normalized;

        Vector2 targetPosition = rb.position + moveDirection * moveSpeed * Time.deltaTime;
        // 限制边界
        targetPosition.x = Mathf.Clamp(targetPosition.x, leftBoundary, rightBoundary);
        targetPosition.y = Mathf.Clamp(targetPosition.y, bottomBoundary, topBoundary);

        rb.MovePosition(targetPosition);
    }

    /// <summary>
    /// 炮弹发射逻辑：鼠标左键点击发射
    /// </summary>
    private void HandleShooting()
    {
        // 鼠标左键点击一次，发射一个炮弹
        if (Input.GetMouseButtonDown(0))
        {
            ShootBullet();
        }
    }

    /// <summary>
    /// 生成炮弹并发射（从发射点位置生成）
    /// </summary>
    private void ShootBullet()
    {
        if (bulletPrefab == null)
        {
            Debug.LogError("炮弹预制体未赋值！");
            return;
        }
        if (firePoint == null)
        {
            Debug.LogError("发射点未赋值！");
            return;
        }

        Vector3 spawnPosition = firePoint.position;
        GameObject bullet = Instantiate(bulletPrefab, spawnPosition, firePoint.rotation);

        // 新增：设置己方炮弹的飞行方向为向上
        BulletMovement bulletMovement = bullet.GetComponent<BulletMovement>();
        if (bulletMovement != null)
        {
            bulletMovement.SetFlyDirection(Vector2.up);
            // 可选：设置己方炮弹的速度
            bulletMovement.bulletSpeed = 5f;
        }

        // 额外：忽略己方炮弹与自身的碰撞
        Collider2D bulletCollider = bullet.GetComponent<Collider2D>();
        if (bulletCollider != null)
        {
            Physics2D.IgnoreCollision(bulletCollider, GetComponent<Collider2D>());
        }
    }
}