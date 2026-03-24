using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
public class PostEffectController : MonoBehaviour
{
    private Volume volume;
    private Vignette vignette;
    private DepthOfField depthOfField;
    private bool Is_On_Corutine = false;

    [SerializeField] private float effect_speed;
    void Start()
    {
        volume = GetComponent<Volume>();
        volume.profile.TryGet(out vignette);
        volume.profile.TryGet(out depthOfField);
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.H) && Is_On_Corutine == false)
        {
            Debug.Log("StartHit");
            StartCoroutine(Hit());
        }
    }

    IEnumerator Hit()
    {
        vignette.intensity.value = 0;
        vignette.smoothness.value = 0;
        depthOfField.focalLength.value = 0;
        Is_On_Corutine = true;
        Color col = new Color(0, 0, 0, 0);

        while (true)
        {
            if (vignette.color.value.a < 1)
            {
                col.a += Time.deltaTime;
                vignette.color.value = col;                
            }
            if (depthOfField.focalLength.value < 300)
            depthOfField.focalLength.value += Time.deltaTime * effect_speed;

            if (vignette.intensity.value <= 0.75)
                vignette.intensity.value += Time.deltaTime * 0.5f;

            if (vignette.smoothness.value <= 0.6)
                vignette.smoothness.value += effect_speed * 0.5f;

            if (vignette.intensity.value >= 0.75 && vignette.smoothness.value >= 0.6)
                break;

            yield return null;
        }
        Is_On_Corutine = false;
    }
}
