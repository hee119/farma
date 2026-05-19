using UnityEngine;
using System.Collections.Generic;
using NUnit.Framework;

public class TileImageManager : MonoBehaviour
{
    public static TileImageManager Instance;
    public List<ImageData> imageData;
    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(this);
        }
        else
            Destroy(gameObject);
    }
}


[System.Serializable]
public class ImageData
{
    public string id;
    public List<Sprite> sprite;
}