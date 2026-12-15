using UnityEngine;

/// <summary>Camera bám theo người chơi theo chiều ngang, giới hạn trong màn chơi.</summary>
public class CameraFollow : MonoBehaviour
{
    public float minX = -16f;
    public float maxX = 16f;
    public float smooth = 8f;

    void LateUpdate()
    {
        PlayerController p = PlayerController.Instance;
        if (p == null) return;

        Vector3 pos = transform.position;
        float target = Mathf.Clamp(p.transform.position.x, minX, maxX);
        pos.x = Mathf.Lerp(pos.x, target, smooth * Time.deltaTime);
        transform.position = pos;
    }
}
