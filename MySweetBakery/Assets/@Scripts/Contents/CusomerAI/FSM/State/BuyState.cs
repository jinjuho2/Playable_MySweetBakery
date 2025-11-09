using UnityEngine;
using UnityEngine.TextCore.Text;

public class BuyState : AIState
{

    public override void Init(Customer owner)
    {
        base.Init(owner);
        state = Define.EAIState.Buy;
    }

    public override void OnEnter()
    {
        base.OnEnter();
        customer.SetAnimation(2);
    }

    public override void OnUpdate(float deltaTime)
    {
        base.OnUpdate(deltaTime);
        if (customer.needBreads > 0)
        {
            TryBuyBread();
            return;
        }

        if (customer.needBreads <= 0)
        {
            Managers.Queue.Enqueue(customer);
            return;
        }

    }

    private void TryBuyBread()
    {
        if (customer.targetShowcase == null)
        {
            Debug.LogError("showCase가 null입니다!");
            return;
        }

        ShowBasket showBasket = customer.targetShowcase.GetComponent<ShowBasket>();
        if (showBasket == null)
        {
            Debug.LogError($"{customer.targetShowcase.name}에 ShowBasket 컴포넌트가 없습니다!");
            return;
        }

        GameObject bread = showBasket.TakeBread();
        if (bread == null)
        {
            Debug.Log("쇼케이스에 빵이 없습니다!");
            return;
        }

        Debug.Log($"손님이 빵을 집음: {bread.name}");
        customer.PickUpBread(bread);
    }



    public override void OnExit()
    {
        base.OnExit();
    }
}