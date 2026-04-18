using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using RaceForTheCure.Sandbox;
using RaceForTheCure.Input;

namespace RaceForTheCure.Tests.Sandbox
{
    [TestFixture]
    public class RestartTriggerTests
    {
        private const BindingFlags _PRIVATE_INSTANCE = BindingFlags.NonPublic | BindingFlags.Instance;

        private GameObject _gameObject;
        private RestartTrigger _trigger;
        private InputChannel _channel;

        [SetUp]
        public void SetUp()
        {
            _channel = ScriptableObject.CreateInstance<InputChannel>();

            _gameObject = new GameObject("TestRestartTrigger");
            _gameObject.SetActive(false);
            _trigger = _gameObject.AddComponent<RestartTrigger>();
            SetChannelField(_channel);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_gameObject);
            Object.DestroyImmediate(_channel);
        }

        [Test]
        public void Awake_WithChannelSet_LeavesInputEnabled()
        {
            _gameObject.SetActive(true);

            Assert.IsTrue(GetInputEnabled(), "Input should remain enabled when channel is present");
        }

        [Test]
        public void InputChannel_WithSerializedField_ReturnsThatInstance()
        {
            _gameObject.SetActive(true);

            PropertyInfo property = typeof(RestartTrigger).GetProperty("InputChannel", _PRIVATE_INSTANCE);
            InputChannel resolved = (InputChannel)property.GetValue(_trigger);

            Assert.AreSame(_channel, resolved, "Serialized field should take priority over SOLoader fallback");
        }

        private void SetChannelField(InputChannel channel)
        {
            FieldInfo field = typeof(RestartTrigger).GetField("_inputChannel", _PRIVATE_INSTANCE);
            field.SetValue(_trigger, channel);
        }

        private bool GetInputEnabled()
        {
            FieldInfo field = typeof(RestartTrigger).GetField("_inputEnabled", _PRIVATE_INSTANCE);
            return (bool)field.GetValue(_trigger);
        }
    }
}
