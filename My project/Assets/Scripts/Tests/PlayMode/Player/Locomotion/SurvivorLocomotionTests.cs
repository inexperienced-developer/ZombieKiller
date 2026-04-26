using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using RaceForTheCure.Input;
using RaceForTheCure.Player.Locomotion;

namespace RaceForTheCure.Tests.PlayMode.Player.Locomotion
{
    /// <summary>
    /// Test stub for PlayerInput. Overrides virtual properties with settable backing fields.
    /// </summary>
    public class TestPlayerInput : PlayerInput
    {
        public Vector2 MoveValue;
        public Vector2 LookValue;
        public bool JumpValue;
        public bool CrouchValue;
        public bool WalkValue;

        public override Vector2 Move => MoveValue;
        public override Vector2 Look => LookValue;
        public override bool Jump => JumpValue;
        public override bool Crouch => CrouchValue;
        public override bool Walk => WalkValue;
    }

    [TestFixture]
    public class SurvivorLocomotionTests
    {
        private const int ceiling_layer = 31;
        private readonly List<GameObject> _createdObjects = new List<GameObject>();

        [TearDown]
        public void TearDown()
        {
            foreach (GameObject go in _createdObjects)
            {
                if (go != null) Object.DestroyImmediate(go);
            }
            _createdObjects.Clear();
        }

        [UnityTest]
        public IEnumerator SurvivorLocomotion_NoInput_StateIsIdle()
        {
            (SurvivorLocomotion loco, TestPlayerInput input, CharacterController cc) = CreatePlayer();
            yield return null;
            yield return new WaitForSeconds(0.1f);

            Assert.AreEqual(MovementState.Idle, loco.State);
            float horizSpeed = new Vector3(cc.velocity.x, 0f, cc.velocity.z).magnitude;
            Assert.Less(horizSpeed, 0.1f, "Horizontal speed should be ~0 with no input");
        }

        [UnityTest]
        public IEnumerator SurvivorLocomotion_MoveInputOnly_StateIsRunning_ReachesRunSpeed()
        {
            (SurvivorLocomotion loco, TestPlayerInput input, CharacterController cc) = CreatePlayer();
            input.MoveValue = new Vector2(0f, 1f);
            yield return new WaitForSeconds(0.2f);

            Assert.AreEqual(MovementState.Running, loco.State);
            float horizSpeed = new Vector3(cc.velocity.x, 0f, cc.velocity.z).magnitude;
            Assert.That(horizSpeed, Is.EqualTo(6.0f).Within(0.3f), $"Run speed should reach ~6.0 m/s (got {horizSpeed})");
        }

        [UnityTest]
        public IEnumerator SurvivorLocomotion_WalkHeld_StateIsWalking_ReachesWalkSpeed()
        {
            (SurvivorLocomotion loco, TestPlayerInput input, CharacterController cc) = CreatePlayer();
            input.MoveValue = new Vector2(0f, 1f);
            input.WalkValue = true;
            yield return new WaitForSeconds(0.2f);

            Assert.AreEqual(MovementState.Walking, loco.State);
            float horizSpeed = new Vector3(cc.velocity.x, 0f, cc.velocity.z).magnitude;
            Assert.That(horizSpeed, Is.EqualTo(2.4f).Within(0.12f), $"Walk speed should reach ~2.4 m/s (got {horizSpeed})");
        }

        [UnityTest]
        public IEnumerator SurvivorLocomotion_CrouchHeld_NoMove_StateIsCrouching_LowerHeight()
        {
            (SurvivorLocomotion loco, TestPlayerInput input, CharacterController cc) = CreatePlayer();
            Transform cam = loco.GetComponentInChildren<Camera>().transform;
            input.CrouchValue = true;
            yield return new WaitForSeconds(0.2f);

            Assert.AreEqual(MovementState.Crouching, loco.State);
            Assert.That(cc.height, Is.EqualTo(0.9f).Within(0.01f), $"CharacterController.height should be ~0.9 (got {cc.height})");
            Assert.That(cam.localPosition.y, Is.EqualTo(0.75f).Within(0.01f), $"Camera local Y should be ~0.75 (got {cam.localPosition.y})");
        }

        [UnityTest]
        public IEnumerator SurvivorLocomotion_CrouchHeld_WithMove_StateIsCrouchMoving_UsesCrouchSpeed()
        {
            (SurvivorLocomotion loco, TestPlayerInput input, CharacterController cc) = CreatePlayer();
            input.CrouchValue = true;
            input.MoveValue = new Vector2(0f, 1f);
            yield return new WaitForSeconds(0.25f);

            Assert.AreEqual(MovementState.CrouchMoving, loco.State);
            float horizSpeed = new Vector3(cc.velocity.x, 0f, cc.velocity.z).magnitude;
            Assert.That(horizSpeed, Is.EqualTo(1.5f).Within(0.1f), $"Crouch-move speed should reach ~1.5 m/s (got {horizSpeed})");
        }

        [UnityTest]
        public IEnumerator SurvivorLocomotion_CrouchTransition_CompletesUnder150ms()
        {
            (SurvivorLocomotion loco, TestPlayerInput input, CharacterController cc) = CreatePlayer();
            yield return null;

            input.CrouchValue = true;
            float startTime = Time.time;
            float deadline = startTime + 0.15f;
            bool reached = false;
            while (Time.time <= deadline + 0.01f)
            {
                if (Mathf.Abs(cc.height - 0.9f) < 0.01f)
                {
                    reached = true;
                    break;
                }
                yield return null;
            }

            Assert.IsTrue(reached, $"Crouch transition should complete under 150ms (final height={cc.height})");
        }

        [UnityTest]
        public IEnumerator SurvivorLocomotion_StandUp_BlockedByCeiling_StaysCrouched()
        {
            (SurvivorLocomotion loco, TestPlayerInput input, CharacterController cc) = CreatePlayer();
            input.CrouchValue = true;
            yield return new WaitForSeconds(0.2f);
            Assert.AreEqual(0.9f, cc.height, 0.01f, "Should be crouched before ceiling test");

            // Ceiling 1.2 m above player on Layer 31
            GameObject ceiling = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ceiling.name = "Ceiling";
            ceiling.transform.position = loco.transform.position + new Vector3(0f, 1.2f, 0f);
            ceiling.transform.localScale = new Vector3(2f, 0.1f, 2f);
            ceiling.layer = ceiling_layer;
            _createdObjects.Add(ceiling);
            yield return null;

            input.CrouchValue = false;
            yield return new WaitForSeconds(0.25f);

            Assert.That(cc.height, Is.EqualTo(0.9f).Within(0.05f), $"Should remain crouched height (got {cc.height})");
            Assert.That(loco.State, Is.EqualTo(MovementState.Crouching).Or.EqualTo(MovementState.CrouchMoving));
        }

        [UnityTest]
        public IEnumerator SurvivorLocomotion_StandUp_AllowedWhenHeadroomClear()
        {
            (SurvivorLocomotion loco, TestPlayerInput input, CharacterController cc) = CreatePlayer();
            input.CrouchValue = true;
            yield return new WaitForSeconds(0.2f);
            Assert.AreEqual(0.9f, cc.height, 0.01f);

            input.CrouchValue = false;
            yield return new WaitForSeconds(0.2f);

            Assert.That(cc.height, Is.EqualTo(1.8f).Within(0.05f), $"Height should return to 1.8 (got {cc.height})");
            Assert.That(loco.State, Is.Not.EqualTo(MovementState.Crouching));
            Assert.That(loco.State, Is.Not.EqualTo(MovementState.CrouchMoving));
        }

        [UnityTest]
        public IEnumerator SurvivorLocomotion_InputReleased_DeceleratesToZero_NoOvershoot()
        {
            (SurvivorLocomotion loco, TestPlayerInput input, CharacterController cc) = CreatePlayer();
            input.MoveValue = new Vector2(0f, 1f);
            yield return new WaitForSeconds(0.2f);

            input.MoveValue = Vector2.zero;
            float endTime = Time.time + 0.2f;
            float minForwardSpeed = float.MaxValue;
            while (Time.time < endTime)
            {
                yield return null;
                float forwardSpeed = Vector3.Dot(cc.velocity, loco.transform.forward);
                if (forwardSpeed < minForwardSpeed) minForwardSpeed = forwardSpeed;
                Assert.GreaterOrEqual(forwardSpeed, -0.05f, "Velocity should not reverse past zero (no overshoot)");
            }
            float finalHoriz = new Vector3(cc.velocity.x, 0f, cc.velocity.z).magnitude;
            Assert.Less(finalHoriz, 0.1f, $"Should decelerate to ~0 (got {finalHoriz})");
        }

        [UnityTest]
        public IEnumerator SurvivorLocomotion_WalkPressedMidRun_DeceleratesToWalkSpeed()
        {
            (SurvivorLocomotion loco, TestPlayerInput input, CharacterController cc) = CreatePlayer();
            input.MoveValue = new Vector2(0f, 1f);
            yield return new WaitForSeconds(0.2f);

            input.WalkValue = true;
            List<float> samples = new List<float>();
            float endTime = Time.time + 0.2f;
            while (Time.time < endTime)
            {
                yield return null;
                samples.Add(new Vector3(cc.velocity.x, 0f, cc.velocity.z).magnitude);
            }

            float finalSpeed = samples[samples.Count - 1];
            Assert.That(finalSpeed, Is.EqualTo(2.4f).Within(0.12f), $"Should reach walk speed (got {finalSpeed})");
            Assert.AreEqual(MovementState.Walking, loco.State);

            // Verify multiple intermediate frames show decrease (no single-frame snap)
            int decreasingFrames = 0;
            for (int i = 1; i < samples.Count; i++)
            {
                if (samples[i] > 2.5f && samples[i] < samples[i - 1] - 0.001f) decreasingFrames++;
            }
            Assert.GreaterOrEqual(decreasingFrames, 3, "Speed must decrease across multiple intermediate frames (no single-frame snap)");
        }

        [UnityTest]
        public IEnumerator SurvivorLocomotion_WalkReleasedMidWalk_AcceleratesBackToRunSpeed()
        {
            (SurvivorLocomotion loco, TestPlayerInput input, CharacterController cc) = CreatePlayer();
            input.MoveValue = new Vector2(0f, 1f);
            input.WalkValue = true;
            yield return new WaitForSeconds(0.2f);

            input.WalkValue = false;
            yield return new WaitForSeconds(0.2f);

            float finalSpeed = new Vector3(cc.velocity.x, 0f, cc.velocity.z).magnitude;
            Assert.That(finalSpeed, Is.EqualTo(6.0f).Within(0.3f), $"Should accelerate to run speed (got {finalSpeed})");
            Assert.AreEqual(MovementState.Running, loco.State);
        }

        [UnityTest]
        public IEnumerator SurvivorLocomotion_WalkAndCrouchBothHeld_CrouchWins()
        {
            (SurvivorLocomotion loco, TestPlayerInput input, CharacterController cc) = CreatePlayer();
            input.MoveValue = new Vector2(0f, 1f);
            input.WalkValue = true;
            input.CrouchValue = true;
            yield return new WaitForSeconds(0.25f);

            Assert.AreEqual(MovementState.CrouchMoving, loco.State);
            float horizSpeed = new Vector3(cc.velocity.x, 0f, cc.velocity.z).magnitude;
            Assert.That(horizSpeed, Is.EqualTo(1.5f).Within(0.1f), $"Crouch should win — speed should be 1.5 (got {horizSpeed})");
        }

        [UnityTest]
        public IEnumerator SurvivorLocomotion_Gravity_OnFlatGround_NoAccumulatedFallVelocity()
        {
            (SurvivorLocomotion loco, TestPlayerInput input, CharacterController cc) = CreatePlayer();
            yield return null;
            float startY = loco.transform.position.y;
            yield return new WaitForSeconds(0.5f);

            float deltaY = Mathf.Abs(loco.transform.position.y - startY);
            Assert.Less(deltaY, 0.05f, $"Vertical position should not drift on flat ground (delta={deltaY})");
        }

        [UnityTest]
        public IEnumerator SurvivorLocomotion_Gravity_OffEdge_Falls()
        {
            (SurvivorLocomotion loco, TestPlayerInput input, CharacterController cc) = CreatePlayer(spawnHeight: 2f, withGround: false);
            yield return null;
            float startY = loco.transform.position.y;
            yield return new WaitForSeconds(0.4f);

            float fallDist = startY - loco.transform.position.y;
            Assert.Greater(fallDist, 0.5f, $"Should fall at least 0.5 m in 0.4s (got {fallDist})");
        }

        [UnityTest]
        public IEnumerator SurvivorLocomotion_DiagonalInput_DoesNotExceedTopSpeed()
        {
            (SurvivorLocomotion loco, TestPlayerInput input, CharacterController cc) = CreatePlayer();
            input.MoveValue = new Vector2(1f, 1f);
            yield return new WaitForSeconds(0.25f);

            float horizSpeed = new Vector3(cc.velocity.x, 0f, cc.velocity.z).magnitude;
            Assert.LessOrEqual(horizSpeed, 6.05f, $"Diagonal speed should not exceed run speed (got {horizSpeed})");
        }

        [Test]
        public void SurvivorLocomotion_StateIsPubliclyReadable_EveryFrame()
        {
            PropertyInfo prop = typeof(SurvivorLocomotion).GetProperty("State");
            Assert.IsNotNull(prop, "State property must exist");
            Assert.IsTrue(prop.CanRead, "State property must be readable");
            Assert.IsTrue(prop.GetGetMethod().IsPublic, "State getter must be public");
            Assert.AreEqual(typeof(MovementState), prop.PropertyType);
        }

        // -- helpers --

        private (SurvivorLocomotion, TestPlayerInput, CharacterController) CreatePlayer(float spawnHeight = 0f, bool withGround = true)
        {
            if (withGround) CreateGround();

            GameObject go = new GameObject("TestPlayer");
            go.transform.position = new Vector3(0f, spawnHeight + 0.01f, 0f);
            CharacterController cc = go.AddComponent<CharacterController>();
            cc.height = 1.8f;
            cc.center = new Vector3(0f, 0.9f, 0f);
            cc.radius = 0.3f;
            cc.skinWidth = 0.02f;

            // Camera child
            GameObject camGo = new GameObject("MainCamera");
            camGo.transform.SetParent(go.transform, false);
            camGo.transform.localPosition = new Vector3(0f, 1.65f, 0f);
            camGo.AddComponent<Camera>();

            TestPlayerInput input = go.AddComponent<TestPlayerInput>();
            SurvivorLocomotion loco = go.AddComponent<SurvivorLocomotion>();
            typeof(SurvivorLocomotion).GetField("_input", BindingFlags.NonPublic | BindingFlags.Instance).SetValue(loco, input);
            typeof(SurvivorLocomotion).GetField("_cameraTransform", BindingFlags.NonPublic | BindingFlags.Instance).SetValue(loco, camGo.transform);

            _createdObjects.Add(go);
            return (loco, input, cc);
        }

        private void CreateGround()
        {
            GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ground.name = "Ground";
            ground.transform.position = new Vector3(0f, -0.5f, 0f);
            ground.transform.localScale = new Vector3(20f, 1f, 20f);
            _createdObjects.Add(ground);
        }
    }
}
