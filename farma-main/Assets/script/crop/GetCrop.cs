using UnityEngine;
using UnityEngine.UI;

public class GetCrop : MonoBehaviour
{
    public Hatbar hatbar;
    public string cropId;
    public string seedId;
    private PooledObject pooledObject;

    void Awake()
    {
        hatbar = GameObject.FindGameObjectWithTag("hatbar").GetComponent<Hatbar>();
        pooledObject = GetComponent<PooledObject>();
    }
    public void GetCropUi()
    {
        ObjectPooling.Instance.a(cropId, new Vector3(transform.position.x, transform.position.y, transform.position.z));
    }
    
    public void GetSeedUi()
    {
        ObjectPooling.Instance.a(seedId, new Vector3(transform.position.x, transform.position.y, transform.position.z));
    }

    public void Init()
    {
        cropId = PlayerHatbar.Instance.curentItmeManager.cropId;
        seedId = PlayerHatbar.Instance.curentItmeManager.id;
    }
}
