using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BuildingGenerator : MonoBehaviour
{
    private const float PLAYER_DISTANCE_SPAWN_BUILDING = 100f;
    [SerializeField] private Transform startPoint;
    [SerializeField] private List<Transform> buildPrefabList;
    [SerializeField] private Player player;
    [SerializeField] private float parallaxSpeed = 0.5f;

    private Vector3 lastEndPosition;
    void Awake()
    {
        lastEndPosition = startPoint.position;

        int startSpawnBuilding = 3;
        for (int i = 0; i < startSpawnBuilding; i++)
        {
            SpawnBuilding();
        }
    }


    void Update()
    {
        if (player == null) return;
        if (!player.hasStartedGame) return;

        if (Vector3.Distance(player.GetPosition(), lastEndPosition) < PLAYER_DISTANCE_SPAWN_BUILDING)
        {
            SpawnBuilding();
        }
        foreach (Transform building in buildPrefabList)
        {
            building.position += Vector3.left * parallaxSpeed * Time.deltaTime;
        }

    }
    private void SpawnBuilding()
    {
        Transform chosenBuilding = buildPrefabList[Random.Range(0, buildPrefabList.Count)];
        Transform lastBuildingTransform = SpawnBuildingTransform(chosenBuilding, lastEndPosition);
        lastEndPosition = lastBuildingTransform.Find("EndPoint").position;
    }

    private Transform SpawnBuildingTransform(Transform buildingPrefab, Vector3 spawnPosition)
    {
        Transform buildingTransform = Instantiate(buildingPrefab, spawnPosition, Quaternion.identity);
        buildPrefabList.Add(buildingTransform);

        return buildingTransform;
    }
}
