using System;
using UnityEngine;

public class MoneyManager
{
    private GameObject moneyPrefab;

    public Action<int> OnMoneyChanged;


    public void Init()
    {
        moneyPrefab = Managers.Resource.Load<GameObject>("Prefabs/Money");
    }

    public void Add(int amount)
    {
        Managers.Game._gameData.money += amount;
        OnMoneyChanged?.Invoke(Managers.Game._gameData.money);
    }

    public void Spawn(Customer cust)
    {
        for (int i = 0; i < Managers.Game._gameData.breadPrice; i++)
        {
            GameObject go = Managers.Pool.Pop(moneyPrefab);
            go.transform.position = cust.transform.position + Vector3.left * 1.5f;
        }
    }
}
