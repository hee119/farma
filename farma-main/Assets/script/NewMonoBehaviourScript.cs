using UnityEngine;

public class PositionTracker : MonoBehaviour
{
    private Vector3 lastPosition;
    public float threshold = 1f; // 이 거리 이상 순간이동하면 로그 출력

    void Awake()
    {
        lastPosition = transform.position;
    }

    void LateUpdate()
    {
        if (Vector3.Distance(transform.position, lastPosition) > threshold)
        {
            Debug.Log(
                $"Frame:{Time.frameCount} " +
                $"Pos:{transform.position} " +
                $"Vel:{GetComponent<Rigidbody>().linearVelocity}"
            );
            Debug.LogError($"위치 변경 감지! {lastPosition} → {transform.position}\n{StackTraceUtility.ExtractStackTrace()}");
        }
        lastPosition = transform.position;
    }
}