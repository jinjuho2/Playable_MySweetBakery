using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cashier : MonoBehaviour
{
    private bool inPlayer = false;
    private bool inCustomer = false;
    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.layer == LayerMask.NameToLayer("Player"))
        {
            inPlayer  = true;
        }

        else if (other.gameObject.layer == LayerMask.NameToLayer("Customer"))
        {
            inCustomer = true;
        }

        if (inPlayer && inCustomer)
        {
            Managers.Payment.StartPayment();
            inCustomer = false;
        }

    }


    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Player"))
        {
            inPlayer = false;
        }
        else if (other.gameObject.layer == LayerMask.NameToLayer("Customer"))
        {
            inCustomer = false;
        }
    }


}
