using UnityEngine;

// Jordan/Libby Script\\
public class BossDeathState : BossState
{
    public BossDeathState(BossBase bossBase, BossStateMachineManager stateManager) : base(bossBase, stateManager)
    {
    }

    public override void EnterLogic()
    {
        bossBase.isDead = true;
        bossBase.healthBar.SetActive(false);
        bossBase.animManager.ChangeAnimation(AnimationManager.AnimationStates.Destroyed);
    }

    public override void AnimationTriggerEvent(BossBase.AnimationTriggers trigger)
    {
        if (trigger == BossBase.AnimationTriggers.deathAnimEnded)
        {
            bossBase.gameObject.SetActive(false);
            bossBase.winUI.SetActive(true);
        }
    }
}
