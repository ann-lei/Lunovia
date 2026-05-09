using UnityEngine;

public class WeaponHolder : MonoBehaviour
{
    [Header("Weapon")]
    public GameObject weaponPrefab;

    [Header("Offset — tweak these in Play mode until it looks right")]
    public Vector3 positionOffset = new Vector3(0f, 0f, 0f);
    public Vector3 rotationOffset = new Vector3(0f, 0f, -90f);

    void Start()
    {
        if (weaponPrefab == null) return;

        Animator anim = GetComponentInChildren<Animator>();
        if (anim == null) { Debug.LogWarning("WeaponHolder: no Animator found."); return; }

        Transform hand = anim.GetBoneTransform(HumanBodyBones.RightHand);
        if (hand == null) { Debug.LogWarning("WeaponHolder: RightHand bone not found. Is the Avatar set to Humanoid?"); return; }

        GameObject weapon = Instantiate(weaponPrefab, hand);
        weapon.transform.localPosition = positionOffset;
        weapon.transform.localRotation = Quaternion.Euler(rotationOffset);
    }
}
