using UnityEngine;

/// <summary>
/// Lớp nền trượt theo camera. factor = 1: đứng yên trên màn hình (rất xa),
/// factor = 0: đứng yên trong thế giới như vật thể bình thường.
/// </summary>
public class ParallaxLayer : MonoBehaviour
{
    public float factor = 0.5f;

    Vector3 start;
    Transform cam;

    void Start()
    {
        start = transform.position;
    }

    void LateUpdate()
    {
        if (cam == null)
        {
            if (Camera.main == null) return;
            cam = Camera.main.transform;
        }
        Vector3 p = start;
        p.x = start.x + cam.position.x * factor;
        transform.position = p;
    }
}
