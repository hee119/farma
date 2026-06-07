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

    private Collider homeCollider;

    void Awake()
    {
        pooledObject = GetComponent<PooledObject>();
        prefabInfo = GetComponent<PrefabInfo>();

        player = GameObject.FindWithTag("Player");
        playerStats = player.GetComponent<PlayerStats>();

        GameObject home = GameObject.FindWithTag("Home");
        homeStats = home.GetComponent<HomeStats>();
        homeCollider = home.GetComponent<Collider>();

        if (prefabInfo != null)
        {
            bulletSpeed = prefabInfo._speed;
        }
    }

    public void TargetUpdate(Transform target)
    {
        startPos = transform.position;

        Vector3 targetPos = new Vector3(
            target.position.x,
            transform.position.y,
            target.position.z
        );

        direction = (targetPos - transform.position).normalized;
    }

    void Update()
    {
        if (CheckHomeHit())
            return;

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
            if (pooledObject != null)
                pooledObject.DestroyObj();
        }
    }

    private bool CheckHomeHit()
    {
        if (homeCollider == null)
            return false;

        Vector3 closestPoint =
            homeCollider.ClosestPoint(transform.position);

        float distance =
            Vector3.Distance(transform.position, closestPoint);

        if (distance <= 0.1f)
        {
            homeStats.Hit(prefabInfo._attack);
            Debug.Log("Hitt");

            SFXManager.Instance.Play("Bullet");

            if (pooledObject != null)
                pooledObject.DestroyObj();

            return true;
        }

        return false;
    }

    private void OnCollisionEnter(Collision col)
    {
        Debug.Log($"Hit object: {col.gameObject.name}, Layer: {col.gameObject.layer}, Tag: {col.gameObject.tag}");

        int layer = col.gameObject.layer;

        if (layer == LayerMask.NameToLayer("Player"))
        {
            playerStats.Hit(prefabInfo._attack);

            SFXManager.Instance.Play("Bullet");

            if (pooledObject != null)
                pooledObject.DestroyObj();
        }
    }
}