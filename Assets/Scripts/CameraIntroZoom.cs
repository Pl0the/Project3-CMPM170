using System.Collections;
using UnityEngine;

public class CameraIntroZoom : MonoBehaviour
{
    public Transform player;
    public float startSize = 12f;
    public Vector2 startCenter = Vector2.zero;
    public float duration = 1.5f;

    Camera cam;
    CameraFollow follow;
    float endSize;

    void Awake()
    {
        cam = GetComponent<Camera>();
        follow = GetComponent<CameraFollow>();

        endSize = cam.orthographicSize;
        cam.orthographicSize = startSize;
        transform.position = new Vector3(startCenter.x, startCenter.y, transform.position.z);

        if (follow != null) follow.enabled = false;
    }

    public IEnumerator Play()
    {
        Vector3 fromPos = transform.position;
        float fromSize = cam.orthographicSize;
        float t = 0f;

        while (t < 1f)
        {
            t += Time.unscaledDeltaTime / duration;
            float k = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t));

            Vector3 toPos = new Vector3(player.position.x, player.position.y, fromPos.z);
            transform.position = Vector3.Lerp(fromPos, toPos, k);
            cam.orthographicSize = Mathf.Lerp(fromSize, endSize, k);
            yield return null;
        }

        if (follow != null) follow.enabled = true;
    }
}