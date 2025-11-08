using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectPool : MonoBehaviour
{
    // Start is called before the first frame update
    public static ObjectPool Instance { get; set; }
    public CoinController Coin;
    private Queue<CoinController> Items = new();
    private void Awake()
    {
        Instance = this;
    }
    public CoinController Get()
    {
        if (Items.Count == 0)
        {
            var c = Instantiate(Coin);
            c.gameObject.SetActive(false);
            Items.Enqueue(c);
        }
        return Items.Dequeue();
    }
    public void ReturnToPool(CoinController obj)
    {
        obj.gameObject.SetActive(false);
        Items.Enqueue(obj);
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
