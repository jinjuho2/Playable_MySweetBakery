using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;
using System.Threading.Tasks;
using UnityEditor;
using UnityEngine.TextCore.Text;

public class AIController : BaseController<Customer>
{
    protected Customer customer;

    public AIController(AIState initState, Customer owner, Define.EAIState reset) : base(initState, owner, reset)
    {
        customer = owner;
    }


    public override void OnUpdate(float deltaTime)
    {
        base.OnUpdate(deltaTime);
    }

    public override void OnLateUpdate(float deltaTime)
    {
        base.OnLateUpdate(deltaTime);
    }
}
