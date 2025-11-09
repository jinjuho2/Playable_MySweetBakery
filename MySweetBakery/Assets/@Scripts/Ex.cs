using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class Ex : MonoBehaviour // 원래는 BaseScene에 넣어야 하지만, 편의를 위해 
{
    private void Awake()
    {
        Managers.Init();

        UnityEngine.Object obj = GameObject.FindObjectOfType(typeof(EventSystem));
        if (obj == null)
            Managers.Resource.Instantiate("UI/EventSystem").name = "@EventSystem";

        Managers.UI.ShowUI<UI_MainScene>();

    }
}
