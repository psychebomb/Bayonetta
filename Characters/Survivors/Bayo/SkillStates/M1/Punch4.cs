using BayoMod.Characters.Bayo;
using BayoMod.Characters.Survivors.Bayo.SkillStates.BaseStates;
using BayoMod.Survivors.Bayo;
using BayoMod.Survivors.Bayo.Components;
using RoR2;

namespace BayoMod.Characters.Survivors.Bayo.SkillStates.M1
{
    public class Punch4 : BasePunch
    {
        public override void OnEnter()
        {
            earlyExitPercentTime = 0.4f;
            endDuration = 0.52f;
            if (characterMotor.isGrounded)
            {
                animStart = "P4";
                animEnd = "P4E";
                earlyExitPercentTime = 0.4f;
                endDuration = 0.52f;
                playSwing = 0.34f;
                ReplacePrefabs(BayoAssets.p4s, BayoAssets.p4s2);
                fireEffect = BayoArtVFX.p4f;
                elecEffect = BayoArtVFX.p4e;
            }
            else
            {
                animStart = "P4A";
                animEnd = "P4AE";
                earlyExitPercentTime = 0.22f;
                endDuration = 0.56f;
                playSwing = 0.22f;
                swingEffectPrefab = BayoAssets.p4as;
                fireEffect = BayoArtVFX.p4af;
                elecEffect = BayoArtVFX.p4ae;
            }
            holdTime = 0.5f - earlyExitPercentTime;
            gunStr = "muzrh";
            voiceString = "pv4";
            swingSoundString = "p4";
            animDur = earlyExitPercentTime * 2f;
            voice = true;

            SkinDef curSkin = SkinCatalog.FindCurrentSkinDefForBodyInstance(this.characterBody.gameObject);
            if (curSkin == BayoSurvivor.artSkin)
            {
                gunStr = gunStr + "art";
                BayoController controller = this.gameObject.GetComponent<BayoController>();
                if (!controller.handsFire)
                {
                    swingSoundString = "e4";
                }
            }

            base.OnEnter();
            juggleHop = 12f;
        }
    }
}