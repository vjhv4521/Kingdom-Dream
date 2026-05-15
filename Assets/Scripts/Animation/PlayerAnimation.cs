using UnityEngine;
using System.Collections.Generic;

public class PlayerAnimation : MonoBehaviour
{
    public string attackTrigger = "attack";
    public string skillTrigger = "skill";
    public string hitTrigger = "hit";
    public string deadBool = "isDead";
    public string parryBool = "isParry";
    public string sleepBool = "isSleep";

    private Animator animator;
    private readonly Dictionary<string, AnimatorControllerParameterType> animatorParameters = new();

    private void Awake()
    {
        ResolveAnimator();
    }

    public void PlayAttack()
    {
        SetTrigger(attackTrigger);
    }

    public void PlaySkill()
    {
        SetTrigger(skillTrigger);
    }

    public void PlayHit()
    {
        SetTrigger(hitTrigger);
    }

    public void SetDead(bool isDead)
    {
        SetBool(deadBool, isDead);
    }

    public void SetParry(bool isParry)
    {
        SetBool(parryBool, isParry);
    }

    public void SetSleep(bool isSleep)
    {
        SetBool(sleepBool, isSleep);
    }

    public void RefreshState(bool isDead, bool isParry)
    {
        SetDead(isDead);
        SetParry(isParry);
    }

    private void ResolveAnimator()
    {
        if (animator != null)
        {
            return;
        }

        animator = GetComponentInChildren<Animator>(true);
        CacheAnimatorParameters();
    }

    private void CacheAnimatorParameters()
    {
        animatorParameters.Clear();
        if (animator == null || animator.runtimeAnimatorController == null)
        {
            return;
        }

        foreach (AnimatorControllerParameter parameter in animator.parameters)
        {
            animatorParameters[parameter.name] = parameter.type;
        }
    }

    private void SetTrigger(string parameterName)
    {
        ResolveAnimator();
        if (!HasParameter(parameterName, AnimatorControllerParameterType.Trigger))
        {
            return;
        }

        animator.ResetTrigger(parameterName);
        animator.SetTrigger(parameterName);
    }

    private void SetBool(string parameterName, bool value)
    {
        ResolveAnimator();
        if (!HasParameter(parameterName, AnimatorControllerParameterType.Bool))
        {
            return;
        }

        animator.SetBool(parameterName, value);
    }

    private bool HasParameter(string parameterName, AnimatorControllerParameterType parameterType)
    {
        ResolveAnimator();
        return animator != null
            && animatorParameters.TryGetValue(parameterName, out AnimatorControllerParameterType existingType)
            && existingType == parameterType;
    }
}
