using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ItemSpawner : MonoBehaviour
{
    public static ItemSpawner Instance { get; private set; }

    [SerializeField] private Item diamondPrefab;
    [SerializeField] private Item emeraldPrefab;
    [SerializeField] private Item heartGemPrefab;
    [SerializeField] private Item starCoinPrefab;

    [SerializeField] private Player player;

    private float posX;
    private float posY;
    private float posZ;
    private Vector3 tmpPos;

    private void Awake()
    {
        Instance = this;
    }
    private void Start()
    {
        Managers.Pool.CreatePool(diamondPrefab, 10);
        Managers.Pool.CreatePool(emeraldPrefab, 10);
        Managers.Pool.CreatePool(heartGemPrefab, 10);
        Managers.Pool.CreatePool(starCoinPrefab, 10);

        InitSpawn();
    }
    public void InitSpawn()
    {
        for (int i = 0; i < 5; i++)
        {
            SpawnItem();
        }
    }
    public void ReSpawn()
    {
        Item[] items = FindObjectsOfType<Item>();
        foreach (Item item in items)
        {
            item.ReturnPool();
        }

        player.gameObject.SetActive(false);
        player.transform.position = Vector3.zero;
        player.gameObject.SetActive(true);

        for(int i = 0; i < 5; i++)
        {
            SpawnItem();
        }
    }
    public void SpawnItem()
    {
        int randNum = Random.Range(0, 100);
        if(randNum < 30)
        {
            Item item = Managers.Pool.GetFromPool(diamondPrefab);
            item.transform.position = RandPos();
        }
        else if (randNum < 60)
        {
            Item item = Managers.Pool.GetFromPool(emeraldPrefab);
            item.transform.position = RandPos();
        }
        else if (randNum < 85)
        {
            Item item = Managers.Pool.GetFromPool(heartGemPrefab);
            item.transform.position = RandPos();
        }
        else
        {
            Item item = Managers.Pool.GetFromPool(starCoinPrefab);
            item.transform.position = RandPos();
        }
    }
    private Vector3 RandPos()
    {
        while (true)
        {
            posX = Random.Range(-15, 15);
            posY = Random.Range(1, 4);
            posZ = Random.Range(-15, 15);
            tmpPos = new Vector3(posX, posY, posZ);
            if (Vector3.Distance(tmpPos, player.transform.position) > 2.0f) break;
        }
        return tmpPos;
    }
}
