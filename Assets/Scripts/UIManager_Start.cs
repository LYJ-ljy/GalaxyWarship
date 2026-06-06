using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class UIManager_Start : MonoBehaviour
{
    // 按钮点击事件：开始游戏
    public void OnStartGameButtonClick()
    {
        // 加载游戏场景（场景索引为1，对应生成设置中的顺序）
        SceneManager.LoadScene(1);
    }

    // 按钮点击事件：退出游戏
    public void OnQuitGameButtonClick()
    {
        // 编辑器中退出播放模式，打包后退出应用
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}