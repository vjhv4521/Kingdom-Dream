using UnityEngine;

public partial class Combatant
{
    private PlayerAnimation playerAnimation;
    private enemyAnimation enemyAnimation;

    private void ResolveAnimator()
    {
        if (isPlayer)
        {
            if (playerAnimation == null)
            {
                playerAnimation = GetComponent<PlayerAnimation>() ?? GetComponentInChildren<PlayerAnimation>(true);
            }

            if (playerAnimation == null)
            {
                playerAnimation = gameObject.AddComponent<PlayerAnimation>();
            }
        }
        else
        {
            if (enemyAnimation == null)
            {
                enemyAnimation = GetComponent<enemyAnimation>() ?? GetComponentInChildren<enemyAnimation>(true);
            }

            if (enemyAnimation == null)
            {
                enemyAnimation = gameObject.AddComponent<enemyAnimation>();
            }
        }
    }

    public void PlayAttackAnimation()
    {
        ResolveAnimator();
        if (isPlayer)
        {
            playerAnimation?.PlayAttack();
        }
        else
        {
            enemyAnimation?.PlayAttack();
        }
    }

    public void PlaySkillAnimation()
    {
        ResolveAnimator();
        if (isPlayer)
        {
            playerAnimation?.PlaySkill();
        }
        else
        {
            enemyAnimation?.PlaySkill();
        }
    }

    public void PlayHitAnimation()
    {
        ResolveAnimator();
        if (isPlayer)
        {
            playerAnimation?.PlayHit();
        }
        else
        {
            enemyAnimation?.PlayHit();
        }
    }

    public void RefreshBattleAnimationState()
    {
        ResolveAnimator();
        if (isPlayer)
        {
            playerAnimation?.RefreshState(IsDead, block > 0);
        }
        else
        {
            enemyAnimation?.RefreshState(IsDead);
        }
    }
}
