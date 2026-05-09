using UnityEngine;

public class MinimapCamera : MonoBehaviour
{
    public float height     = 40f;
    public float zoomSize   = 60f;

    Transform _player;
    Camera    _cam;

    void Start()
    {
        _cam = GetComponent<Camera>();
        _cam.orthographic     = true;
        _cam.orthographicSize = zoomSize;
        _cam.farClipPlane     = height + 100f;

        var p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) _player = p.transform;
    }

    void LateUpdate()
    {
        if (_player == null) return;
        transform.position = new Vector3(_player.position.x, _player.position.y + height, _player.position.z);
        transform.rotation = Quaternion.Euler(90f, 0f, 0f);
    }
}
