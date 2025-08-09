using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("游戏状态")]
    public bool isGameOver = false;
    public bool isPaused = false;
    
    [Header("组件引用")]
    public PlayerHealth playerHealth;
    public UIToolkitManager uiManager;
    
    void Start()
    {
        // 确保游戏正常运行
        Time.timeScale = 1f;
        
        // 自动查找组件
        if (playerHealth == null)
            playerHealth = FindObjectOfType<PlayerHealth>();
        if (uiManager == null)
            uiManager = FindObjectOfType<UIToolkitManager>();
    }
    
    void Update()
    {
        // 检查游戏结束条件
        if (!isGameOver && playerHealth != null && playerHealth.currentHealth <= 0)
        {
            GameOver();
        }
        
        // 按ESC暂停/继续游戏
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
                ResumeGame();
            else
                PauseGame();
        }
        
        // 游戏结束时按R重新开始
        if (isGameOver && Input.GetKeyDown(KeyCode.R))
        {
            RestartGame();
        }
    }
    
    public void GameOver()
    {
        isGameOver = true;
        Time.timeScale = 0f; // 暂停游戏
        
        Debug.Log("=== 游戏结束 ===");
        Debug.Log("最终分数: " + (uiManager != null ? uiManager.GetScore() : 0));
        Debug.Log("按 R 键重新开始");
        Debug.Log("===============");
    }
    
    public void PauseGame()
    {
        isPaused = true;
        Time.timeScale = 0f;
        Debug.Log("游戏暂停 - 按ESC继续");
    }
    
    public void ResumeGame()
    {
        isPaused = false;
        Time.timeScale = 1f;
        Debug.Log("游戏继续");
    }
    
    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    
    void OnGUI()
    {
        // 只显示游戏结束和暂停界面，不显示HUD
        
        // 游戏结束界面
        if (isGameOver)
        {
            // 创建半透明背景
            GUI.color = new Color(0, 0, 0, 0.8f);
            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
            
            GUI.color = Color.red;
            GUI.skin.label.fontSize = 48;
            GUI.skin.label.alignment = TextAnchor.MiddleCenter;
            GUI.Label(new Rect(0, Screen.height/2 - 150, Screen.width, 60), "GAME OVER");
            
            GUI.color = Color.white;
            GUI.skin.label.fontSize = 32;
            GUI.Label(new Rect(0, Screen.height/2 - 80, Screen.width, 40), "Final Score: " + (uiManager != null ? uiManager.GetScore() : 0));
            
            GUI.skin.label.fontSize = 24;
            GUI.Label(new Rect(0, Screen.height/2 - 30, Screen.width, 30), "Press R to restart");
        }
        
        // 暂停界面
        else if (isPaused)
        {
            // 创建半透明背景
            GUI.color = new Color(0, 0, 0, 0.6f);
            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
            
            GUI.color = Color.yellow;
            GUI.skin.label.fontSize = 48;
            GUI.skin.label.alignment = TextAnchor.MiddleCenter;
            GUI.Label(new Rect(0, Screen.height/2 - 60, Screen.width, 60), "Game Stop");
            
            GUI.color = Color.white;
            GUI.skin.label.fontSize = 24;
            GUI.Label(new Rect(0, Screen.height/2 + 20, Screen.width, 30), "Press ESC Continue");
        }
        
        // 重置GUI设置
        GUI.color = Color.white;
        GUI.skin.label.fontSize = 12;
        GUI.skin.label.alignment = TextAnchor.UpperLeft;
    }
}