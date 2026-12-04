using BayoMod.Characters.Survivors.Bayo.SkillStates.BaseStates;
using BayoMod.Modules;
using BayoMod.Survivors.Bayo;
using RoR2;
using UnityEngine;

namespace BayoMod.Characters.Survivors.Bayo.SkillStates.Emotes
{
    public class Pose : BaseEmote
    {
        public override void OnEnter()
        {
            Animator animator = GetModelAnimator();
            int randomInt = Random.Range(0, 4);
            if (animator) animator.SetInteger("poseIndex", randomInt);

            animString = "poseee";
            animDuration = 999f;
            zoomDur = 0.75f;
            base.OnEnter();

        }
    }
}
