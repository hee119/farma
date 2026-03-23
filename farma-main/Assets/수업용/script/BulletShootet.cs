using UnityEngine;
using UnityEngine.Pool;

public class BulletShootet : MonoBehaviour
{
    public GameObject bulletPrefab;

    [Header("연사 속도 설정")]
    public float fireRate = 0.1f;
    private float nextFireTime = 0f;

    private IObjectPool<GameObject> pool;

    private void Start()
    {
        pool = new ObjectPool<GameObject>(
            createFunc: () =>
            {
                GameObject obj = Instantiate(bulletPrefab);
                obj.GetComponent<Bullet>().SetPool(pool);
                return obj;
            },
            actionOnGet: (obj) =>
            {
                obj.transform.position = transform.position;
                obj.transform.rotation = transform.rotation;
                obj.SetActive(true);
            },
            actionOnRelease: (obj) => obj.SetActive(false),
            actionOnDestroy: (obj) => Destroy(obj),
            defaultCapacity: 20,
            maxSize: 50
            );
    }

    private void Update()
    {
        if(Input.GetMouseButton(0) && Time.time >= nextFireTime)
        {
            nextFireTime = Time.time + fireRate;
            pool.Get();
        }
    }
}
