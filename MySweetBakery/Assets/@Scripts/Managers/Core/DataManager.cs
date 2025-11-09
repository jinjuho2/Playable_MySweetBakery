using Data;
using Newtonsoft.Json;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public interface ILoader<key, value>
{
    Dictionary<key, value> MakeDict();
}

public class DataManager
{
    public Dictionary<string, Transform> transforms = new();
    public Dictionary<string, GameObject> objects = new();


    public void Init()
    {
        GameObject parent = GameObject.Find("SpawnPoints");

        foreach (Transform tr in parent.transform)
        {
            if (!transforms.ContainsKey(tr.name) && tr.name.EndsWith("SpawnPoint"))
            {
                transforms.Add(tr.name, tr);
            }
        }

        GameObject showCase = GameObject.Find("ShowBasket");
        objects.Add("ShowBasket", showCase);
        GameObject pos = GameObject.Find("POS");
        objects.Add("POS", pos);


    }

    public Transform GetPoint(string name)
    {
        if (transforms.TryGetValue(name, out Transform tr))
            return tr;

        return null;
    }

    public GameObject GetObject(string name)
    {
        if (objects.TryGetValue(name, out GameObject obj))
            return obj;

        return null;
    }





    Loader LoadJson<Loader, Key, Value>(string path) where Loader : ILoader<Key, Value>
    {
        TextAsset textAsset = Resources.Load<TextAsset>(path);  // 임시 경로
        return JsonConvert.DeserializeObject<Loader>(textAsset.text);
    }
}