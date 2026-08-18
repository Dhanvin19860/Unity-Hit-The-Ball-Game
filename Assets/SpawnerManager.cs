using UnityEngine;

public class SpawnerManager : MonoBehaviour
{
    public static SpawnerManager Instance;

    [SerializeField] GameObject redSphere;
    [SerializeField] GameObject greenSphere;
    [SerializeField] GameObject blueSphere;

    [SerializeField] int redStart = 15;
    [SerializeField] int greenStart = 10;
    [SerializeField] int blueStart = 5;

    [SerializeField] float minX = -10f;
    [SerializeField] float maxX = 10f;
    [SerializeField] float minZ = -10f;
    [SerializeField] float maxZ = 10f;

    [SerializeField] float spawnY = 1f;
    [SerializeField] float minDistance = 2f;
    [SerializeField] float spawnTime = 5f;

    int destroyedRed;
    int destroyedGreen;
    int destroyedBlue;
    int destroyedTotal;

    int totalDestroyedRed;
    int totalDestroyedGreen;
    int totalDestroyedBlue;

    int redCount;
    int greenCount;
    int blueCount;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        SpawnSpheres(redSphere, redStart);
        SpawnSpheres(greenSphere, greenStart);
        SpawnSpheres(blueSphere, blueStart);

        redCount = redStart;
        greenCount = greenStart;
        blueCount = blueStart;

        InvokeRepeating("SpawnRandomSphere", spawnTime, spawnTime);
    }

    void SpawnSpheres(GameObject sphere, int amount)
    {
        for (int i = 0; i < amount; i++)
        {
            SpawnSphere(sphere);
        }
    }

    void SpawnSphere(GameObject sphere)
    {
        Vector3 position;

        do
        {
            position = new Vector3(
                Random.Range(minX, maxX),
                spawnY,
                Random.Range(minZ, maxZ)
            );
        }
        while (!PositionIsFree(position));

        Instantiate(sphere, position, Quaternion.identity);
    }

    bool PositionIsFree(Vector3 position)
    {
        GameObject[] spheres = GameObject.FindGameObjectsWithTag("Sphere");

        foreach (GameObject sphere in spheres)
        {
            if (sphere != null)
            {
                if (Vector3.Distance(position, sphere.transform.position) < minDistance)
                {
                    return false;
                }
            }
        }

        return true;
    }

    public void SphereDestroyed(string color)
    {
        destroyedTotal++;

        if (color == "Red")
        {
            destroyedRed++;
            totalDestroyedRed++;
            redCount--;
        }
        else if (color == "Green")
        {
            destroyedGreen++;
            totalDestroyedGreen++;
            greenCount--;
        }
        else if (color == "Blue")
        {
            destroyedBlue++;
            totalDestroyedBlue++;
            blueCount--;
        }

        if (destroyedTotal == 10)
        {
            SpawnBatch();
        }
    }

    void SpawnBatch()
    {
        SpawnSpheres(redSphere, destroyedRed);
        SpawnSpheres(greenSphere, destroyedGreen);
        SpawnSpheres(blueSphere, destroyedBlue);

        redCount += destroyedRed;
        greenCount += destroyedGreen;
        blueCount += destroyedBlue;

        destroyedRed = 0;
        destroyedGreen = 0;
        destroyedBlue = 0;
        destroyedTotal = 0;
    }

    void SpawnRandomSphere()
    {
        int color = Random.Range(0, 3);

        if (color == 0)
        {
            SpawnSphere(redSphere);
            redCount++;
        }
        else if (color == 1)
        {
            SpawnSphere(greenSphere);
            greenCount++;
        }
        else
        {
            SpawnSphere(blueSphere);
            blueCount++;
        }
    }

    public int GetRedCount()
    {
        return redCount;
    }

    public int GetGreenCount()
    {
        return greenCount;
    }

    public int GetBlueCount()
    {
        return blueCount;
    }

    public int GetDestroyedRed()
    {
        return totalDestroyedRed;
    }

    public int GetDestroyedGreen()
    { 
        return totalDestroyedGreen;
    }

    public int GetDestroyedBlue()
    {
        return totalDestroyedBlue;
    }
}