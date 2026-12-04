using UnityEngine;
using EntityStates.Merc;
using EntityStates;
using RoR2;
using BayoMod.Characters.Bayo;

namespace BayoMod.Survivors.Bayo.SkillStates
{
    public class FallingKickEnd : HeelKick
    {
        public override void OnEnter()
        {
            swing = "land";
            sEffect = BayoAssets.falle;
            fEffect = BayoArtVFX.fallef;
            eEffect = BayoArtVFX.fallee;
            if (isAuthority) EffectManager.SimpleMuzzleFlash(BayoAssets.slam, gameObject, muzzleString, true);
            base.OnEnter();
            duration = 0.85f;
            upForce = 8 * Vector3.up;
            attackStartPercentTime = 0f;
            earlyExit = 0.2f;
            hitboxGroupName = "FallHitbox";
            PlayAnimation("Body", "FallKickExit", "Slash.playbackRate", duration);

        }
    }
}
