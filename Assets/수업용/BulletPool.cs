using UnityEngine;
using UnityEngine.Pool;

public class BulletPool : MonoBehaviour
{
    [Header("총알 프리팹")]
    public GameObject bulletPrefab;

    public IObjectPool<GameObject> pool { get; private set; }

    private void Awake()
    {
        pool = new ObjectPool<GameObject>(
            createFunc: () => Instantiate(bulletPrefab),    // 새로 생성할때
            actionOnGet: (obj) => obj.SetActive(true),      // 풀에서 가져올때
            actionOnRelease: (obj) => obj.SetActive(false), // 풀에 반납할때
            actionOnDestroy: (obj) => Destroy(obj),         // 삭제할때
            collectionCheck: true,                          // 중복반납 체크
            defaultCapacity: 2,                             // 처음에 몇개 미리 생성할지
            maxSize: 10                                     // 최대 몇개 생성 가능한지
            );
    }
}
