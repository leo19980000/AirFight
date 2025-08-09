using UnityEngine;
using UnityEngine.UIElements;

public class UIToolkitManager : MonoBehaviour
{
    [Header("游戏数据")]
    public PlayerHealth playerHealth;
    
    private Label healthLabel;
    private Label scoreLabel;
    private int currentScore = 0;
    
    void Start()
    {
        // 获取UI Document
        var uiDocument = GetComponent<UIDocument>();
        var root = uiDocument.rootVisualElement;
        
        // 找到UI元素
        healthLabel = root.Q<Label>("health-label");
        scoreLabel = root.Q<Label>("score-label");
        
        // 如果没有手动分配PlayerHealth，自动查找
        if (playerHealth == null)
        {
            playerHealth = FindObjectOfType<PlayerHealth>();
        }
        
        // 设置初始样式
        if (healthLabel != null)
        {
            // healthLabel.style.color = Color.red;
            // healthLabel.style.fontSize = 24;
            // healthLabel.style.position = Position.Absolute;
            // healthLabel.style.top = 20;
            // healthLabel.style.left = 20;
        }
        
        if (scoreLabel != null)
        {
            // scoreLabel.style.color = Color.yellow;
            // scoreLabel.style.fontSize = 24;
            // scoreLabel.style.position = Position.Absolute;
            // scoreLabel.style.top = 20;
            // scoreLabel.style.right = 20;
        }
        
        UpdateUI();
    }
    
    void Update()
    {
        UpdateUI();
    }
    
    void UpdateUI()
    {
        // 更新血量显示
        if (playerHealth != null && healthLabel != null)
        {
            healthLabel.text = "Health: " + playerHealth.currentHealth + "/" + playerHealth.maxHealth;
        }
        
        // 更新分数显示
        if (scoreLabel != null)
        {
            scoreLabel.text = "Score: " + currentScore;
        }
    }
    
    public void AddScore(int points)
    {
        currentScore += points;
        Debug.Log("得分! +" + points + " 总分: " + currentScore);
    }
    
    public int GetScore()
    {
        return currentScore;
    }
}