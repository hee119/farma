using UnityEngine;
using UnityEngine.UI;

public class GetCrop : MonoBehaviour
{
    public Hatbar hatbar;
    public GameObject itemUi;
    private PooledObject pooledObject;

    void Awake()
    {
        hatbar = GameObject.FindGameObjectWithTag("hatbar").GetComponent<Hatbar>();
        pooledObject = GetComponent<PooledObject>();
    }
    public void GetCropUi()
    {
            Debug.Log(itemUi);
            Debug.Log(hatbar);
            hatbar.CheckEmpty(itemUi);
            Image childImage = itemUi.GetComponentInChildren<Image>();
            childImage.enabled = true;
            Debug.Log(gameObject.name);
            pooledObject.DestroyObj();
    }
}
