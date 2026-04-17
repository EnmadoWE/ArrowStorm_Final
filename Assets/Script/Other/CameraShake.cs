using System.Collections;
using UnityEngine;

public class CameraShake : MonoBehaviour
{
    public static CameraShake Instance;

    private Vector3 originalPos; // เก็บตำแหน่งศูนย์กลางของกล้อง
    private Coroutine shakeCoroutine;

    private void Awake()
    {
        Instance = this;
        originalPos = transform.localPosition; // จำตำแหน่งตั้งแต่เริ่มเกม
    }

    public void Shake(float duration, float magnitude)
    {
        // ถ้ากำลังสั่นอยู่แล้วโดนยิงซ้ำ ให้หยุดสั่นอันเก่าแล้วเริ่มใหม่
        if (shakeCoroutine != null) StopCoroutine(shakeCoroutine);
        shakeCoroutine = StartCoroutine(ShakeRoutine(duration, magnitude));
    }

    IEnumerator ShakeRoutine(float duration, float magnitude)
    {
        float elapsed = 0.0f;

        while (elapsed < duration)
        {
            float x = Random.Range(-1f, 1f) * magnitude;
            float y = Random.Range(-1f, 1f) * magnitude;

            // สั่นโดยอิงจากตำแหน่งศูนย์กลางเดิมเสมอ (กันกล้องเบี้ยว)
            transform.localPosition = new Vector3(originalPos.x + x, originalPos.y + y, originalPos.z);

            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }

        transform.localPosition = originalPos; // คืนตำแหน่งเดิมเป๊ะๆ
    }
}