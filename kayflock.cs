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
           
            bool leftJoystickClick = SteamVR_Actions.gorillaTag_LeftJoystickClick.state;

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
        
        private static float moveSpeed = 0.47f;  // speed multiplier changeable value max is 0.75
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
            
            Movement.velocity ??= GorillaTagger.Instance.rigidbody.linearVelocity * moveSpeed;
            Movement.keepVelocityUntil ??= Time.time + 0.5f;

            if (Time.time < Movement.keepVelocityUntil)
            {
                GorillaTagger.Instance.rigidbody.linearVelocity = Movement.velocity.Value;
            }

            Movement.longJumpPower ??=
                GTVector3Extensions.X_Z(
                    GorillaTagger.Instance.rigidbody.linearVelocity *
                    Movement.playspaceAbusePower * moveSpeed
                );

            GTPlayer.Instance.transform.position += Movement.longJumpPower.Value;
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
