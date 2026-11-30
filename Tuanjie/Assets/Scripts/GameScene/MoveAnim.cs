using UnityEngine;
using System.Collections;

public class MoveAnim : MonoBehaviour
{
    public GameObject Counter;
    public GameObject Lift;
    public Vector3 counterTarget;
    public Vector3 liftTarget;
    public float duration;
    public static bool animDone;

    void Start()
    {
        animDone = false;
        StartCoroutine(MoveOverTime());
    }

    IEnumerator MoveOverTime()
    {
        Vector3 counterStart = Counter.transform.position;
        Vector3 liftStart = Lift.transform.position;
        float t = 0;

        while (t < 1)
        {
            t += Time.deltaTime / duration;
            Counter.transform.position = Vector3.Lerp(counterStart, counterTarget, t);
            Lift.transform.position = Vector3.Lerp(liftStart, liftTarget, t);
            yield return null;
        }
        Debug.Log("anim finished");
        animDone = true;
    }
}
