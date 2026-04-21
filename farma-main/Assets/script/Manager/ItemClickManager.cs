using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

public class ItemClickManager : MonoBehaviour
{
    MaterialInstancer _lastSelectedObject = null;
    public static ItemClickManager Instance = null;
    void Awake()
    {
            if(Instance == null)
            {
                Instance = this as ItemClickManager;

                DontDestroyOnLoad(gameObject);
            }   
            else if(Instance != this)
            {
                Destroy(gameObject);
            }
    }
    
    public void LastSelectedObjectUpdate(MaterialInstancer newSelectedObject)
    {
        if (_lastSelectedObject != null)
        {
            _lastSelectedObject.ItemUnClicked();
        }
        _lastSelectedObject = newSelectedObject;
        _lastSelectedObject.ItemClicked();
    }
}