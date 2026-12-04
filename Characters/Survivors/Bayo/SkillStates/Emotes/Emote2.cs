using BayoMod.Characters.Survivors.Bayo.SkillStates.BaseStates;
using BayoMod.Modules;
using BayoMod.Survivors.Bayo;
using RoR2;
using UnityEngine;

namespace BayoMod.Characters.Survivors.Bayo.SkillStates.Emotes
{
    public class Emote2 : BaseEmote
    {
        private bool voiced = false;
        private bool shined = false;
        private float shineTime = 0.6f;
        public GameObject glint = BayoAssets.glintR;

        public override void OnEnter()
        {
            animString = "urhalo";
            animDuration = 1.973f;
            zoomDur = 0.75f;
            base.OnEnter();

        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            if (fixedAge > 0.33f && !voiced)
            {
                SkinDef curSkin = SkinCatalog.FindCurrentSkinDefForBodyInstance(this.characterBody.gameObject);
                if (curSkin != BayoSurvivor.artSkin && Config.defaultVoice.Value == true)
                {
                    Util.PlaySound("ktaunt", this.gameObject);
                }
                if (curSkin == BayoSurvivor.artSkin && Config.artVoice.Value == true)
                {
                    Util.PlaySound("ktaunt", this.gameObject);
                }
                voiced = true;
            }

            if (fixedAge > shineTime && !shined)
            {
                if(glint && isAuthority)
                {
                    EffectManager.SimpleMuzzleFlash(glint, gameObject, "glint", true);
                }
                shined = true;
            }
        }

    }
}
