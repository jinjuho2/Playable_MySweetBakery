using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore.Text;

public class ExitState : AIState
{

    public override void Init(Customer owner)
    {
        base.Init(owner);
        state = Define.EAIState.Exit;
    }

    public override void OnEnter()
    {
        base.OnEnter();
        LeaveStore();
    }

    public override void OnUpdate(float deltaTime)
    {
        base.OnUpdate(deltaTime);

    }

    public void LeaveStore()
    {
        // 가게 밖으로 나가는 로직
        Managers.Pool.Push(customer.gameObject);
        Managers.Customer.customers.Remove(customer);

        if (customer.handPos != null && customer.handPos.childCount > 0)
        {
            GameObject pb = customer.handPos.GetChild(0).gameObject;
            Managers.Pool.Push(pb);
        }
        ;
    }

    public override void OnExit()
    {
        base.OnExit();
    }
}