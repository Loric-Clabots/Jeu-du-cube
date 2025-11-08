using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Scripting.APIUpdating;

public class ObstacleController : MonoBehaviour
{
    public int moveSpeed = 8;

    private static Color[] Palette = new Color[]
    {
        Color.red, Color.green, Color.blue, Color.yellow, Color.cyan
    };
    // Start is called before the first frame update
    void Start()
    {
        Color playerColor = GameObject.FindWithTag("Player").GetComponent<Renderer>().material.color;
        int goodIndex = Random.Range(0, transform.childCount);
        transform.GetChild(goodIndex).GetComponent<Renderer>().material.color = playerColor;
        for (int i = 0; i < 4; i++)
        {
            if (i == goodIndex) continue;
            {
                Color rndmColor = Palette[Random.Range(0, Palette.Length)];
                transform.GetChild(i).GetComponent<Renderer>().material.color = rndmColor;
            }
        }
    }
    
    // Update is called once per frame
    void Update()
    {
        transform.position = Vector3.MoveTowards(
            transform.position,
            transform.position - Vector3.forward,
            Mathf.Round(PlayerController.speed) * Time.deltaTime
        );
        if (transform.position.z < -49f)
        {
            if (transform.childCount>= 0)
            {
                Destroy(gameObject);
            }
        }
    }
}
