using UnityEngine;

/// <summary>
/// 敌方战机发射炮弹脚本：每隔1.5秒向下发射炮弹
/// </summary>
public class EnemyShoot : MonoBehaviour
{
    [Header("发射配置")]
    public GameObject bulletPrefab; // 共用的炮弹预制体
    public float shootInterval = 1.5f; // 发射间隔（1.5秒）
    public Transform firePoint; // 敌方发射点（正方形底部）
    public float bulletSpeed = 3f; // 敌方炮弹速度（向下）

    private float shootTimer; // 发射计时器

    private void Update()
    {
        shootTimer += Time.deltaTime;

        if (shootTimer >= shootInterval)
        {
            ShootBullet();
            shootTimer = 0f;
        }
    }

    private void ShootBullet()
    {
        if (bulletPrefab == null)
        {
            Debug.LogError("敌方炮弹预制体未赋值！");
            return;
        }

        // 确定发射位置
        Vector3 spawnPos = firePoint != null ? firePoint.position : transform.position;
        // 生成炮弹（关键：设置旋转为0，避免方向错误）
        GameObject bullet = Instantiate(bulletPrefab, spawnPos, Quaternion.identity);

        // 1. 获取炮弹的飞行脚本
        BulletMovement bulletMovement = bullet.GetComponent<BulletMovement>();
        if (bulletMovement != null)
        {
            // 2. 设置炮弹速度（覆盖默认值）
            bulletMovement.bulletSpeed = this.bulletSpeed;
            // 3. 设置飞行方向为向下
            bulletMovement.SetFlyDirection(Vector2.down);
        }

        // 额外：关闭炮弹的碰撞体检测自身（避免自碰撞）
        Collider2D bulletCollider = bullet.GetComponent<Collider2D>();
        if (bulletCollider != null)
        {
            // 忽略与自身的碰撞
            Physics2D.IgnoreCollision(bulletCollider, GetComponent<Collider2D>());
        }
    }
}