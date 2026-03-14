using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharAnimation : MonoBehaviour
{
    public Animator anim;
    
    public bool Move { get => anim.GetBool("Moving"); }
    public bool Jump { get => anim.GetBool("Jumping"); }
    public bool Chant { get => anim.GetBool("Chanting"); }
    public bool Dead { get => anim.GetBool("Dead"); }
    public void SetMove(bool move)
    {
        anim.SetBool("Moving", move);
    }

    public void SetJump(bool jump)
    {
        anim.SetBool("Jumping", jump);
    }

    public void SetChant(bool chant)
    {
        anim.SetBool("Chanting", chant);
    }

    public void SetAttack()
    {
        anim.SetTrigger("Attacking");
    }

    public void SetDead(bool dead)
    {
        anim.SetBool("Dead", dead);
    }
    private void Awake()
    {
        anim = gameObject.GetComponentInChildren<Animator>();
    }
}
