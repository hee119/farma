using UnityEngine;
using System.Collections;
public class MonsterWaveManager : MonoBehaviour
{
    public int maxMonsters;
    private int monsterCount;
    void Start()
    {
        StartCoroutine(MonsterWave());
    }

    IEnumerator MonsterWave()
    {
        while (true)
        {
            if (maxMonsters < monsterCount)
                break;
            ObjectPooling.Instance.a("Monster1");
            monsterCount++;
            yield return new WaitForSeconds(0.2f);
        }
    }
}
