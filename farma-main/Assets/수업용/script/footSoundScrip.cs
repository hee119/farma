using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "FootSoundData", menuName = "Sound/Foot Sound")]
public class FootSoundData : ScriptableObject
{
    [System.Serializable]
    public class FootSound
    {
        public string terrainLayerName;
        public List<AudioClip> footSound = new();
    }

    public List<FootSound> footSoundList = new();
}