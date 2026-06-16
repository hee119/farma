using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

public class HoldButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public UnityEvent onHold;

    [SerializeField] private float firstDelay = 0.3f;
    [SerializeField] private float repeatDelay = 0.05f;

    private Coroutine holdCoroutine;

    public void OnPointerDown(PointerEventData eventData)
    {
        holdCoroutine = StartCoroutine(HoldRoutine());
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (holdCoroutine != null)
        {
            StopCoroutine(holdCoroutine);
            holdCoroutine = null;
        }
    }

    IEnumerator HoldRoutine()
    {
        onHold?.Invoke();

        yield return new WaitForSecondsRealtime(firstDelay);

        while (true)
        {
            onHold?.Invoke();
            yield return new WaitForSecondsRealtime(repeatDelay);
        }
    }
}