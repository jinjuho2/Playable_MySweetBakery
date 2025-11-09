using System;
using System.Collections.Generic;
using UnityEngine;

public class UIManager
{
    private Dictionary<Type, UI_Base> _uiDic = new Dictionary<Type, UI_Base>();

    private string GetUIPath(Type type)
    {
        return $"UI/{type.Name}";
    }

    // UI 생성 & 반환
    public T ShowUI<T>() where T : UI_Base
    {
        Type type = typeof(T);

        if (_uiDic.ContainsKey(type))
            return _uiDic[type] as T;

        string path = GetUIPath(type);
        GameObject go = Managers.Resource.Instantiate(path);
        T ui = go.GetComponent<T>();
        _uiDic.Add(type, ui);

        return ui;
    }

    // UI 닫기
    public void CloseUI<T>() where T : UI_Base
    {
        Type type = typeof(T);

        if (_uiDic.TryGetValue(type, out UI_Base ui))
        {
            GameObject.Destroy(ui.gameObject);
            _uiDic.Remove(type);
        }
    }

    // UI 가져오기
    public T GetUI<T>() where T : UI_Base
    {
        Type type = typeof(T);
        if (_uiDic.TryGetValue(type, out UI_Base ui))
            return ui as T;
        return null;
    }
}
