using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UI_MainScene : UI_Base
{
    enum GameObjects
    {
        Text,
    }

    private TextMeshProUGUI _scoreText;

    public override bool Init()
    {
        if (!base.Init())
            return false;

        BindObject(typeof(GameObjects));

        _scoreText = GetObject((int)GameObjects.Text).GetComponent<TextMeshProUGUI>();

        _scoreText.text = $"Score: {Managers.Game._gameData.money} ";

        // 이벤트 구독
        Managers.Game.OnMoneyChanged += UpdateMoneyUI;

        // 초기화
        UpdateMoneyUI(Managers.Game._gameData.money);


        return true;
    }

    private void OnDestroy()
    {
        // 이벤트 해제 (메모리 누수 방지)
        Managers.Game.OnMoneyChanged -= UpdateMoneyUI;
    }

    private void UpdateMoneyUI(int newMoney)
    {
        _scoreText.text = $"Score: {newMoney}";
    }
}
