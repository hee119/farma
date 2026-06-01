using System.Collections.Generic;
using UnityEngine;

public class SFXManager : MonoBehaviour
{
    public static SFXManager Instance;

    [Header("Pool Settings")]
    public AudioSource sfxPrefab;
    public int poolSize = 10;

    [Header("Volume")]
    [Range(0f, 1f)] public float masterVolume = 1f;
    [Range(0f, 1f)] public float sfxVolume = 1f;

    [Header("SFX Library (Inspector 등록)")]
    public List<SFXEntry> sfxList = new List<SFXEntry>();

    private Dictionary<string, AudioClip> sfxDict;
    private List<AudioSource> pool = new List<AudioSource>();

    void Awake()
    {
        
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

        LoadVolume();   // ⭐ 추가
        BuildDictionary();
        CreatePool();
    }

    void LoadVolume()
    {
        masterVolume = PlayerPrefs.GetInt("MasterVolume", 100) / 100f;
        sfxVolume = PlayerPrefs.GetInt("SFXVolume", 100) / 100f;
    }

    void BuildDictionary()
    {
        sfxDict = new Dictionary<string, AudioClip>();

        foreach (var sfx in sfxList)
        {
            if (sfx == null || sfx.clip == null) continue;

            if (!sfxDict.ContainsKey(sfx.key))
                sfxDict.Add(sfx.key, sfx.clip);
        }
    }

    void CreatePool()
    {
        for (int i = 0; i < poolSize; i++)
        {
            AudioSource source = Instantiate(sfxPrefab, transform);
            source.playOnAwake = false;
            pool.Add(source);
        }
    }

    AudioSource GetAvailableSource()
    {
        for (int i = 0; i < pool.Count; i++)
        {
            AudioSource src = pool[i];

            // 💣 핵심: destroyed 체크
            if (src == null)
            {
                pool.RemoveAt(i);
                i--;
                continue;
            }

            if (!src.isPlaying)
                return src;
        }

        AudioSource newSource = Instantiate(sfxPrefab, transform);
        newSource.playOnAwake = false;
        pool.Add(newSource);

        return newSource;
    }

    // 🎵 핵심 재생
    public void Play(string key, float volume = 1f)
    {
        if (!sfxDict.ContainsKey(key))
        {
            Debug.LogWarning($"SFX Key not found: {key}");
            return;
        }

        PlayClip(sfxDict[key], volume);
    }

    public void PlayClip(AudioClip clip, float volume = 1f)
    {
        if (clip == null) return;

        AudioSource src = GetAvailableSource();
        src.clip = clip;

        // ⭐ 핵심: Master + SFX 합산
        float finalVolume = volume * masterVolume * sfxVolume;

        src.volume = finalVolume;
        src.Play();
    }

    // 🔊 외부에서 실시간 업데이트 가능
    public void SetMasterVolume(float value)
    {
        masterVolume = Mathf.Clamp01(value);
    }

    public void SetSFXVolume(float value)
    {
        sfxVolume = Mathf.Clamp01(value);
    }
}

[System.Serializable]
public class SFXEntry
{
    public string key;
    public AudioClip clip;
}