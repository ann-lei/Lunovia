using UnityEngine;

public class EnemyModelRandomizer : MonoBehaviour
{
    public GameObject[] wolfModels;

    void Awake()
    {
        if (wolfModels == null || wolfModels.Length == 0) return;

        GameObject model = wolfModels[Random.Range(0, wolfModels.Length)];
        Instantiate(model, transform);
    }
}
