using UnityEngine;
using UnityEngine.Pool;

public class Bullet : MonoBehaviour
{
    public float speed = 20f;
    private Rigidbody rb;

    private IObjectPool<GameObject> pool;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void SetPool(IObjectPool<GameObject> _pool)
    {
        pool = _pool;
    }

    // Update is called once per frame
    void OnEnable()
    {
        rb.linearVelocity = transform.forward * speed;

        Invoke("ReturnToPool", 3f);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Wall"))
        {
            CancelInvoke("ReturnToPool");
            ReturnToPool();
        }
    }

    private void ReturnToPool()
    {
        if(pool != null)
        {
            pool.Release(gameObject);
        }
    }
}
