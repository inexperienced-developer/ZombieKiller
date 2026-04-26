using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.TestTools;
using RaceForTheCure.Input;
using PlayerInput = RaceForTheCure.Input.PlayerInput;

namespace RaceForTheCure.Tests.PlayMode.Player.Input
{
    [TestFixture]
    public class PlayerInputTests : InputTestFixture
    {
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
        public IEnumerator PlayerInput_Walk_DefaultsToFalse()
        {
            PlayerInput input = CreatePlayerInput();
            yield return null;

            Assert.IsFalse(input.Walk, "Walk should default to false with no input asserted");
        }

        [UnityTest]
        public IEnumerator PlayerInput_Walk_WhenWalkPressed_ReturnsTrue()
        {
            PlayerInput input = CreatePlayerInput();
            yield return null;

            Press(_keyboard.leftShiftKey);
            yield return null;

            Assert.IsTrue(input.Walk, "Walk should be true while LeftShift is held");

            Release(_keyboard.leftShiftKey);
            yield return null;

            Assert.IsFalse(input.Walk, "Walk should return false the frame after release");
        }

        [UnityTest]
        public IEnumerator PlayerInput_Crouch_HoldSemantics_TrueWhileHeld()
        {
            PlayerInput input = CreatePlayerInput();
            yield return null;

            Press(_keyboard.leftCtrlKey);
            yield return null;
            Assert.IsTrue(input.Crouch, "Crouch should be true on frame 1 of hold");

            yield return null;
            Assert.IsTrue(input.Crouch, "Crouch should remain true on frame 2 of hold");

            yield return null;
            Assert.IsTrue(input.Crouch, "Crouch should remain true on frame 3 of hold (verifies hold semantics, not edge-trigger)");

            Release(_keyboard.leftCtrlKey);
        }

        [UnityTest]
        public IEnumerator PlayerInput_Crouch_FalseAfterRelease()
        {
            PlayerInput input = CreatePlayerInput();
            yield return null;

            Press(_keyboard.leftCtrlKey);
            yield return null;
            Assert.IsTrue(input.Crouch);

            Release(_keyboard.leftCtrlKey);
            yield return null;

            Assert.IsFalse(input.Crouch, "Crouch should be false on the very next frame after release");
        }

        // -- helpers --

        private PlayerInput CreatePlayerInput()
        {
            InputChannel channel = ScriptableObject.CreateInstance<InputChannel>();
            channel.name = "TestInputChannel";
            _createdSOs.Add(channel);

            // Force initialization of the underlying PlayerInputActions so synthetic events resolve
            _ = channel.Player.Walk;

            GameObject go = new GameObject("TestPlayer");
            PlayerInput input = go.AddComponent<PlayerInput>();
            typeof(PlayerInput).GetField("_inputChannel", BindingFlags.NonPublic | BindingFlags.Instance).SetValue(input, channel);
            _createdObjects.Add(go);
            return input;
        }
    }
}
