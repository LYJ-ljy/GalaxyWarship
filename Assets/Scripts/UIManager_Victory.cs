using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManager_Victory : MonoBehaviour
{
    // 重新开始按钮点击事件
    public void OnRestartClick()
    {
        // 加载开始界面（场景列表中第一个场景，索引0）
        SceneManager.LoadScene(0);
    }

    // 退出游戏按钮点击事件
    public void OnQuitClick()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}