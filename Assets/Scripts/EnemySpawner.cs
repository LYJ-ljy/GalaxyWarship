using UnityEngine;
using System.Collections; // 新增这一行
/// <summary>
/// 敌方战机生成脚本：在x(-1,1)、y=3位置动态生成，向下移动
/// </summary>
public class EnemySpawner : MonoBehaviour
{
    [Header("生成参数")]
    public GameObject enemyShipPrefab; // 敌方战机预制体
    public float spawnInterval = 1.5f; // 生成间隔（1.5秒生成一个，可调整）
    public float enemyMoveSpeed = 0.5f; // 敌方向下移动的速度（小坐标下的合适速度）
    [Header("生成位置范围")]
    public float spawnXMin = -2f; // 生成最小X坐标
    public float spawnXMax = 2f; // 生成最大X坐标
    public float spawnY = 5f; // 生成Y坐标
    private Coroutine spawnCoroutine; // 保存协程引用，用于停止
    private void Start()
    {
        // 启动协程，循环生成敌方战机
        StartCoroutine(SpawnEnemyCoroutine());
    }

    private void OnDestroy()
    {
        // 场景卸载时停止协程，避免残留
        if (spawnCoroutine != null)
        {
            StopCoroutine(spawnCoroutine);
        }
    }

    /// <summary>
    /// 协程：定时在指定位置生成敌方战机
    /// </summary>
    private IEnumerator SpawnEnemyCoroutine()
    {
        // 无限循环生成，直到游戏结束
        while (true)
        {
            // 1. 随机生成X坐标（在-1到1之间）
            float randomX = Random.Range(spawnXMin, spawnXMax);
            // 2. 确定生成位置：(randomX, spawnY, 0)
            Vector3 spawnPos = new Vector3(randomX, spawnY, 0);
            // 3. 生成敌方战机
            GameObject enemy = Instantiate(enemyShipPrefab, spawnPos, Quaternion.identity);
            // 4. 给敌方战机添加移动脚本，并传递移动速度
            EnemyMovement enemyMovement = enemy.AddComponent<EnemyMovement>();
            enemyMovement.moveSpeed = this.enemyMoveSpeed;

            // 5. 等待指定间隔后，生成下一个敌方战机
            yield return new WaitForSeconds(spawnInterval);
        }
    }
}

/// <summary>
/// 敌方战机移动脚本：向下移动，超出屏幕后销毁
/// </summary>
public class EnemyMovement : MonoBehaviour
{
    public float moveSpeed; // 移动速度（由生成器赋值）
    private float bottomBoundary = -4f; // 屏幕底部边界（超出则销毁）

    private void Update()
    {
        // 向下移动（Vector2.down对应Y轴负方向）
        transform.Translate(Vector2.down * moveSpeed * Time.deltaTime);

        // 超出底部边界后，销毁敌方战机
        if (transform.position.y < bottomBoundary)
        {
            Destroy(gameObject);
        }
    }
}