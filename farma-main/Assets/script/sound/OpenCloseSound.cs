using UnityEngine;
public class OpenCloseSound : MonoBehaviour
{
    [Header("OpenSound")]
    public string openSoundKey;

    [Header("CloseSound")]
    public string closeSoundKey;

    private void OnEnable()
    {
        if(SFXManager.Instance != null)
            SFXManager.Instance.Play(openSoundKey);
    }

    private void OnDisable()
    {
        if (SFXManager.Instance != null)
            SFXManager.Instance.Play(closeSoundKey);
    }
}
