using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CarGenerator : MonoBehaviour
{
    [SerializeField] private Car carPrefab;
    [SerializeField] private Player player;

    void Start()
    {
        InvokeRepeating("GenerateCar", 5f, Random.Range(5f, 20f));
    }
    private void GenerateCar()
    {
        if (!player.hasStartedGame)
            return;
         if (player == null)
        {
            CancelInvoke("GenerateCoin");
            return;
        } 
        Vector3 playerPosition = player.GetPosition();
        Vector3 carPosition = new Vector3(playerPosition.x + 10f, 1.5f, playerPosition.z);
        Instantiate(carPrefab, carPosition, Quaternion.identity);
    }
}
