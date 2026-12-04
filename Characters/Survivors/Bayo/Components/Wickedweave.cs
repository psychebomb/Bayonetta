using BayoMod.Survivors.Bayo;
using BayoMod.Survivors.Bayo.Components;
using RoR2;
using RoR2.EntityLogic;
using RoR2.Projectile;
using UnityEngine;

namespace BayoMod.Modules.Components
{
    public class WickedWeave : MonoBehaviour
    {
        public float startTime = 0.32f;
        //public float startTiling = 1f;
        public float hitboxEnd = 1.12f;
        private Timer timer;
        private ProjectileOverlapAttack poa;
        private ShakeEmitter shakeEmitter;

        private string sound = "weave";
        private string esound = "elecweave";
        private string fsound = "fireweave";

        private bool fired = false;

        public enum HandType
        {
            regular,
            fire,
            elec,

        }
        public HandType handType = HandType.regular;
        //private int id = 0;

        void Start()
        {
            poa = GetComponent<ProjectileOverlapAttack>();
            timer = GetComponent<Timer>();
            shakeEmitter = GetComponent<ShakeEmitter>();
            shakeEmitter.enabled = false;
            //id = mat.GetTexturePropertyNameIDs()[0];
            poa.enabled = false;

            switch (handType)
            {
                case HandType.fire:
                    sound = fsound;
                    break;
                case HandType.elec:
                    sound = esound;
                    break;
            }
        }

        // Update is called once per frame
        void Update()
        {
            if (timer.stopwatch >= startTime && timer.stopwatch <= hitboxEnd)
            {
                if (!fired)
                {
                    fired = true;
                    Util.PlaySound(sound, this.gameObject);
                }
                poa.enabled = true;
                shakeEmitter.enabled = true;
            }

            if (timer.stopwatch > hitboxEnd)
            {
                poa.enabled = false;
            }
        }
    }
}
