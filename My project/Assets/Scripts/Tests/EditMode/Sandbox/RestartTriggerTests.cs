using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using RaceForTheCure.Sandbox;

namespace RaceForTheCure.Tests.Sandbox
{
    [TestFixture]
    public class RestartTriggerTests
    {
        private GameObject _gameObject;
        private RestartTrigger _trigger;

        [SetUp]
        public void SetUp()
        {
            _gameObject = new GameObject("TestRestartTrigger");
            _trigger = _gameObject.AddComponent<RestartTrigger>();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_gameObject);
        }

        [Test]
        public void RestartKey_Default_IsF5()
        {
            Assert.AreEqual(KeyCode.F5, _trigger.RestartKey);
        }

        [Test]
        public void RestartKey_Serialized_CanBeChanged()
        {
            FieldInfo field = typeof(RestartTrigger).GetField(
                "_restartKey",
                BindingFlags.NonPublic | BindingFlags.Instance);

            field.SetValue(_trigger, KeyCode.F6);

            Assert.AreEqual(KeyCode.F6, _trigger.RestartKey);
        }
    }
}
