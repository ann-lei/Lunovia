using UnityEngine;

public class TreeColliders : MonoBehaviour
{
    public float trunkRadius = 0.4f;
    public float trunkHeight = 5f;

    void Awake()
    {
        Terrain terrain = GetComponent<Terrain>();
        if (terrain == null) { Debug.LogError("TreeColliders: attach to the Terrain object."); return; }

        TerrainData data       = terrain.terrainData;
        Vector3     terrainPos = terrain.transform.position;
        Vector3     terrainSize = data.size;

        GameObject parent = new GameObject("_TreeColliders");
        int count = 0;

        foreach (TreeInstance tree in data.treeInstances)
        {
            float worldX = terrainPos.x + tree.position.x * terrainSize.x;
            float worldZ = terrainPos.z + tree.position.z * terrainSize.z;
            float worldY = terrain.SampleHeight(new Vector3(worldX, 0, worldZ)) + terrainPos.y;

            GameObject go = new GameObject("TC");
            go.transform.parent   = parent.transform;
            go.transform.position = new Vector3(worldX, worldY, worldZ);

            CapsuleCollider cap = go.AddComponent<CapsuleCollider>();
            cap.radius = trunkRadius * tree.widthScale;
            cap.height = trunkHeight * tree.heightScale;
            cap.center = new Vector3(0, cap.height * 0.5f, 0);
            count++;
        }

        Physics.SyncTransforms();
        Debug.Log($"TreeColliders: spawned {count} trunk colliders.");
    }
}
