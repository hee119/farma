using UnityEngine;
using System.Collections;
public class MonsterRogic : MonoBehaviour
{
    GameObject target = null;   
    MonsterInfo monsterInfo = null;

    [Header("거리 유지 변수")]
    Collider[] other = new Collider[200];
    void Start()
    {
        target = GameObject.FindWithTag("Player");
        monsterInfo = GetComponent<MonsterInfo>();
        StartCoroutine("MaintainDistance");
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        transform.position = Vector3.MoveTowards(transform.position, target.transform.position, monsterInfo._speed * 0.5f * Time.deltaTime);
    }

    IEnumerator MaintainDistance()
    {
        while (true)
        {
            other = Physics.OverlapSphere(transform.position, 1);
            foreach (var item in other)
            {
                if (item.gameObject == this.gameObject) continue;

                Vector3 nowDis = gameObject.transform.position - item.gameObject.transform.position;
                float dist = nowDis.magnitude;
                float minDist = 1;
                if (dist <= minDist)
                {
                    transform.position += nowDis.normalized * ((minDist - dist) * 0.5f);
                }
            }
            yield return new WaitForSeconds(0.1f);
        }
        }
    }
