using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    private float screenWidth = Screen.width;
    public static float speed = 8;
    void Start()
    {
        List<Color> colors = new List<Color> { Color.red, Color.green, Color.blue, Color.yellow };
        Color randomColor = colors[Random.Range(0, colors.Count)];
        GetComponent<Renderer>().material.color = randomColor;
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponentInChildren<Transform>().name.Contains("Obstacle"))
        {
            Destroy(other.gameObject);
            if (GetComponent<Renderer>().material.color != other.GetComponent<Renderer>().material.color)
            {
                StartCoroutine(gameEnd());
            }

        }
        if (other.GetComponentInChildren<Transform>().name.Contains("Coin"))
        {
            ObjectPool.Instance.ReturnToPool(other.GetComponent<CoinController>());
        }
    }
    IEnumerator gameEnd()
    {
        speed = 0;
        yield return new WaitForSeconds(2);
        speed = 8;
        SceneManager.LoadScene("SampleScene");
        
    }


    // Update is called once per frame
    void Update()
    {
        if (speed != 0)
        {
            if (Input.GetKeyDown(KeyCode.A) && transform.position.x > -1.5f)
                transform.position += Vector3.left;

            if (Input.GetKeyDown(KeyCode.D) && transform.position.x < 1.5f)
                transform.position += Vector3.right;

            for (int i = 0; i < Input.touchCount; i++)
            {
                if (Input.GetTouch(i).position.x < screenWidth / 2 &&
                    transform.position.x > -1.5f && Input.GetTouch(i).phase == TouchPhase.Ended)
                    transform.position += Vector3.left;

                if (Input.GetTouch(i).position.x > screenWidth / 2
                    && transform.position.x > -1.5f && Input.GetTouch(i).phase == TouchPhase.Ended)
                    transform.position += Vector3.right;
            }

        }
    }
}
