using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Money : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.layer == LayerMask.NameToLayer("Player"))
        {
            Managers.Money.Add(1); // 돈 1 증가
            Managers.Pool.Push(this.gameObject);

        }
    }
}
