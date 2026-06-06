using UnityEngine;

/// <summary>
/// 炮弹飞行脚本：支持指定飞行方向，添加远距离销毁
/// </summary>
public class BulletMovement : MonoBehaviour
{
    [Header("炮弹参数")]
    public float bulletSpeed = 10f; // 炮弹飞行速度
    [Tooltip("炮弹飞行的最大距离（超出则销毁，单位：世界坐标）")]
    public float maxFlightDistance = 100f; // 远距离销毁阈值

    private Rigidbody2D rb;
    private Vector3 spawnPosition;
    // 新增：飞行方向（默认向上）
    private Vector2 flyDirection = Vector2.up;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        spawnPosition = transform.position;
        // 根据指定方向设置速度
        rb.velocity = flyDirection * bulletSpeed;
    }

    private void Update()
    {
        // 远距离销毁
        float currentDistance = Vector3.Distance(transform.position, spawnPosition);
        if (currentDistance > maxFlightDistance)
        {
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// 外部设置炮弹的飞行方向（供敌方发射脚本调用）
    /// </summary>
    /// <param name="direction">飞行方向</param>
    public void SetFlyDirection(Vector2 direction)
    {
        flyDirection = direction;
        // 立即更新速度（避免Start方法延迟）
        if (rb != null)
        {
            rb.velocity = flyDirection * bulletSpeed;
        }
    }
}