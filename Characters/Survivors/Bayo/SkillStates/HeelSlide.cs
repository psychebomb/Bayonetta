using BayoMod.Characters.Bayo;
using BayoMod.Characters.Survivors.Bayo.SkillStates.BaseStates;
using BayoMod.Survivors.Bayo;
using BayoMod.Survivors.Bayo.SkillStates;
using EntityStates.Merc;
using RoR2;
using UnityEngine;

namespace BayoMod.Characters.Survivors.Bayo.SkillStates
{
    public class HeelSlide : BaseMeleeAttack
    {
        protected float fallOffTime = 0.35f;
        protected float initialSpeedCoefficient = 0f;
        protected float midSpeedCoefficient = 8f;
        private float jumpTime = 0.8f;
        private Vector3 forwardDir;
        private bool hasEnded;
        private bool hasHit;
        private bool hasStarted;
        protected AnimationCurve kickSpeed;
        public override void OnEnter()
        {
            duration = 1.72f;
            earlyExitPercentTime = 1.36f;
            attackStartPercentTime = 0f;
            attackEndPercentTime = 1f;
            damageCoefficient = 1f;
            procCoefficient = 1f;
            damageType = DamageType.Generic;
            hasHit = false;

            hitStopDuration = 0.05f;
            attackRecoil = 1f;
            hitHopVelocity = 4f;
            forwardDir = GetAimRay().direction;
            forwardDir.y = 0f;
            hitboxGroupName = "HeelGroup";
            hitboxName = "HeelHitbox";
            handEffect = false;
            ReplacePrefabs(BayoAssets.heels, BayoAssets.heels2);
            fireEffect = BayoArtVFX.heelsf;
            elecEffect = BayoArtVFX.heelse;
            SkinDef curSkin = SkinCatalog.FindCurrentSkinDefForBodyInstance(this.characterBody.gameObject);
            if (curSkin == BayoSurvivor.artSkin)
            {
                muzzleString = "muzrf";
            }

            characterDirection.forward = forwardDir;
            m2Refund = true;

            kickSpeed = new AnimationCurve(new Keyframe[]
            {
                new Keyframe(0f, 1.5f),
                new Keyframe(0.39f, 2f),
                new Keyframe(0.4f, 9f),
                new Keyframe(0.8f, 6.5f),
                new Keyframe(1f, 3f),
                new Keyframe(earlyExitPercentTime, 1f),
                new Keyframe(1.72f, 0f)
            });

            PlayCrossfade("Body", "HeelSlide", playbackRateParam, 0.52f, 0.25f);
            exitToStance = true;

            Vector3 vec = forwardDir;
            vec.y = 0f;
            Ray ray = new Ray(GetAimRay().origin, vec);
            shootRay = ray;
            gunName = "muzrf";
            gunDamage = 0.1f;

            base.OnEnter();
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();

            Ray ray = new Ray(GetAimRay().origin, forwardDir);
            shootRay = ray;

            if (CanDodge())
            {
                outer.SetNextState(new Dodge());
                inputBank.skill3.hasPressBeenClaimed = true;
                return;
            }
            if(stopwatch >= jumpTime && inputBank.jump.down)
            {
                inputBank.jump.PushState(false);
                outer.SetNextStateToMain();
                return;
            }

            if (characterDirection)
            {
                forwardDir = GetAimRay().direction;
                forwardDir.y = 0f;
                characterDirection.forward = forwardDir;
                shootRay = new Ray(GetAimRay().origin, forwardDir);
            }
            if (!inHitPause && characterMotor)
            {
                float num = kickSpeed.Evaluate(stopwatch);
                characterMotor.velocity = forwardDir * num * moveSpeedStat;
                if (hasHit) { characterMotor.velocity = Vector3.zero; }

            }
            if(isAuthority && (fixedAge >= earlyExitPercentTime || hasHit))
            {
                if (!hasEnded)
                {
                    hasEnded = true;
                    fireTime = 100f;
                    PlayAnimation("Body", "SlideExit", playbackRateParam, (duration - earlyExitPercentTime));
                }
                if (inputBank.skill2.down)
                {
                    characterMotor.velocity = Vector3.zero;
                    outer.SetNextState(new HeelKick());
                    return;
                }
                if (hasHit)
                {
                    outer.SetNextStateToMain();
                }
            }
            if(isAuthority && !hasStarted && stopwatch>= 0.4f)
            {
                fireTime = 0.15f / attackSpeedStat;
                if (playVoice) Util.PlaySound("fallslide", this.gameObject);
                Util.PlaySound("heelslide", this.gameObject);
                hasStarted = true;
            }

        }
        protected override void RemoveHitstop()
        {
            base.RemoveHitstop();
            fixedAge = earlyExitPercentTime;
            stopwatch = earlyExitPercentTime;
            hasHit = true;
        }
    }
}
