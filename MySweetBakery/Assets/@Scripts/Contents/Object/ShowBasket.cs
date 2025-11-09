using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShowBasket : MonoBehaviour
{
    [SerializeField] private GameObject body; //쇼케이스 몸통
    [SerializeField] private Transform[] slots; // 쇼케이스 칸 위치들
    
    private int maxCapacity = 30; // 최대 수용량


    private void Start()
    {
        slots = new Transform[body.transform.childCount];

            for (int i = 0; i < body.transform.childCount; i++)
            {
                slots[i] = body.transform.GetChild(i);
            }

    }
    public bool PlaceBread(GameObject bread)
    {
        if(maxCapacity <= Managers.Bread.InShowcaseBreads.Count)
        {
            Debug.Log("쇼케이스가 가득 찼습니다.");
            return false;
        }

        // 슬롯 순서대로 배치 (라운드 로빈 방식)
        int slotIndex = Managers.Bread.InShowcaseBreads.Count % slots.Length;   // 0 → 1 → 2 → …
        int layerIndex = Managers.Bread.InShowcaseBreads.Count / slots.Length;  // 층 (0층, 1층, 2층…)

        Transform slot = slots[slotIndex];

        // 층수에 따른 Y 오프셋 적용
        Vector3 offset = new Vector3(0f, 0.2f * layerIndex, 0f);

        bread.transform.SetParent(slot);
        bread.transform.localPosition = offset;
        bread.transform.localRotation = Quaternion.identity;

        if (bread.TryGetComponent(out Rigidbody rb))
            rb.isKinematic = true;

        return true;
    }

    public GameObject TakeBread()
    {
        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i].childCount > 0)
            {
                Transform bread = slots[i].GetChild(0);
                bread.SetParent(null);
                return bread.gameObject;
            }
        }
        return null;
    }
}
