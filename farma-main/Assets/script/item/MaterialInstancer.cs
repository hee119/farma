using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MaterialInstancer : MonoBehaviour
{
    private Image _image ;
    private Color _color;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        _image = GetComponent<Image>();
        _image.material = Instantiate(_image.material);
        _color = _image.material.GetColor("_Color");
        ItemUnClicked();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ItemClicked()
    {
        float exposure = Mathf.Pow(2, 3);
        Color finalColor = new Color(
            _color.r * exposure,
            _color.g * exposure,
            _color.b * exposure,
            _color.a
        );
        
        _image.material.SetColor("_Color", finalColor);
    }
    
    public void ItemUnClicked()
    {
        float exposure = Mathf.Pow(2, -10);
        Color finalColor = new Color(
            _color.r * exposure,
            _color.g * exposure,
            _color.b * exposure,
            _color.a
        );
        
        _image.material.SetColor("_Color", finalColor);
    }
}
