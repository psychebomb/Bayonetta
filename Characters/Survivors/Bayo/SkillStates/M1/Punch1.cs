using BayoMod.Characters.Bayo;
using BayoMod.Characters.Survivors.Bayo.SkillStates.BaseStates;
using BayoMod.Survivors.Bayo;
using BayoMod.Survivors.Bayo.Components;
using RoR2;

namespace BayoMod.Characters.Survivors.Bayo.SkillStates.M1
{
    public class Punch1 : BasePunch
    {
        public override void OnEnter()
        {
            earlyExitPercentTime = 0.24f;
            playSwing = 0.18f;
            if (characterMotor.isGrounded)
            {
                animStart = "P1";
                animEnd = "P1E";
                endDuration = 0.72f;
                ReplacePrefabs(BayoAssets.p1s, BayoAssets.p1s2);
                fireEffect = BayoArtVFX.p1f;
                elecEffect = BayoArtVFX.p1e;
            }
            else
            {
                animStart = "P1A";
                animEnd = "P1AE";
                endDuration = 0.68f;
                swingEffectPrefab = BayoAssets.p1as;
                fireEffect = BayoArtVFX.p1af;
                elecEffect = BayoArtVFX.p1ae;
            }
            gunStr = "muzrh";
            holdTime = 0.5f - earlyExitPercentTime;
            voiceString = "p1v";
            swingSoundString = "p1p3";
            animDur = earlyExitPercentTime * 2f;
            voice = true;

            SkinDef curSkin = SkinCatalog.FindCurrentSkinDefForBodyInstance(this.characterBody.gameObject);
            if (curSkin == BayoSurvivor.artSkin)
            {
                gunStr = gunStr + "art";
                BayoController controller = this.gameObject.GetComponent<BayoController>();
                if (!controller.handsFire)
                {
                    swingSoundString = "e1e3";
                }
            }
            base.OnEnter();
        }
    }
}
