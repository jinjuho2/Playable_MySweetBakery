using UnityEngine;
using UnityEngine.TextCore.Text;

public class PayState : AIState
{
    int randomAction;

    public override void Init(Customer owner)
    {
        base.Init(owner);
        state = Define.EAIState.Pay;
    }

    public override void OnEnter()
    {
        base.OnEnter();
        customer.SetAnimation(3);
        randomAction = Random.Range(0, 2);
        if (randomAction == 0)
        {
            customer.MoveTo(Managers.Customer.customerSpawnPoint.position);
        }
        if(randomAction == 1)
        {
            customer.MoveTo(Managers.Purchase.tableSpawnPoint.position);
        }





    }

    public override void OnUpdate(float deltaTime)
    {
        base.OnUpdate(deltaTime);
        
    }

    public override void OnExit()
    {
        base.OnExit();
    }
}