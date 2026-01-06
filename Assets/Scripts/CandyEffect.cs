using System.Collections;
using UnityEngine;

public class CandyEffect: MonoBehaviour
{
    [Header("Effect Settings")]
    public float popDuration = 0.3f;
    public AnimationCurve popCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    public Vector3 targetScale;

    private void Awake()
    {
        targetScale = transform.localScale;
    }

    public void PlaySpawnEffect()
    {
        StartCoroutine(PopRoutine());
    }

    private IEnumerator PopRoutine()
    {
        float timer = 0f;
        transform.localScale = Vector3.zero;

        while (timer<popDuration)
        {
            timer += Time.deltaTime;
            float t=timer / popDuration;

            float scaleMultiplier = Mathf.Sin(t*Mathf.PI*0.5f);
            yield return null;
        }

        transform.localScale = targetScale;
    }
}
