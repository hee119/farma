using UnityEngine;
using System.Collections.Generic;
public class FootSoundManager : MonoBehaviour
{
    public static FootSoundManager Instance;

    [Header("Foot Sound Data")]
    public FootSoundData footSoundData;
    private Dictionary<string, List<AudioClip>> footSoundDictionary = new();

    public string currentLayer;

    private void Awake()
    {
        // ΩÃ±€≈Ê
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

        footSoundDictionary.Clear();

        for (int i = 0; i < footSoundData.footSoundList.Count; i++)
        {
            var data = footSoundData.footSoundList[i];

            footSoundDictionary[data.terrainLayerName] = data.footSound;
        }
    }

    public void soundPlay(AudioSource audioSource , string layer_name, float soundVolum)
    {
        int randSound = Random.Range(0, 5);
        audioSource.PlayOneShot(footSoundDictionary[layer_name][randSound], soundVolum);
    }
}