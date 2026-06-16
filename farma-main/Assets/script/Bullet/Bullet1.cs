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
        if (player != null)
            playerStats = player.GetComponent<PlayerStats>();

        GameObject home = GameObject.FindWithTag("Home");
        if (home != null)
            homeStats = home.GetComponent<HomeStats>();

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
            pooledObject?.DestroyObj();
        }
    }

    private void OnCollisionEnter(Collision col)
    {
        Debug.Log(
            $"Hit object: {col.gameObject.name}, " +
            $"Layer: {col.gameObject.layer}, " +
            $"Tag: {col.gameObject.tag}"
        );

        if (col.gameObject.CompareTag("Player"))
        {
            if (playerStats != null)
            {
                playerStats.Hit(prefabInfo._attack);

                SFXManager.Instance.Play("Bullet");

                pooledObject?.DestroyObj();
            }
        }
        else if (col.gameObject.CompareTag("Home"))
        {
            if (homeStats != null)
            {
                homeStats.Hit(prefabInfo._attack);

                SFXManager.Instance.Play("Bullet");

                pooledObject?.DestroyObj();
            }
        }
    }
}