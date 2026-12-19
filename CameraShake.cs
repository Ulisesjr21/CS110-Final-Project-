using UnityEngine;

// Add screen shake with CameraShake.Shake(0.3f)
public class CameraShake : MonoBehaviour
{
    static CameraShake instance;
    float amount;
    Vector3 basePos;

    void Awake()
    {
        instance = this;
        basePos = transform.position;
    }

    public static void Shake(float a)
    {
        if (instance != null) instance.amount = Mathf.Max(instance.amount, a);
    }

    void LateUpdate()
    {
        amount = Mathf.Lerp(amount, 0f, Time.deltaTime * 8f);
        if (amount < 0.002f) amount = 0f;
        transform.position = basePos + (Vector3)(Random.insideUnitCircle * amount);
    }
}
