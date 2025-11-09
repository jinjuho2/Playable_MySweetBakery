using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Table : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Player") && !Managers.Game._gameData.buyTable)
        {
            Managers.Purchase.TryBuyTable();
            GameObject canvas = GameObject.Find("Canvas");
            canvas.SetActive(false);
        }

        if(other.gameObject.layer == LayerMask.NameToLayer("Customer"))
        {
            Customer customer = other.GetComponent<Customer>();
            if (customer != null )
            {
                customer.Controller.ChangeState(Define.EAIState.Eat);
            }
        }
    }
}
