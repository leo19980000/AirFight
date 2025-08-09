using UnityEngine;

public class EnemyController : MonoBehaviour
{
    [Header("敌机设置")]
    public float speed = 3f;           // 移动速度
    public int health = 3;             // 血量
    public int scoreValue = 10;        // 分数价值
    
    [Header("边界设置")]
    public float destroyY = -6f;       // 超出此Y值则销毁
    
    void Update()
    {
        // 向下移动
        transform.position += Vector3.down * speed * Time.deltaTime;
        
        // 超出屏幕边界则销毁
        if (transform.position.y < destroyY)
        {
            Destroy(gameObject);
        }
    }
    
void OnTriggerEnter2D(Collider2D other)
    {
        // 被子弹击中
        if (other.CompareTag("Bullet"))
        {
            TakeDamage(1);
            Destroy(other.gameObject); // 销毁子弹
        }
        
        // 撞击玩家
        if (other.CompareTag("Player"))
        {
            Debug.Log("玩家被撞击!");
            // 这里后面会添加玩家受伤逻辑
            Destroy(gameObject); // 销毁敌机
        }
    }
    
    void TakeDamage(int damage)
    {
        health -= damage;
        
        // 简单的受伤反馈：闪烁
        StartCoroutine(FlashEffect());
        
        if (health <= 0)
        {
            Die();
        }
    }
    
    void Die()
    {
        // 添加分数
        UIToolkitManager uiManager = FindObjectOfType<UIToolkitManager>();
        if (uiManager != null)
        {
            uiManager.AddScore(scoreValue);
        }
        
        // 这里可以添加爆炸特效
        Destroy(gameObject);
    }
    
    System.Collections.IEnumerator FlashEffect()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        Color originalColor = sr.color;
        
        // 变白
        sr.color = Color.white;
        yield return new WaitForSeconds(0.1f);
        
        // 恢复原色
        sr.color = originalColor;
    }
}