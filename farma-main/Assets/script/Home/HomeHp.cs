using UnityEngine;

public class HomeHp : MonoBehaviour
{
    public HomeStats homeStats;

    public void Awake()
    {
        homeStats = GetComponent<HomeStats>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(homeStats.HpRegen());
    }
}
