using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RainManager : MonoBehaviour
{
    //public GameObject rainPrefab; // Reference to the rain prefab
    public float rainAreaWidth = 50f; // Width of the rain area
    public float rainAreaHeight = 10f; // Height from where raindrops spawn
    public float fallSpeed = 5f; // Speed of falling rain
    public float spawnInterval = 0.1f; // Time between spawning new raindrops

    [Range(0, 10)]
    public float rainDensity = 6f; // Density of the rain (number of drops per interval)

    [Range(0, 90)]
    public float fallAngle = 0f; // Angle of the falling rain in degrees
    private bool isRaining = false; // State of the rain
    private Coroutine rainCoroutine; // Reference to the rain coroutine
    private Camera mainCamera; // Reference to the main camera

    void Start()
    {
        // Get the main camera
        mainCamera = Camera.main;
        // Start the rain initially if needed
        //StartRain();
    }

    public void StartRain()
    {
        if (!isRaining)
        {
            isRaining = true;
            rainCoroutine = StartCoroutine(SpawnRainDrops());
        }
    }

    public void StopRain()
    {
        if (isRaining)
        {
            isRaining = false;
            StopCoroutine(rainCoroutine);
        }
    }

    private IEnumerator SpawnRainDrops()
    {
        while (isRaining) // Continue while it is raining
        {
            // Spawn a number of raindrops based on density
            for (int i = 0; i < rainDensity; i++)
            {
                CreateRainDrop();
            }
            yield return new WaitForSeconds(spawnInterval); // Wait before spawning the next batch of raindrops
        }
    }

    void CreateRainDrop()
    {
        // Instantiate rain prefab
        RainDrop rainDrop = SpawnManager.Instance.RainSpawn.Spawn(Const.RAINDROP, transform.position, Quaternion.identity) as RainDrop;

        // Random x position within the specified width relative to the camera
        float xPosition = Random.Range(-rainAreaWidth / 2, rainAreaWidth / 2) + mainCamera.transform.position.x;

        // Random y position above the visible area
        float yPosition = Random.Range(rainAreaHeight / 2, rainAreaHeight) + mainCamera.transform.position.y;
        rainDrop.transform.position = new Vector3(xPosition, yPosition, 0);

        // Set the rain drop's speed and angle
        rainDrop.SetFallSpeed(fallSpeed, fallAngle);
    }
}
