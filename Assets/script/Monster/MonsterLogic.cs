using UnityEngine;

public class MonsterRogic : MonoBehaviour
{
    GameObject target = null;   
    MonsterInfo monsterInfo = null;
    void Start()
    {
        target = GameObject.FindWithTag("Player");
        monsterInfo = GetComponent<MonsterInfo>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        transform.position = Vector3.MoveTowards(transform.position, target.transform.position, monsterInfo._speed * 0.5f * Time.deltaTime);
    }
}
