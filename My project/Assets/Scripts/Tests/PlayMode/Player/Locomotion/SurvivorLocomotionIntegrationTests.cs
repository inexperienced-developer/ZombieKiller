using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.TestTools;
using RaceForTheCure.Input;
using RaceForTheCure.Player;
using RaceForTheCure.Player.Locomotion;
using RaceForTheCure.Sandbox;
using PlayerInput = RaceForTheCure.Input.PlayerInput;

namespace RaceForTheCure.Tests.PlayMode.Player.Locomotion
{
    [TestFixture]
    public class SurvivorLocomotionIntegrationTests : InputTestFixture
    {
        private const int ceiling_layer = 31;

        private readonly List<GameObject> _createdObjects = new List<GameObject>();
        private readonly List<ScriptableObject> _createdSOs = new List<ScriptableObject>();
        private Keyboard _keyboard;

        public override void Setup()
        {
            base.Setup();
            _keyboard = InputSystem.AddDevice<Keyboard>();
        }

        public override void TearDown()
        {
            // Clean up clones spawned by SurvivorSpawner
            foreach (GameObject go in Object.FindObjectsByType<GameObject>(FindObjectsSortMode.None))
            {
                if (go != null && go.name.Contains("(Clone)")) Object.DestroyImmediate(go);
            }

            foreach (GameObject go in _createdObjects)
            {
                if (go != null) Object.DestroyImmediate(go);
            }
            _createdObjects.Clear();

            foreach (ScriptableObject so in _createdSOs)
            {
                if (so != null) Object.DestroyImmediate(so);
            }
            _createdSOs.Clear();
            base.TearDown();
        }

        [UnityTest]
        public IEnumerator SpawnedPlayer_RespondsToSyntheticInput_RunsForward()
        {
            yield return SpawnPlayerAtAnchor(Vector3.zero);
            GameObject playerInstance = _spawnedPlayer;
            SurvivorLocomotion loco = playerInstance.GetComponent<SurvivorLocomotion>();

            Vector3 startPos = playerInstance.transform.position;
            Press(_keyboard.wKey);

            float endTime = Time.time + 0.3f;
            MovementState observedRunning = MovementState.Idle;
            while (Time.time < endTime)
            {
                yield return null;
                if (loco.State == MovementState.Running) observedRunning = loco.State;
            }
            Release(_keyboard.wKey);

            float forwardDist = Vector3.Distance(playerInstance.transform.position, startPos);
            Assert.Greater(forwardDist, 1.5f, $"Player should move at least 1.5 m forward (got {forwardDist})");
            Assert.AreEqual(MovementState.Running, observedRunning,
                "State should have been Running at some point while W was held");
        }

        [UnityTest]
        public IEnumerator SpawnedPlayer_WalkPressThenRelease_TransitionsRunningToWalkingAndBack()
        {
            yield return SpawnPlayerAtAnchor(Vector3.zero);
            GameObject playerInstance = _spawnedPlayer;
            SurvivorLocomotion loco = playerInstance.GetComponent<SurvivorLocomotion>();
            CharacterController cc = playerInstance.GetComponent<CharacterController>();

            Press(_keyboard.wKey);
            yield return new WaitForSeconds(0.2f);
            Assert.AreEqual(MovementState.Running, loco.State, "Should be Running before LeftShift");
            float runSpeed = new Vector3(cc.velocity.x, 0f, cc.velocity.z).magnitude;
            Assert.That(runSpeed, Is.EqualTo(6.0f).Within(0.5f));

            Press(_keyboard.leftShiftKey);
            yield return new WaitForSeconds(0.25f);
            Assert.AreEqual(MovementState.Walking, loco.State, "Should be Walking while LeftShift held");
            float walkSpeed = new Vector3(cc.velocity.x, 0f, cc.velocity.z).magnitude;
            Assert.That(walkSpeed, Is.EqualTo(2.4f).Within(0.3f));

            Release(_keyboard.leftShiftKey);
            yield return new WaitForSeconds(0.25f);
            Assert.AreEqual(MovementState.Running, loco.State, "Should be Running again after LeftShift released");
            float runSpeed2 = new Vector3(cc.velocity.x, 0f, cc.velocity.z).magnitude;
            Assert.That(runSpeed2, Is.EqualTo(6.0f).Within(0.5f));

            Release(_keyboard.wKey);
        }

        [UnityTest]
        public IEnumerator SpawnedPlayer_CrouchUnderCeiling_BlocksStandUp_EndToEnd()
        {
            yield return SpawnPlayerAtAnchor(Vector3.zero);
            GameObject playerInstance = _spawnedPlayer;
            SurvivorLocomotion loco = playerInstance.GetComponent<SurvivorLocomotion>();
            CharacterController cc = playerInstance.GetComponent<CharacterController>();

            // Place ceiling 1.2 m above the spawn position
            GameObject ceiling = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ceiling.name = "Ceiling";
            ceiling.transform.position = playerInstance.transform.position + new Vector3(0f, 1.2f, 0f);
            ceiling.transform.localScale = new Vector3(2f, 0.1f, 2f);
            ceiling.layer = ceiling_layer;
            _createdObjects.Add(ceiling);
            yield return null;

            Press(_keyboard.leftCtrlKey);
            yield return new WaitForSeconds(0.2f);
            Assert.That(cc.height, Is.EqualTo(0.9f).Within(0.05f), "Should be crouched");

            Release(_keyboard.leftCtrlKey);
            yield return new WaitForSeconds(0.25f);
            Assert.That(cc.height, Is.EqualTo(0.9f).Within(0.05f), "Should remain crouched under ceiling");

            // Move player out from under ceiling (manually move ceiling away to simulate walking out)
            ceiling.transform.position += new Vector3(50f, 0f, 0f);
            yield return new WaitForSeconds(0.25f);
            Assert.That(cc.height, Is.EqualTo(1.8f).Within(0.05f), "Should stand up once headroom is clear");
        }

        [UnityTest]
        public IEnumerator SpawnedPlayer_CameraFollowsCrouchHeight_EndToEnd()
        {
            yield return SpawnPlayerAtAnchor(Vector3.zero);
            GameObject playerInstance = _spawnedPlayer;

            Camera cam = playerInstance.GetComponentInChildren<Camera>();
            Assert.IsNotNull(cam, "Player must have a Camera child");
            Transform camT = cam.transform;
            Assert.That(camT.localPosition.y, Is.EqualTo(1.65f).Within(0.05f), $"Camera local Y should start at 1.65 (got {camT.localPosition.y})");

            Press(_keyboard.leftCtrlKey);
            yield return new WaitForSeconds(0.2f);
            Assert.That(camT.localPosition.y, Is.EqualTo(0.75f).Within(0.01f), $"Camera local Y should reach 0.75 after crouch (got {camT.localPosition.y})");

            Release(_keyboard.leftCtrlKey);
        }

        // -- helpers --

        private GameObject _spawnedPlayer;

        private IEnumerator SpawnPlayerAtAnchor(Vector3 anchorPos)
        {
            // Ground
            GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ground.name = "Ground";
            ground.transform.position = anchorPos + new Vector3(0f, -0.5f, 0f);
            ground.transform.localScale = new Vector3(20f, 1f, 20f);
            _createdObjects.Add(ground);

            // Anchor
            GameObject anchorGo = new GameObject("IntegrationAnchor");
            anchorGo.transform.position = anchorPos + new Vector3(0f, 0.1f, 0f);
            anchorGo.transform.rotation = Quaternion.identity;
            anchorGo.AddComponent<SurvivorSpawnAnchor>();
            _createdObjects.Add(anchorGo);

            // Build the player prefab in code (mirrors Player.prefab assembly)
            GameObject prefab = BuildPlayerPrefab();
            prefab.SetActive(false); // template — don't tick

            // Spawner runs Start on next frame and instantiates the prefab.
            GameObject spawnerGo = new GameObject("IntegrationSpawner");
            SurvivorSpawner spawner = spawnerGo.AddComponent<SurvivorSpawner>();
            typeof(SurvivorSpawner).GetField("_playerPrefab", BindingFlags.NonPublic | BindingFlags.Instance).SetValue(spawner, prefab);
            _createdObjects.Add(spawnerGo);

            // Yield until the spawner has run Start and the clone exists
            yield return null;

            GameObject clone = null;
            foreach (GameObject go in Object.FindObjectsByType<GameObject>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (go != null && go.name.Contains("(Clone)"))
                {
                    clone = go;
                    break;
                }
            }
            Assert.IsNotNull(clone, "SurvivorSpawner should have spawned a player clone");
            clone.SetActive(true);
            _spawnedPlayer = clone;
        }

        private GameObject BuildPlayerPrefab()
        {
            GameObject prefab = new GameObject("PrefabSrc");
            prefab.transform.position = new Vector3(0f, -1000f, 0f); // off-screen template

            CharacterController cc = prefab.AddComponent<CharacterController>();
            cc.height = 1.8f;
            cc.center = new Vector3(0f, 0.9f, 0f);
            cc.radius = 0.3f;
            cc.skinWidth = 0.02f;

            GameObject camGo = new GameObject("MainCamera");
            camGo.transform.SetParent(prefab.transform, false);
            camGo.transform.localPosition = new Vector3(0f, 1.65f, 0f);
            camGo.AddComponent<Camera>();

            // Real PlayerInput with a fresh InputChannel
            InputChannel channel = ScriptableObject.CreateInstance<InputChannel>();
            channel.name = "IntegrationInputChannel";
            _createdSOs.Add(channel);
            // Force initialization so synthetic key events resolve
            var _ = channel.Player.Walk;

            PlayerInput pi = prefab.AddComponent<PlayerInput>();
            typeof(PlayerInput).GetField("_inputChannel", BindingFlags.NonPublic | BindingFlags.Instance).SetValue(pi, channel);

            // Leave _input and _cameraTransform null — Awake() resolves them via GetComponent fallbacks
            // so that the CLONE picks up its OWN PlayerInput and Camera child, not the prefab template's.
            prefab.AddComponent<SurvivorLocomotion>();

            _createdObjects.Add(prefab);
            return prefab;
        }
    }
}
