using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class BreadManager 
{
    private GameObject breadPrefab;
    private Transform breadSpawnPoint;
    public List<GameObject> breads = new List<GameObject>();
    public List<GameObject> InShowcaseBreads = new List<GameObject>();


    float forwardForce = 10f;
    float upwardForce = 2f;

    public void Init()
    {
        breadPrefab = Managers.Resource.Load<GameObject>("Prefabs/Bread");
        breadSpawnPoint = Managers.Data.GetPoint("BreadSpawnPoint");
    }

    public void Update()
    {
        Managers.Game._gameData.breadTimer += Time.deltaTime;
        if (Managers.Game._gameData.breadTimer >= Managers.Game._gameData.breadInterval)
        {
            Managers.Game._gameData.breadTimer = 0f;
            Produce();
        }
    }

    private void Produce()
    {
        if (breads.Count >= Managers.Game._gameData.maxBreadCount) return;

        GameObject bread = Managers.Pool.Pop(breadPrefab);
        bread.transform.position = breadSpawnPoint.position;

        Rigidbody rb = bread.GetComponent<Rigidbody>();
        rb.isKinematic = false;
        Vector3 force = breadSpawnPoint.forward * forwardForce + Vector3.up * upwardForce;
        rb.AddForce(force, ForceMode.Impulse);

        breads.Add(bread);
    }
}
