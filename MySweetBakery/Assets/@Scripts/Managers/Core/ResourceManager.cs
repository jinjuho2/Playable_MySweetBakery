using System.Collections.Generic;
using System;
using UnityEngine;
using Object = UnityEngine.Object;
//using UnityEngine.AddressableAssets;

public class ResourceManager
{
    Dictionary<string, UnityEngine.Object> _resources = new Dictionary<string, UnityEngine.Object>();
    public T Load<T>(string key) where T : Object
    {
        if (_resources.TryGetValue(key, out Object resource))
        {
            return resource as T;
        }

        T loadedResource = Resources.Load<T>(key);
        if (loadedResource != null)
        {
            _resources.Add(key, loadedResource); // 캐싱
            return loadedResource;
        }

        if (typeof(T) == typeof(Sprite))
        {
            key = key + ".sprite";
            if (_resources.TryGetValue(key, out Object temp))
            {
                return temp as T;
            }
        }

        return null;
    }
    public GameObject Instantiate(string key, Transform parent = null, bool pooling = false) 
    {
        GameObject prefab = Load<GameObject>($"{key}");
        if (prefab == null)
        {
            Debug.LogError($"Failed to load prefab : {key}");
            return null;
        }

        GameObject go = Object.Instantiate(prefab, parent);
        go.name = prefab.name;
        return go;
    }

    public void Destroy(GameObject go, float t)
    {
        if (go == null)
            return;



        Object.Destroy(go, t);
    }
}
