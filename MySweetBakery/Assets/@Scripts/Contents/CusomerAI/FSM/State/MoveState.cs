using UnityEngine.TextCore.Text;

public class MoveState : AIState
{

    public override void Init(Customer owner)
    {
        base.Init(owner);
        state = Define.EAIState.Move;
    }

    public override void OnEnter()
    {
        base.OnEnter();
        customer.SetAnimation(customer.hasBreads.Count > 0 ? 3 : 1);
    }

    public override void OnUpdate(float deltaTime)
    {
        base.OnUpdate(deltaTime);
        if(customer.needBreads > 0)
        {
            customer.CheckShowCase();
            return;
        }

        customer.CheckDestination();

    }

    public override void OnExit()
    {
        base.OnExit();
    }
}