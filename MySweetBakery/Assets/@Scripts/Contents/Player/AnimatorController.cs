using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimatorController : MonoBehaviour
{
    Animator _anim;

    public void Init()
    {
        _anim = GetComponent<Animator>();
    }

    public void SetAnimation(int animNum)
    {
        _anim.SetInteger("animation", animNum);

    }
}
