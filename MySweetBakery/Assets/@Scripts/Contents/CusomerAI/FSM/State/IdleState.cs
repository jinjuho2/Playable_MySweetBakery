using UnityEngine.TextCore.Text;

public class IdleState : AIState
{

    public override void Init(Customer owner)
    {
        base.Init(owner);
        state = Define.EAIState.Idle;
    }

    public override void OnEnter()
    {
        base.OnEnter();
        customer.SetAnimation(customer.hasBreads.Count > 0 ? 2 : 0);
    }

    public override void OnUpdate(float deltaTime)
    {
        base.OnUpdate(deltaTime);
        if (customer.needBreads > 0)
        {
            customer.MoveToShowcase();
            return;
        }

        if (Managers.Queue.customers.Contains(customer))
        {
            customer.LookAtTarget(customer.POS.position);
            return;
        }

        if (customer.hasBreads.Count <= 0 && customer.needBreads <= 0)
        {
            customer.Controller.ChangeState(Define.EAIState.Exit);
            return;
        }




    }

    public override void OnExit()
    {
        base.OnExit();
    }
}