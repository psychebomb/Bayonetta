using BayoMod.Modules;
using RoR2;
using RoR2.SurvivorMannequins;
using System.Reflection;
using UnityEngine;
public class RandomAnimSelect : MonoBehaviour
{
    public Animator animator;
    private bool sounded = false;
    uint skinIndex;

    void Start()
    {
        animator = this.gameObject.GetComponent<Animator>();
        int randomInt = Random.Range(0, 4);
        if (animator) animator.SetInteger("rand", randomInt);

        SurvivorMannequinSlotController slotController = this.gameObject.transform.parent.GetComponent<SurvivorMannequinSlotController>();
        Loadout loadout = slotController.currentLoadout;

        BodyIndex bayoIndex = BodyCatalog.FindBodyIndex("BayoBody");
        skinIndex = loadout.bodyLoadoutManager.GetSkinIndex(bayoIndex);
    }

    void Update()
    {
        if (!sounded)
        {
            sounded = true;
            if ((Config.defaultVoice.Value && skinIndex > 0) || (Config.artVoice.Value && skinIndex == 0))
            {
                Util.PlaySound("select", this.gameObject);
            }
            else
            {
                Util.PlaySound("selecta", this.gameObject);
            }

        }

    }
}
