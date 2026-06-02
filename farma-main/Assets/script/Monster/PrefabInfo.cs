using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class PrefabInfo : MonoBehaviour
{
    public string _id;
    private string _name;
    public int _attack;
    public float _hp;
    public float _speed;
    public string _type;
    public int _price;
    public string _tileId;
    public float _durability;
    public string _cropId;
    private Image _image;
    private SpriteRenderer spriteRenderer;
    private Sprite defaultImageSprite;
    private Sprite defaultRendererSprite;
    
    private void Awake()
    {
        _image = GetComponent<Image>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        
        if (_image != null)
            defaultImageSprite = _image.sprite;

        if (spriteRenderer != null)
            defaultRendererSprite = spriteRenderer.sprite;
        
        SetInfo();
    }
    
    public void SetInfo()
    {
        if (GameManager.Instance.AllStats.ContainsKey(_id))
        {
            _name = GameManager.Instance.AllStats[_id].name;
            _attack = GameManager.Instance.AllStats[_id].attack;
            _hp = GameManager.Instance.AllStats[_id].hp;
            _speed = GameManager.Instance.AllStats[_id].speed;
            _type = GameManager.Instance.AllStats[_id].type;
            _price = GameManager.Instance.AllStats[_id].price;
            _tileId = GameManager.Instance.AllStats[_id].tileId;
            _durability = GameManager.Instance.AllStats[_id].durability;
            _cropId = GameManager.Instance.AllStats[_id].cropId;
        }

        if (_image != null)
        {
            _image.sprite = defaultImageSprite;
        }

        if (spriteRenderer != null)
        {
            spriteRenderer.sprite = defaultRendererSprite;
        }
    }
}