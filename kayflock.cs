using BepInEx;
using UnityEngine;
using GorillaLocomotion;
using Valve.VR;

namespace Kayflock
{
    [BepInPlugin("kayflock.tech", "Kayflock Tech", "1.0.0")]
    public class KayflockPlugin : BaseUnityPlugin
    {
        private void Update()
        {
           
            bool leftJoystickClick = SteamVR_Actions.gorillaTag_LeftJoystickClick.state || UnityInput.Current.GetKey(KeyCode.E);

            if (leftJoystickClick)
            {
                KayflockTechLogic.Run();
            }
            else
            {
                KayflockTechLogic.Reset();
            }
        }
    }

    public static class KayflockTechLogic
    {
        
        private static float moveSpeed = 9f;  // speed multiplier changeable value max is nothing but recommended is 9.56f
        private static float handLerpSpeed = 6f; 

        public static void Run()
        {
            PlayspaceAbuse();
            SpazHands();
        }

        public static void Reset()
        {
            Movement.longJumpPower = null;
            Movement.velocity = null;
            Movement.keepVelocityUntil = null;

            if (VRRig.LocalRig != null)
                VRRig.LocalRig.enabled = true;
        }

        private static void PlayspaceAbuse()
        {
            if(SteamVR_Actions.gorillaTag_LeftJoystickClick.state || UnityInput.Current.GetKey(KeyCode.E))
                {
                GorillaLocomotion.GTPlayer.Instance.transform.position += GorillaLocomotion.GTPlayer.Instance.bodyCollider.transform.forward * moveSpeed * Time.deltaTime;
            }
        }

        private static void SpazHands()
        {
            if (VRRig.LocalRig == null) return;

            VRRig.LocalRig.enabled = false;

            
            VRRig.LocalRig.transform.position =
                GorillaTagger.Instance.bodyCollider.transform.position + Vector3.up * 0.15f;

            VRRig.LocalRig.transform.rotation =
                GorillaTagger.Instance.bodyCollider.transform.rotation;

            VRRig.LocalRig.head.rigTarget.transform.rotation =
                GorillaTagger.Instance.headCollider.transform.rotation;

            
            VRRig.LocalRig.leftHand.rigTarget.transform.rotation =
                Quaternion.Slerp(
                    VRRig.LocalRig.leftHand.rigTarget.transform.rotation,
                    RandomRotation(10f), 
                    Time.deltaTime * handLerpSpeed
                );

            VRRig.LocalRig.rightHand.rigTarget.transform.rotation =
                Quaternion.Slerp(
                    VRRig.LocalRig.rightHand.rigTarget.transform.rotation,
                    RandomRotation(10f),
                    Time.deltaTime * handLerpSpeed
                );


            VRRig.LocalRig.leftHand.rigTarget.transform.position =
                Vector3.Lerp(
                    VRRig.LocalRig.leftHand.rigTarget.transform.position,
                    GorillaTagger.Instance.leftHandTransform.position +
                    VRRig.LocalRig.leftHand.rigTarget.transform.forward * 2f,
                    Time.deltaTime * handLerpSpeed
                );

            VRRig.LocalRig.rightHand.rigTarget.transform.position =
                Vector3.Lerp(
                    VRRig.LocalRig.rightHand.rigTarget.transform.position,
                    GorillaTagger.Instance.rightHandTransform.position +
                    VRRig.LocalRig.rightHand.rigTarget.transform.forward * 2f,
                    Time.deltaTime * handLerpSpeed
                );
        }

    
        private static Quaternion RandomRotation(float maxAngle)
        {
            return Quaternion.Euler(
                Random.Range(-maxAngle, maxAngle),
                Random.Range(-maxAngle, maxAngle),
                Random.Range(-maxAngle, maxAngle)
            );
        }
    }
}
