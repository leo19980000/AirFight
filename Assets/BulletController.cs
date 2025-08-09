using UnityEngine;

public class BulletController : MonoBehaviour
{
    [Header("子弹设置")]
    public float speed = 10f;        // 子弹速度
    public float lifetime = 3f;      // 子弹生存时间
    
    void Start()
    {
        // 3秒后自动销毁子弹（避免子弹无限飞行）
        Destroy(gameObject, lifetime);
    }
    
    void Update()
    {
        // 子弹向上移动
        transform.position += Vector3.up * speed * Time.deltaTime;
    }
    
    void OnTriggerEnter2D(Collider2D other)
    {
        // 如果碰到敌机（后面会用到）
        if (other.CompareTag("Enemy"))
        {
            // 销毁子弹
            Destroy(gameObject);
        }
    }
}