using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObstacleSpawn : MonoBehaviour
{
    public GameObject obstacle;
    private bool spawning = true;
    private readonly float[] lanes = { -1.5f, -0.5f, 0.5f, 1.5f };
    public float coinZOffset = 5f; // distance entre l'obstacle et la piece

    void Start()
    {
        StartCoroutine(SpawnItems());
    }
    IEnumerator SpawnItems()
    {
        yield return null;
        while (true)
        {
            if (spawning)// si onfait spawn un obstacle
            {
                Instantiate(obstacle);

            }
            else// si on fait spawn un coin
            {
                float x = lanes[Random.Range(0, lanes.Length)];
                var coin = ObjectPool.Instance.Get();
                var p = coin.transform.position;

                p.x = x;
                p.z = transform.position.z + coinZOffset;

                coin.transform.position = p;
                coin.gameObject.SetActive(true);
            }
            spawning = !spawning;
            yield return new WaitForSeconds(7f / PlayerController.speed);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
