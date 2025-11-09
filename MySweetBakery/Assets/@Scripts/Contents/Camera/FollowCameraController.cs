using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FollowCameraController : MonoBehaviour
{
    private Camera _camera;
    [SerializeField] private GameObject target;

    public Vector3 offset = new Vector3(0, 8, 0);

  

    void Start()
    {
        _camera = Camera.main;

        if (target == null)
        {
            GameObject playerobj = GameObject.Find("Player");
            if (playerobj != null)
                target = playerobj;
        }
    }

    
    void Update()
    {
        if (target == null) return;

        transform.position = target.transform.position + offset;
        
    }
}
