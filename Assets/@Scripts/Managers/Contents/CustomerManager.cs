using System.Collections.Generic;
using UnityEngine;

public class CustomerManager
{
    private GameObject customerPrefab;
    public Transform customerSpawnPoint;
    public List<Customer> customers = new List<Customer>();


    public void Init()
    {
        customerPrefab = Managers.Resource.Load<GameObject>("Prefabs/Customer");
        customerSpawnPoint = Managers.Data.GetPoint("CustomerSpawnPoint");
    }

    public void Update()
    {
        Managers.Game._gameData.spawnTimer += Time.deltaTime;
        if (Managers.Game._gameData.spawnTimer >= Managers.Game._gameData.spawnInterval)
        {
            Managers.Game._gameData.spawnTimer = 0f;
            Spawn();
        }
    }

    private void Spawn()
    {
        if (customers.Count >= Managers.Game._gameData.maxInSotreCustomers) return;

        GameObject go = Managers.Pool.Pop(customerPrefab);
        go.transform.position = customerSpawnPoint.position;

        Customer cust = go.GetComponent<Customer>();
        cust.Init();
        customers.Add(cust);
    }
}
