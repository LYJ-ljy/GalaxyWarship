using UnityEngine;
using UnityEngine.SceneManagement;
// 新增：引入TextMeshPro命名空间
using TMPro;

/// <summary>
/// 全局游戏管理器：处理击杀数、胜利/失败逻辑、场景跳转（适配TextMeshPro）
/// </summary>
public class GameManagerCore : MonoBehaviour
{
    // 单例模式，让其他脚本可以访问
    public static GameManagerCore instance;

    [Header("游戏配置")]
    public int killTarget = 10; // 胜利所需击杀数
    public float countdownTime = 15f; // 倒计时时长（10秒）


    [Header("UI引用")]
    public TMP_Text killCountText; // 击杀数显示的UI文本
    public TMP_Text countdownText; // 倒计时显示的UI文本



    private int currentKillCount = 0; // 当前击杀数
    private float currentCountdownTime; // 当前剩余倒计时时间
    private bool isCountdownRunning = false; // 倒计时是否在运行

    private void Awake()
    {
        // 单例模式优化：避免重复创建（解决多场景单例冲突）
        if (instance == null)
        {
            instance = this;
            // 取消DontDestroyOnLoad，改为在游戏场景中重新初始化（关键！）
            // DontDestroyOnLoad(gameObject); // 注释掉这行，避免数据保留
        }
        else
        {
            // 如果已有单例，销毁新的实例
            Destroy(gameObject);
        }
    }

    private void OnEnable()
    {
        // 监听场景加载完成事件，用于重置数据
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        // 移除监听，避免内存泄漏
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void Update()
    {
        // 只有倒计时运行时，才更新剩余时间
        if (isCountdownRunning)
        {
            // 减少倒计时时间
            currentCountdownTime -= Time.deltaTime;
            // 更新倒计时UI
            UpdateCountdownUI();

            // 倒计时结束，判断是否胜利
            if (currentCountdownTime <= 0f)
            {
                currentCountdownTime = 0f;
                isCountdownRunning = false;
                // 击杀数未达标，跳转失败界面
                if (currentKillCount < killTarget)
                {
                    LoseGame("时间到！击杀数未达标");
                }
            }
        }
    }

    /// <summary>
    /// 场景加载完成时的回调：重置游戏数据和倒计时
    /// </summary>
    /// <param name="scene">加载的场景</param>
    /// <param name="mode">加载模式</param>
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // 判断是否进入游戏场景（替换为你的游戏场景名称）
        if (scene.name == "GameScene")
        {
            // 重置游戏数据和倒计时
            ResetGameData();
            // 启动倒计时
            StartCountdown();
        }
        else
        {
            // 进入非游戏场景，清空UI引用
            killCountText = null;
            countdownText = null;
            // 停止倒计时
            isCountdownRunning = false;
        }
    }

    /// <summary>
    /// 重置游戏数据（每次进入游戏场景时调用）
    /// </summary>
    public void ResetGameData()
    {
        currentKillCount = 0;
        UpdateKillCountUI();
        // 重置倒计时时间
        currentCountdownTime = countdownTime;
    }

    /// <summary>
    /// 启动倒计时
    /// </summary>
    private void StartCountdown()
    {
        isCountdownRunning = true;
        UpdateCountdownUI(); // 初始化倒计时UI
    }

    /// <summary>
    /// 停止倒计时（胜利/失败时调用）
    /// </summary>
    private void StopCountdown()
    {
        isCountdownRunning = false;
    }

    /// <summary>
    /// 增加击杀数（敌方被击中时调用）
    /// </summary>
    public void AddKillCount()
    {
        currentKillCount++;
        UpdateKillCountUI();

        // 检查是否达到胜利条件
        if (currentKillCount >= killTarget)
        {
            StopCountdown(); // 停止倒计时
            WinGame();
        }
    }

    /// <summary>
    /// 更新击杀数UI显示
    /// </summary>
    private void UpdateKillCountUI()
    {
        if (killCountText != null)
        {
            killCountText.text = "击杀数：" + currentKillCount + "/" + killTarget;
        }
    }

    /// <summary>
    /// 更新倒计时UI显示（保留整数秒数）
    /// </summary>
    private void UpdateCountdownUI()
    {
        if (countdownText != null)
        {
            int remainingSeconds = Mathf.CeilToInt(currentCountdownTime); // 向上取整，显示剩余整秒
            countdownText.text = "剩余时间：" + remainingSeconds + "s";
        }
    }

    /// <summary>
    /// 游戏胜利：跳转胜利界面（替换为你的胜利场景名称）
    /// </summary>
    private void WinGame()
    {
        SceneManager.LoadScene("UIVictory");
    }

    /// <summary>
    /// 游戏失败：跳转失败界面（替换为你的失败场景名称）
    /// </summary>
    /// <param name="reason">失败原因（可选）</param>
    public void LoseGame(string reason = "")
    {
        StopCountdown(); // 停止倒计时
        // 可根据reason做额外处理（如显示失败原因）
        SceneManager.LoadScene("UIFailure");
    }

    // 兼容原有调用（玩家被击中时的失败逻辑）
    public void LoseGame()
    {
        LoseGame("被敌方炮弹击中！");
    }
}