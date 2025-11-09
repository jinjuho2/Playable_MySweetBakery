using UnityEngine;

public class PaymentManager
{
    public GameObject paperbagPrefab;

    public void Init()
    {
        paperbagPrefab = Managers.Resource.Load<GameObject>("Prefabs/PaperBag");
    }

    public void StartPayment()
    {
        Customer cust = Managers.Queue.Dequeue();
        if (cust == null) return;

        // 손님 상태 변경
        cust.Controller.ChangeState(Define.EAIState.Pay);

        // 손님이 가진 빵 반납
        foreach (GameObject bread in cust.hasBreads)
            Managers.Pool.Push(bread);

        cust.hasBreads.Clear();

        // 종이봉투 지급
        GameObject pb = Managers.Pool.Pop(Managers.Payment.paperbagPrefab);
        pb.transform.SetParent(cust.handPos);
        pb.transform.position = cust.handPos.position;

        // 돈 생성 (MoneyManager 호출)
        Managers.Money.Spawn(cust);
    }
}