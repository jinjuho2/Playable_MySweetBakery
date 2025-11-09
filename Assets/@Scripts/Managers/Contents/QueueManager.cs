using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class QueueManager
{
    private Transform[] queuePoints;
    public Queue<Customer> customers = new Queue<Customer>();

    public void Init()
    {
        Transform parent = GameObject.Find("WaitPoints").transform;
        queuePoints = new Transform[parent.childCount];

        for (int i = 0; i < parent.childCount; i++)
            queuePoints[i] = parent.GetChild(i);
    }

    public bool Enqueue(Customer customer)
    {
        if (customers.Count >= queuePoints.Length)
            return false;

        customers.Enqueue(customer);
        UpdateCustomerPositions();
        return true;
    }

    public Customer Dequeue()
    {
        if (customers.Count == 0)
            return null;

        Customer cust = customers.Dequeue();
        UpdateCustomerPositions();
        return cust;
    }

    public void Remove(Customer target)
    {
        if (!customers.Contains(target))
            return;

        Queue<Customer> newQueue = new Queue<Customer>();
        foreach (var c in customers)
        {
            if (c != target)
                newQueue.Enqueue(c);
        }

        customers = newQueue;
        UpdateCustomerPositions();
    }

    private void UpdateCustomerPositions()
    {
        int i = 0;
        foreach (Customer cust in customers)
        {
            cust.MoveTo(queuePoints[i].position);
            i++;
        }
    }
}
