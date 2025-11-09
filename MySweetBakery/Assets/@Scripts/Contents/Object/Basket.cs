using System.Collections.Generic;
using UnityEngine;

public class Basket : MonoBehaviour
{
    // 플레이어가 가져갈 때 호출
    public GameObject TakeBread()
    {
        if (Managers.Bread.breads.Count == 0) return null;

        GameObject bread = Managers.Bread.breads[0];
        Managers.Bread.breads.RemoveAt(0);
        return bread;
    }
}
