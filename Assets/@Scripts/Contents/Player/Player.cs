using System.Collections;
using System.Collections.Generic;
using System.Net;
using UnityEngine;

public class Player : MonoBehaviour
{
    public PlayerController Controller { get { return _controller; } }
    private PlayerController _controller;

    public AnimatorController Animator { get { return _animator; } }
    private AnimatorController _animator;

    public Transform handPos; // 빵을 쥐는 위치

    public List<GameObject> hasBreads = new List<GameObject>();

    private void Awake()
    {
        Init();
    }

    private void Update()
    {
        _controller.HandleMovement();
    }


    public void Init()
    {
        handPos = transform.Find("HandPos");


        _controller = GetComponentInChildren<PlayerController>();
        _animator = GetComponentInChildren<AnimatorController>();


        _controller.Init(this);
        _animator.Init();
    }

    private void OnTriggerStay(Collider other)
    {
        Basket basket = other.GetComponent<Basket>();
        if (basket != null)
        {
            // 자동으로 빵 한 개 들기
            GameObject bread = basket.TakeBread();
            if (bread != null)
            {
                PickUpBread(bread);
            }
        }

        // 빵을 내려놓기
        ShowBasket showBasket = other.GetComponent<ShowBasket>();
        if (showBasket != null && hasBreads.Count > 0)
        {
            GameObject bread = hasBreads[hasBreads.Count - 1];
            hasBreads.RemoveAt(hasBreads.Count - 1);
            showBasket.PlaceBread(bread);
            Managers.Bread.InShowcaseBreads.Add(bread);
        }
    }

    void PickUpBread(GameObject bread)
    {
        // 빵을 플레이어 손에 붙이기
        bread.transform.SetParent(handPos);
        float yOffset = 0.2f * hasBreads.Count;  // 빵 높이만큼 곱하기
        bread.transform.localPosition = new Vector3(0f, yOffset, 0f);
        bread.transform.localRotation = Quaternion.Euler(0, -90, 0);

        // 물리효과 제거
        if (bread.TryGetComponent(out Rigidbody rb))
        {
            rb.isKinematic = true;
        }

        hasBreads.Add(bread);
    }
}
