using UnityEngine;

/// <summary>
/// 炮弹碰撞脚本：通用击中逻辑，击中敌我均爆炸
/// </summary>
public class BulletCollision : MonoBehaviour
{
    [Tooltip("爆炸特效预制体")]
    public GameObject explosionEffectPrefab;
    // 新增：标记是否已处理碰撞，避免重复触发
    private bool isCollided = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        // 如果已经处理过碰撞，直接返回
        if (isCollided) return;

        // 1. 击中敌方战机（EnemyShip）
        if (other.CompareTag("EnemyShip"))
        {
            isCollided = true;
            SpawnExplosion(other.transform.position);
            Destroy(other.gameObject);
            GameManagerCore.instance.AddKillCount();
            Destroy(gameObject);
        }
        // 2. 击中己方战机（PlayerShip）
        else if (other.CompareTag("PlayerShip"))
        {
            isCollided = true;
            SpawnExplosion(other.transform.position);
            Destroy(other.gameObject);
            GameManagerCore.instance.LoseGame();
            Destroy(gameObject);
        }
    }

    private void SpawnExplosion(Vector3 position)
    {
        if (explosionEffectPrefab != null)
        {
            Instantiate(explosionEffectPrefab, position, Quaternion.identity);
        }
    }
}