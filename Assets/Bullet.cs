using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float lifeTime = 3f; // thời gian tự hủy

    void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        // Có thể thêm hiệu ứng hoặc kiểm tra tag nếu muốn
        Destroy(gameObject);
    }
}
