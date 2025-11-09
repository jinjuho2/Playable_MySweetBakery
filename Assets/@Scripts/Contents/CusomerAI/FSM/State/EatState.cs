using UnityEngine;
using UnityEngine.TextCore.Text;

public class EatState : AIState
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
        //먹는 모션 
        

    }

    public override void OnUpdate(float deltaTime)
    {
        base.OnUpdate(deltaTime);
        if (elapsedTime > 5f)
        {
            Managers.Money.Spawn(customer);
            customer.MoveTo(Managers.Customer.customerSpawnPoint.position);
        }

    }

    public override void OnExit()
    {
        base.OnExit();
    }
}