using System.Collections.Generic;
using UnityEngine;

// Endless procedural platform generator. Spawns new platform sections ahead of
// the player and destroys old ones behind so the scene never fills up.
public class PlatformGenerator : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    public PlatformSection startSectionPrefab;
    public PlatformSection[] sectionPrefabs;

    [Header("Settings")]
    public int startSectionCount = 2;
    public float spawnAhead = 60f;
    public float removeBehind = 24f;
    public float startZ = -12f;

    float nextZ;
    int lastIndex = -1;
    readonly List<PlatformSection> active = new List<PlatformSection>();

    void Start()
    {
        nextZ = startZ;

        // Guaranteed-safe runway so the player always has ground under them.
        for (int i = 0; i < startSectionCount; i++)
        {
            if (startSectionPrefab != null) SpawnSection(startSectionPrefab);
        }

        FillAhead();
    }

    void Update()
    {
        FillAhead();
        RemoveBehind();
    }

    void FillAhead()
    {
        if (player == null) return;
        while (nextZ < player.position.z + spawnAhead)
        {
            SpawnSection(PickRandomPrefab());
        }
    }

    PlatformSection PickRandomPrefab()
    {
        if (sectionPrefabs == null || sectionPrefabs.Length == 0) return startSectionPrefab;

        int index = Random.Range(0, sectionPrefabs.Length);
        if (sectionPrefabs.Length > 1 && index == lastIndex)
        {
            index = (index + 1) % sectionPrefabs.Length;
        }
        lastIndex = index;
        return sectionPrefabs[index];
    }

    void SpawnSection(PlatformSection prefab)
    {
        if (prefab == null) return;
        PlatformSection section = Instantiate(prefab, new Vector3(0f, 0f, nextZ), Quaternion.identity, transform);
        active.Add(section);
        nextZ += section.length;
    }

    void RemoveBehind()
    {
        if (player == null) return;
        for (int i = active.Count - 1; i >= 0; i--)
        {
            PlatformSection section = active[i];
            if (section == null) { active.RemoveAt(i); continue; }

            if (section.transform.position.z + section.length < player.position.z - removeBehind)
            {
                Destroy(section.gameObject);
                active.RemoveAt(i);
            }
        }
    }
}
