using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class Customer : MonoBehaviour
{
    // ──────────────── 기본 필드 ────────────────
    public AIController Controller => _controller;
    private AIController _controller;

    [Header("AI / 이동 관련")]
    [SerializeField] private float stoppingDistance = 3f; // 쇼케이스 앞에서 멈출 거리
    public NavMeshAgent nav;
    public Animator _anim;

    [Header("참조 오브젝트")]
    public Transform targetShowcase; // 쇼케이스 위치
    public Transform POS;      // 계산대 위치
    public Transform handPos;                         // 빵, 봉투 쥐는 위치

    [Header("빵 관련")]
    public float needBreads;                  // 필요한 빵 개수
    public List<GameObject> hasBreads = new List<GameObject>();

    // ──────────────── 초기화 ────────────────
    public void Init()
    {
        nav = GetComponent<NavMeshAgent>();
        _anim = GetComponent<Animator>();

        targetShowcase = Managers.Data.GetObject("ShowBasket").transform; // 쇼케이스 위치
        POS = Managers.Data.GetObject("POS").transform;          // 계산대 위치
        handPos = transform.Find("HandPos");

        needBreads = Random.Range(1, 4);     // 필요한 빵 개수 랜덤 설정
        RegisterController();
    }

    private void Update()
    {
        _controller.OnUpdate(Time.deltaTime);
    }

    // ──────────────── 이동 관련 ────────────────
    public void MoveToShowcase()
    {
        if (targetShowcase != null && needBreads > 0)
        {
            Controller.ChangeState(Define.EAIState.Move);
            nav.stoppingDistance = stoppingDistance;
            // 약간 랜덤한 위치에 서도록
            Vector3 offset = new Vector3(Random.Range(0, 3), 0, Random.Range(0, 3));
            Vector3 targetPos = targetShowcase.position + offset;
            NavMeshHit hit;
            if (NavMesh.SamplePosition(targetPos, out hit, 2f, NavMesh.AllAreas))
            {
                nav.SetDestination(hit.position);
            }
        }
    }

    public void MoveTo(Vector3 position)
    {
        nav.SetDestination(position);
        Controller.ChangeState(Define.EAIState.Move);
    }

    public void CheckShowCase()
    {
        if (!nav.pathPending && nav.remainingDistance <= stoppingDistance)
            Controller.ChangeState(Define.EAIState.Buy);
    }

    public void CheckDestination()
    {
        if (!nav.pathPending && nav.remainingDistance <= 1f)
            Controller.ChangeState(Define.EAIState.Idle);
    }

    public void LookAtTarget(Vector3 target)
    {
        Vector3 dir = (target - transform.position).normalized;
        dir.y = 0; // y축은 무시해서 바닥 평면에서만 회전
        if (dir != Vector3.zero)
        {
            Quaternion lookRot = Quaternion.LookRotation(dir);
            transform.rotation = Quaternion.Slerp(transform.rotation, lookRot, Time.deltaTime * 5f);
        }
    }

    // ──────────────── FSM 상태 등록 ────────────────
    private void RegisterController()
    {
        _controller = new AIController(new IdleState(), this, Define.EAIState.Idle);
        _controller.RegisterState(new MoveState(), this, Define.EAIState.Move);
        _controller.RegisterState(new BuyState(), this, Define.EAIState.Buy);
        _controller.RegisterState(new PayState(), this, Define.EAIState.Pay);
        _controller.RegisterState(new ExitState(), this, Define.EAIState.Exit);
        _controller.RegisterState(new EatState(), this, Define.EAIState.Eat);
    }

    public void PickUpBread(GameObject bread)
    {
        // 빵을 손에 붙이기
        bread.transform.SetParent(handPos);
        float yOffset = 0.2f * hasBreads.Count;  // 쌓기
        bread.transform.localPosition = new Vector3(0f, yOffset, 0f);
        bread.transform.localRotation = Quaternion.Euler(0, -90, 0);

        // 물리 제거
        if (bread.TryGetComponent(out Rigidbody rb))
            rb.isKinematic = true;

        hasBreads.Add(bread);
        Managers.Bread.InShowcaseBreads.Remove(bread);
        needBreads--;
    }

    // ──────────────── 기타 ────────────────
    public void SetAnimation(int animNum)
    {
        _anim.SetInteger("animation", animNum);
    }


}
