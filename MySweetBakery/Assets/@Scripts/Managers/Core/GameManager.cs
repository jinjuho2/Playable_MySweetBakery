using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;


public class GameData
{
    public float breadTimer = 0f;
    public float breadInterval = 1f;

    public float spawnTimer = 0f;
    public float spawnInterval = 5f;

    public int money = 0; // 현재 돈
    public int breadPrice = 5; // 빵 한개당 가격

    public int maxBreadCount = 10; // 최대 빵 생산 개수

    public int maxInShowcaseBreads = 12; //쇼케이스 최대 빵 수용량

    public int maxInSotreCustomers = 3; //가게 최대 손님 수용량\

    public bool buyTable = false;



}

public class GameManager
{
    public GameData _gameData = new GameData();

    public List<Customer> customers = new List<Customer>();

    public Action<int> OnMoneyChanged; // 돈 변경 이벤트


    public void Init()
    {
        _gameData.money = 30; // 시작 돈


        Managers.Bread.Init();
        Managers.Customer.Init();
        Managers.Purchase.Init();
        Managers.Money.Init();
        Managers.Queue.Init();
        Managers.Payment.Init();

    }

    public void Update()
    {
        Managers.Bread.Update();
        Managers.Customer.Update();

        //디버그용
        if (Input.GetKeyDown(KeyCode.T))
        {
            Managers.Purchase.TryBuyTable();
        }
    }





}
