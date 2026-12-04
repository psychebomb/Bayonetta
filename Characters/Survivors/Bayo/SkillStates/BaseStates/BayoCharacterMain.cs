using BayoMod.Characters.Bayo;
using BayoMod.Characters.Survivors.Bayo.SkillStates.ClimaxStates;
using BayoMod.Characters.Survivors.Bayo.SkillStates.Emotes;
using BayoMod.Characters.Survivors.Bayo.SkillStates.PunishStates;
using BayoMod.Characters.Survivors.Bayo.SkillStates.TrailerStates;
using BayoMod.Modules.Components;
using BayoMod.Survivors.Bayo;
using BayoMod.Survivors.Bayo.Components;
using EntityStates;
using RoR2;
using UnityEngine;

namespace BayoMod.Characters.Survivors.Bayo.SkillStates.BaseStates
{
    public class BayoCharacterMain : GenericCharacterMain
    {

        private BayoTracker tracker;
        private PunishTracker pTracker;
        private BayoController controller;
        //private ClimaxTracker cTracker;
        private bool fallRemoved = true;
        private GameObject wingPrefab;
        private GameObject wingInstance;
        private GameObject jumpPrefab = BayoAssets.djump;
        private bool useArtSkin = false;

        private float handWatch = 0f;
        private float feetWatch = 0f;
        private bool countHands = false;
        private bool countFeet = false;
        private float changeCooldown = 0.4f;

        public override void OnEnter()
        {
            //cTracker = GetComponent<ClimaxTracker>();
            pTracker = GetComponent<PunishTracker>();
            tracker = GetComponent<BayoTracker>();
            controller = GetComponent<BayoController>();
            SkinDef curSkin = SkinCatalog.FindCurrentSkinDefForBodyInstance(this.characterBody.gameObject);
            if (curSkin == BayoSurvivor.artSkin)
            {
                useArtSkin = true;
            }
            base.OnEnter();
        }
        public override void FixedUpdate()
        {
            if (tracker) Destroy(tracker);

            if (countHands)
            {
                handWatch += Time.fixedDeltaTime;
                if(handWatch >= changeCooldown)
                {
                    handWatch = 0f;
                    countHands = false;
                }
            }
            if (countFeet)
            {
                feetWatch += Time.fixedDeltaTime;
                if (feetWatch >= changeCooldown)
                {
                    feetWatch = 0f;
                    countFeet = false;
                }
            }

            if (isAuthority)
            {
                if (characterMotor.isGrounded)
                {
                    if (Input.GetKeyDown(Modules.Config.emote1Keybind.Value))
                    {
                        outer.SetNextState(new Emote1());
                        return;
                    }
                    if (Input.GetKeyDown(Modules.Config.emote2Keybind.Value))
                    {
                        outer.SetNextState(new Emote2());
                        return;
                    }
                    if (Input.GetKeyDown(Modules.Config.emote3Keybind.Value))
                    {
                        outer.SetNextState(new LetsDance2());
                        return;
                    }
                    if (Input.GetKeyDown(Modules.Config.emote4Keybind.Value))
                    {
                        outer.SetNextState(new LetsDance());
                        return;
                    }

                    if (Input.GetKeyDown(Modules.Config.emote5Keybind.Value))
                    {
                        outer.SetNextState(new StrutNew());
                        return;
                    }
                    /*
                    if (Input.GetKeyDown(KeyCode.Alpha8))
                    {
                        outer.SetNextState(new Emotes.Pose());
                        return;
                    
                    */
                }
                if (Input.GetKeyDown(Modules.Config.emote6Keybind.Value) && !countHands && useArtSkin)
                {
                    this.controller.ChangeHands();
                    countHands = true;

                    if (controller.handsFire)
                    {
                        EffectManager.SimpleMuzzleFlash(BayoArtVFX.fireChange, this.gameObject, "muzrhart", true);
                        EffectManager.SimpleMuzzleFlash(BayoArtVFX.fireChange, this.gameObject, "muzlhart", true);
                        Util.PlaySound("changef", this.gameObject);
                    }
                    else
                    {
                        EffectManager.SimpleMuzzleFlash(BayoArtVFX.elecChange, this.gameObject, "muzrhart", true);
                        EffectManager.SimpleMuzzleFlash(BayoArtVFX.elecChange, this.gameObject, "muzlhart", true);
                        Util.PlaySound("changee", this.gameObject);
                    }
                }
                if (Input.GetKeyDown(Modules.Config.emote7Keybind.Value) && !countFeet && useArtSkin)
                {
                    controller.ChangeFeet();
                    countFeet = true;

                    if (controller.feetFire)
                    {
                        EffectManager.SimpleMuzzleFlash(BayoArtVFX.fireChange, this.gameObject, "muzrf", true);
                        EffectManager.SimpleMuzzleFlash(BayoArtVFX.fireChange, this.gameObject, "muzlf", true);
                        Util.PlaySound("changef", this.gameObject);
                    }
                    else
                    {
                        EffectManager.SimpleMuzzleFlash(BayoArtVFX.elecChange, this.gameObject, "muzrf", true);
                        EffectManager.SimpleMuzzleFlash(BayoArtVFX.elecChange, this.gameObject, "muzlf", true);
                        Util.PlaySound("changee", this.gameObject);
                    }
                }
                /*
                if (Input.GetKeyDown(KeyCode.Alpha9))
                {
                    outer.SetNextState(new BatsWithinChargeUp());
                    return;
                }
                /*
                if (cTracker)
                {
                    if (cTracker.GetTrackingTarget() != null && inputBank.interact.down)
                    {
                        outer.SetNextState(new ClimaxEntry());
                        return;
                    }
                }
                */

                if (pTracker)
                {
                    if (pTracker.GetTrackingTarget() != null && inputBank.interact.down)
                    {
                        outer.SetNextState(new PunishEntry());
                        return;
                    }
                }
            }

            if (characterMotor.isGrounded)
            {
                if (!fallRemoved)
                {
                    characterBody.bodyFlags &= ~CharacterBody.BodyFlags.IgnoreFallDamage;
                    fallRemoved = true;

                    //if (isAuthority) EffectManager.SimpleMuzzleFlash(BayoAssets.land, gameObject, "SwingCenter", true);
                    Util.PlaySound("batland", this.gameObject);
                }

                //if (cTracker) cTracker.enabled = true;
                if (pTracker) pTracker.enabled = true;
            }
            /*
            if (cTracker && !characterMotor.isGrounded)
            {
                cTracker.enabled = false;
            }
            */
            if (pTracker && !characterMotor.isGrounded)
            {
                pTracker.enabled = false;
            }

            base.FixedUpdate();
        }

        public override void Update()
        {
            base.Update();
            useRootMotion = characterBody && characterBody.rootMotionInMainState;
        }
        public override void ProcessJump()
        {
            if (!hasCharacterMotor)
            {
                return;
            }
            if (!jumpInputReceived || !base.characterBody || base.characterMotor.jumpCount >= base.characterBody.maxJumpCount)
            {
                return;
            }
            if (base.characterMotor.jumpCount == 0 || base.characterBody.baseJumpCount == 1)
            {
                //Util.PlaySound("jump", this.gameObject);
            }
            else
            {
                if(wingInstance) UnityEngine.Object.Destroy(wingInstance);
                wingPrefab = BayoAssets.bwings2;
                UnityEngine.Object.Destroy(wingPrefab.GetComponent<WingComponent2>());
                wingPrefab.AddComponent<WingComponent2>();
                ChildLocator childLocator = GetModelChildLocator();
                if (childLocator)
                {
                    Transform transform = childLocator.FindChild("WingCenter") ?? base.characterBody.coreTransform;
                    if (transform)
                    {
                        wingInstance = Object.Instantiate(wingPrefab, transform.position, transform.rotation);
                        wingInstance.transform.parent = transform;
                    }
                }
                //EffectManager.SimpleMuzzleFlash(wingPrefab, gameObject, "WingCenter", true);
                EffectManager.SimpleMuzzleFlash(jumpPrefab, gameObject, "SwingCenter", true);
                Util.PlaySound("jump", this.gameObject);
            }

            fallRemoved = false;

            base.ProcessJump();
            
        }
        public override void OnExit()
        {
            //if (wingInstance) UnityEngine.Object.Destroy(wingInstance);
            //cTracker.enabled = false;
            pTracker.enabled = false;
            base.OnExit();
        }
    }
}
