using BayoMod.Characters.Bayo;
using BayoMod.Modules;
using BayoMod.Survivors.Bayo.Components;
using EntityStates;
using RoR2;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Networking;

namespace BayoMod.Survivors.Bayo.SkillStates
{
    public class FallingKickStart : BaseSkillState
    {

        public static string enterSoundString = "fallslide";
        public static string wooshSound = "fallstart";

        protected float duration = 0.44f;

        private RootMotionAccumulator rootMotionAccumulator;

        private GameObject swingEffectPrefab;
        private GameObject fireEffect = BayoArtVFX.fallkf;
        private GameObject elecEffect = BayoArtVFX.fallke;
        private bool useFire = false;
        private bool useElec = false;

        private GameObject loopEffectInstance;


        public override void OnEnter()
        {
            base.OnEnter();
            rootMotionAccumulator = GetModelRootMotionAccumulator();
            PlayAnimation("Body", "FallKickStart", "Slash.playbackRate", duration);
            characterMotor.Motor.ForceUnground();
            characterMotor.disableAirControlUntilCollision = false;
            characterMotor.velocity.y = 0f;
            characterDirection.forward = GetAimRay().direction;
            ChildLocator childLocator = GetModelChildLocator();

            SkinDef curSkin = SkinCatalog.FindCurrentSkinDefForBodyInstance(this.characterBody.gameObject);
            if (curSkin == BayoSurvivor.defaultSkin)
            {
                swingEffectPrefab = BayoAssets.fallk;
            }
            else if (curSkin == BayoSurvivor.masterySkin)
            {
                swingEffectPrefab = BayoAssets.fallk2;
            }
            else if (isAuthority)
            {
                BayoController controller = this.gameObject.GetComponent<BayoController>();
                if (controller.feetFire)
                {
                    useFire = true;
                }
                else
                {
                    useElec = true;
                }
            }

            bool playVoice = false;

            if (curSkin != BayoSurvivor.artSkin && Config.defaultVoice.Value == true)
            {
                playVoice = true;
            }
            if (curSkin == BayoSurvivor.artSkin && Config.artVoice.Value == true)
            {
                playVoice = true;
            }

            if (playVoice) Util.PlaySound(enterSoundString, gameObject);

            if (childLocator)
            {
                Transform transform = childLocator.FindChild("SwingCenter") ?? base.characterBody.coreTransform;
                Quaternion rot = transform.rotation;
                if (transform)
                {
                    if (useFire && fireEffect)
                    {
                        loopEffectInstance = Object.Instantiate(fireEffect, transform.position, rot);
                        loopEffectInstance.transform.parent = transform;
                        wooshSound = "fallstart";
                    }
                    else if (useElec && elecEffect)
                    {
                        loopEffectInstance = Object.Instantiate(elecEffect, transform.position, rot);
                        loopEffectInstance.transform.parent = transform;
                        wooshSound = "e4";
                    }
                    else if (swingEffectPrefab)
                    {
                        loopEffectInstance = Object.Instantiate(swingEffectPrefab, transform.position, rot);
                        loopEffectInstance.transform.parent = transform;
                        wooshSound = "fallstart";
                    }
                }
            }

            Util.PlaySound(wooshSound, gameObject);
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            characterDirection.forward = GetAimRay().direction;
            if (rootMotionAccumulator)
            {
                Vector3 vector = rootMotionAccumulator.ExtractRootMotion();
                if (vector != Vector3.zero && base.isAuthority && base.characterMotor)
                {
                    base.characterMotor.rootMotion += vector;
                }
            }
            if (fixedAge > duration)
            {
                outer.SetNextState(new FallingKick());
            }
        }

        public override void OnExit()
        {
            if(loopEffectInstance) loopEffectInstance.transform.parent = null;
            base.OnExit();
        }
        public override void OnSerialize(NetworkWriter writer)
        {
            base.OnSerialize(writer);
            writer.Write(useFire);
            writer.Write(useElec);
        }

        public override void OnDeserialize(NetworkReader reader)
        {
            base.OnDeserialize(reader);
            useFire = reader.ReadBoolean();
            useElec = reader.ReadBoolean();
        }
    }
}
