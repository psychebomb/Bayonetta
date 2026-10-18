using BayoMod.Survivors.Bayo;
using R2API.Networking.Interfaces;
using RoR2;
using System;
using UnityEngine;
using UnityEngine.Networking;
using BayoMod.Characters.Survivors.Bayo.SkillStates;
using BayoMod.Characters.Survivors.Bayo.SkillStates.ClimaxStates;
using BayoMod.Characters.Survivors.Bayo.Components;
using BayoMod.Characters.Survivors.Bayo.SkillStates.PunishStates;

namespace BayoMod.Modules.Components
{
    internal class SetFreezeOnBodyRequest : INetMessage
    {
        NetworkInstanceId netID;
        float duration;
        bool spin = false;
        CharacterBody bayoBody;
        GameObject bayoObj;

        public SetFreezeOnBodyRequest()
        {

        }

        public SetFreezeOnBodyRequest(NetworkInstanceId netID, float duration)
        {
            this.netID = netID;
            this.duration = duration;
            this.bayoObj = null;
        }

        public SetFreezeOnBodyRequest(NetworkInstanceId netID, float duration, bool spinning, GameObject bayoObj)
        {
            this.netID = netID;
            this.duration = duration;
            this.spin = spinning;
            this.bayoObj = bayoObj;
        }

        public void Deserialize(NetworkReader reader)
        {
            netID = reader.ReadNetworkId();
            duration = reader.ReadSingle();
            spin = reader.ReadBoolean();
            bayoObj = reader.ReadGameObject();
        }

        public void Serialize(NetworkWriter writer)
        {
            writer.Write(netID);
            writer.Write(duration);
            writer.Write(spin);
            writer.Write(bayoObj);
        }

        public void OnReceived()
        {
            ForceFreezeState();
        }

        //Lots of checks in here.
        public void ForceFreezeState()
        {
            GameObject masterobject = Util.FindNetworkObject(netID);

            if (!masterobject)
            {
                Debug.Log("Specified GameObject not found!");
                return;
            }
            CharacterMaster charMaster = masterobject.GetComponent<CharacterMaster>();
            if (!charMaster)
            {
                Debug.Log("charMaster failed to locate");
                return;
            }

            if (!charMaster.hasEffectiveAuthority)
            {
                return;
            }

            GameObject bodyObject = charMaster.GetBodyObject();

            HealthComponent healthComponent = bodyObject.GetComponent<HealthComponent>();
            EntityStateMachine[] stateMachines = bodyObject.GetComponents<EntityStateMachine>();
            //"No statemachines?"
            if (!stateMachines[0])
            {
                Debug.LogWarning("StateMachine search failed! Wrong object?");
                return;
            }

            if (!healthComponent)
            {
                return;
            }

            foreach (EntityStateMachine stateMachine in stateMachines)
            {
                if (stateMachine.customName == "Body")
                {
                    foreach (Type blacklistType in BayoStaticValues.BLACKLIST_STATES)
                    {
                        if (stateMachine.state.GetType() == blacklistType)
                        {
                            return;
                        }

                    }

                    if (healthComponent.health > 0)
                    {
                        if (spin)
                        {
                            bayoBody = bayoObj.GetComponent<CharacterBody>();
                            if (!bayoBody)
                            {
                                Debug.Log("Failed to get bayobody");
                                return;
                            }
                            stateMachine.SetNextState(new EnemySpin
                            {
                                duration = this.duration,
                                bayoBody = this.bayoBody
                            });
                        }
                        else if( healthComponent.body.name.Contains("BayoBody"))  //Beautiful queen snap snap haha
                        {
                            masterobject.AddComponent<KissCountdown>();
                            stateMachine.SetNextState(new BayoFreeze { duration = this.duration });
                        }
                        /*
                        else
                        {
                            stateMachine.SetNextState(new EnemyFreeze { duration = this.duration });
                        }
                        */
                    }
                    return;
                }
            }
        }
    }
}