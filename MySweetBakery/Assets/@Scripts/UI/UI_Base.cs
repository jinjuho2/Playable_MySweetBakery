using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class UI_Base : MonoBehaviour
{
    protected Dictionary<Type, UnityEngine.Object[]> _objects = new Dictionary<Type, UnityEngine.Object[]>();
    protected bool _init = false;

    public virtual bool Init()
    {
        if (_init)
            return false;

        _init = true;
        return true;
    }
    private void Start()
    {
        Init();

        
    }

    protected void Bind<T>(Type type) where T : UnityEngine.Object
    {
        string[] names = Enum.GetNames(type);
        UnityEngine.Object[] objects = new UnityEngine.Object[names.Length];
        _objects.Add(typeof(T), objects);

        for (int i = 0; i < names.Length; i++)
        {
            if (typeof(T) == typeof(GameObject))
                objects[i] = Util.FindChild(gameObject, names[i], true);
            else
                objects[i] = Util.FindChild<T>(gameObject, names[i], true);

            if (objects[i] == null)
                Debug.Log($"Failed to bind({names[i]})");
        }
    }

    protected void BindObject(Type type) { Bind<GameObject>(type); }
    protected void BindImage(Type type) { Bind<UnityEngine.UI.Image>(type); }
    protected void BindText(Type type) { Bind<TMP_Text>(type); }

    protected void BindSlider(Type type) { Bind<UnityEngine.UI.Slider>(type); }

    protected void BindInputField(Type type) { Bind<TMP_InputField>(type); }
    protected void BindButton(Type type) { Bind<UnityEngine.UI.Button>(type); }
    protected void BindToggle(Type type) { Bind<UnityEngine.UI.Toggle>(type); }


    protected T Get<T>(int idx) where T : UnityEngine.Object
    {
        UnityEngine.Object[] objects = null;
        if (_objects.TryGetValue(typeof(T), out objects) == false)
            return null;

        return objects[idx] as T;
    }

    protected GameObject GetObject(int idx) { return Get<GameObject>(idx); }
    protected TMP_Text GetText(int idx) { return Get<TMP_Text>(idx); }
    protected UnityEngine.UI.Button GetButton(int idx) { return Get<UnityEngine.UI.Button>(idx); }
    protected UnityEngine.UI.Image GetImage(int idx) { return Get<UnityEngine.UI.Image>(idx); }
    protected RawImage GetRawImage(int idx) { return Get<RawImage>(idx); }
    protected UnityEngine.UI.Toggle GetToggle(int idx) { return Get<UnityEngine.UI.Toggle>(idx); }
    protected UnityEngine.UI.Slider GetSlider(int idx) { return Get<UnityEngine.UI.Slider>(idx); }

    protected TMP_InputField GetInputField(int idx) { return Get<TMP_InputField>(idx); }

    

}
