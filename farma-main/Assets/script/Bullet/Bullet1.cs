using UnityEngine;

public class Bullet1 : MonoBehaviour
{
    public float bulletSpeed;

    private Vector3 direction;

    private PrefabInfo prefabInfo;

    private Vector3 startPos;
    public float maxDistance = 15f;
    
    public PooledObject pooledObject;
    public GameObject player;
    public PlayerStats playerStats;
    public HomeStats homeStats;

    void Awake()
    {
        pooledObject = GetComponent<PooledObject>();
        prefabInfo = GetComponent<PrefabInfo>();
        player = GameObject.FindWithTag("Player");
        playerStats = player.GetComponent<PlayerStats>();
        homeStats = GameObject.FindWithTag("Home").GetComponent<HomeStats>();

        if (prefabInfo != null)
        {
            bulletSpeed = prefabInfo._speed;
        }
        
        
    }

    public void TargetUpdate(Transform target)
    {
        startPos = transform.position;
        
        Vector3 targetPos = new Vector3(target.position.x, transform.position.y, target.position.z);
        direction = (targetPos - transform.position).normalized;
    }

    void Update()
    {
        Shoot();
        CheckDistance();
    }

    private void Shoot()
    {
        transform.position += direction * bulletSpeed * Time.deltaTime;
    }

    private void CheckDistance()
    {
        if (Vector3.Distance(startPos, transform.position) >= maxDistance)
        {
            if(pooledObject != null)
                pooledObject.DestroyObj();
        }
    }

    private void OnCollisionEnter(Collision col)
    {
        int layer = col.gameObject.layer;

        if (layer == LayerMask.NameToLayer("Player") ||
            layer == LayerMask.NameToLayer("Building"))
        {
            if (col.gameObject.CompareTag("Player"))
            {
                playerStats.Hit(prefabInfo._attack);
            }
            else if (col.gameObject.CompareTag("Home"))
            {
                homeStats.Hit(prefabInfo._attack);
            }
            if(pooledObject != null)
                pooledObject.DestroyObj();
        }
    }
}