using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("移动设置")]
    public float moveSpeed = 5f;  // 移动速度

    [Header("移动边界")]
    public float leftBound = -8f;   // 左边界
    public float rightBound = 8f;   // 右边界  
    public float topBound = 4f;     // 上边界
    public float bottomBound = -4f; // 下边界

    [Header("射击设置")]
    public GameObject bulletPrefab;    // 子弹预制体
    public Transform firePoint;        // 发射点
    public float fireRate = 0.3f;      // 射击间隔
    private float nextFireTime = 0f;   // 下次射击时间

    void Update()
    {
        // 移动控制
        HandleMovement();

        // 射击控制
        HandleShooting();
    }

    void HandleMovement()
    {
        // 获取键盘输入
        float horizontal = Input.GetAxis("Horizontal"); // A/D 或 左右箭头
        float vertical = Input.GetAxis("Vertical");     // W/S 或 上下箭头

        // 计算移动方向
        Vector3 movement = new Vector3(horizontal, vertical, 0);

        // 应用移动
        transform.position += movement * moveSpeed * Time.deltaTime;

        // 限制在屏幕边界内
        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x, leftBound, rightBound);
        pos.y = Mathf.Clamp(pos.y, bottomBound, topBound);
        transform.position = pos;
    }

    void HandleShooting()
    {
        // 自动连续射击
        if (Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireRate;
        }
    }
    
    void Shoot()
    {
        if (bulletPrefab != null)
        {
            // 在飞机位置稍微靠上的地方生成子弹
            Vector3 spawnPos = firePoint != null ? firePoint.position : transform.position + Vector3.up * 0.5f;
            Instantiate(bulletPrefab, spawnPos, Quaternion.identity);
        }
    }
    

}
