using UnityEngine;

public class PurchaseManager
{
    private GameObject tablePrefab;
    public Transform tableSpawnPoint;


    public void Init()
    {
        tablePrefab = Managers.Resource.Load<GameObject>("Prefabs/Table");
        tableSpawnPoint = Managers.Data.GetPoint("TableSpawnPoint");
    }

    public void TryBuyTable()
    {
        if (Managers.Game._gameData.money >= 30 && !Managers.Game._gameData.buyTable)
        {
            Managers.Money.Add(-30);
            Managers.Game._gameData.buyTable = true;

            GameObject tb = Managers.Pool.Pop(tablePrefab);
            tb.transform.position = tableSpawnPoint.position;
        }
    }
}
