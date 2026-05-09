using UnityEngine;

public class CharacterCameraFollow : MonoBehaviour
{
    public Transform target;
    public Vector3   offset = new Vector3(0f, 0.5f, -2f);

    void LateUpdate()
    {
        if (target == null) return;
        transform.position = target.position + offset;
        transform.LookAt(target.position + Vector3.up * 0.5f);
    }
}
