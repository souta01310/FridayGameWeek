using UnityEngine;
using UnityEngine.InputSystem; // Input Systemを使うために必要
using UnityEngine.SceneManagement; // シーン切り替えに必要

public class SceneManager: MonoBehaviour
{
    [Header("移動先のシーン設定")]
    public string targetSceneName = "GameScene"; //  移動したいシーンの名前

    void Update()
    {
        // キーボードが存在し、かつスペースキーが「このフレームで押されたか」を判定
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            ChangeScene();
        }
    }

    // シーンを切り替えるメソッド
    void ChangeScene()
    {
        // 指定されたシーン名が空っぽでないかチェック
        if (!string.IsNullOrEmpty(targetSceneName))
        {
            //Debug.Log($"{targetSceneName} へシーンを切り替えます。");
            SceneManager.LoadScene(targetSceneName);
        }
        else
        {
            Debug.LogWarning("移動先のシーン名（Target Scene Name）が設定されていません！");
        }
    }
}