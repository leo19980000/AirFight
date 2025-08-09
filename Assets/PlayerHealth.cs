using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [Header("玩家血量")]
    public int maxHealth = 5;          // 最大血量
    public int currentHealth;          // 当前血量
    public float invulnerableTime = 2f; // 无敌时间
    
    private bool isInvulnerable = false; // 是否无敌状态
    private SpriteRenderer spriteRenderer;
    
    void Start()
    {
        currentHealth = maxHealth;
        spriteRenderer = GetComponent<SpriteRenderer>();
        Debug.Log("玩家血量: " + currentHealth + "/" + maxHealth);
    }
    
    void OnTriggerEnter2D(Collider2D other)
    {
        // 被敌机撞击
        if (other.CompareTag("Enemy") && !isInvulnerable)
        {
            TakeDamage(1);
            Destroy(other.gameObject); // 销毁敌机
        }
    }
    
    public void TakeDamage(int damage)
    {
        if (isInvulnerable) return;
        
        currentHealth -= damage;
        Debug.Log("玩家受伤! 剩余血量: " + currentHealth + "/" + maxHealth);
        
        // 开始无敌状态
        StartCoroutine(InvulnerableState());
        
        if (currentHealth <= 0)
        {
            Die();
        }
    }
    
    void Die()
    {
        Debug.Log("玩家死亡!");
        // 暂停游戏
    }
    
    System.Collections.IEnumerator InvulnerableState()
    {
        isInvulnerable = true;
        
        // 闪烁效果
        for (int i = 0; i < 10; i++)
        {
            spriteRenderer.color = new Color(1, 1, 1, 0.5f); // 半透明
            yield return new WaitForSeconds(0.1f);
            spriteRenderer.color = new Color(1, 1, 1, 1f);   // 不透明
            yield return new WaitForSeconds(0.1f);
        }
        
        isInvulnerable = false;
    }
    
    public void Heal(int healAmount)
    {
        currentHealth = Mathf.Min(currentHealth + healAmount, maxHealth);
        Debug.Log("玩家回血! 当前血量: " + currentHealth + "/" + maxHealth);
    }
}