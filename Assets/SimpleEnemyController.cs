using UnityEngine;

public class SimpleEnemyController : MonoBehaviour
{
    public float speed = 3f;
    public int health = 3;

    void Update()
    {
        // 向下移动
        transform.position += Vector3.down * speed * Time.deltaTime;

        // 超出屏幕则销毁
        if (transform.position.y < -6f)
        {
            Destroy(gameObject);
        }
    }
    
    void OnTriggerEnter2D(Collider2D other)
        {
            Debug.Log("=== 碰撞发生 ===");
        }
        
        void OnCollisionEnter2D(Collision2D collision)
        {
            Debug.Log("=== 物理碰撞发生 ===");
        }
        
        void Start()
        {
            Debug.Log("敌机脚本已启动: " + gameObject.name);
        }
}