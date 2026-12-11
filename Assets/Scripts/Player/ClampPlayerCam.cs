using UnityEngine;

public class ClampPlayerCam : MonoBehaviour
{
    [SerializeField] private float padding;   
    private Camera _camera;

    private void Awake()
    {
        _camera = Camera.main;
    }


    private void LateUpdate()
    {
        Vector3 max = _camera.ViewportToWorldPoint(new Vector3(1f, 1f));
        Vector3 min = _camera.ViewportToWorldPoint(new Vector3(0f, 0f));
        
        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x, min.x + padding, max.x - padding);
        pos.y = Mathf.Clamp(pos.y, min.y + padding, max.y - padding);
        transform.position = pos;
    }
}
