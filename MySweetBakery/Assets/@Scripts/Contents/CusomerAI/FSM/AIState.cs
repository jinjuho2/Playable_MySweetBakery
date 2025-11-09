using UnityEngine.TextCore.Text;

public class AIState : BaseState<Customer>
{
    protected Define.EAIState state;
    protected Customer customer;
    public override void Init(Customer owner)
    {
        this.customer = owner;
    }

    public override void OnEnter()
    {
        base.OnEnter();
    }

    public Define.EAIState GetState() { return state; }
}
