#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System.Reflection;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using RaceForTheCure.Sandbox;
using RaceForTheCure.Sandbox.Spawning;
using RaceForTheCure.Input;
using RaceForTheCure.ScriptableObjects.Sandbox;

namespace RaceForTheCure.Tests.PlayMode.Sandbox
{
    [TestFixture]
    public class SandboxDebugOverlayTests
    {
        private const BindingFlags _PRIVATE_INSTANCE = BindingFlags.NonPublic | BindingFlags.Instance;

        private GameObject _gameObject;
        private SandboxDebugOverlay _overlay;
        private SandboxDebugChannel _channel;
        private InputChannel _inputChannel;

        [SetUp]
        public void SetUp()
        {
            _channel = ScriptableObject.CreateInstance<SandboxDebugChannel>();
            _inputChannel = ScriptableObject.CreateInstance<InputChannel>();

            _gameObject = new GameObject("TestSandboxDebugOverlay");
            _gameObject.SetActive(false);
            _overlay = _gameObject.AddComponent<SandboxDebugOverlay>();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_gameObject);
            Object.DestroyImmediate(_channel);
            Object.DestroyImmediate(_inputChannel);
        }

        [Test]
        public void SandboxDebugOverlay_Awake_WithSerializedChannel_UsesIt()
        {
            LogAssert.Expect(LogType.Log, new Regex(@"\[SandboxDebug "));

            SetChannelField(_channel);
            SetInputChannelField(_inputChannel);
            _gameObject.SetActive(true);

            int received = 0;
            _channel.OnHordeRequested += size => received = size;

            InvokeRequestHorde(_overlay, 25);

            Assert.AreEqual(25, received);
        }

        [Test]
        public void SandboxDebugOverlay_DisabledState_UpdateAndOnGuiAreSafeNoOps()
        {
            SetChannelField(_channel);
            SetInputChannelField(_inputChannel);
            _gameObject.SetActive(true);

            FieldInfo enabledField = typeof(SandboxDebugOverlay).GetField("_enabled", _PRIVATE_INSTANCE);
            enabledField.SetValue(_overlay, false);

            Assert.DoesNotThrow(() =>
            {
                MethodInfo update = typeof(SandboxDebugOverlay).GetMethod("Update", _PRIVATE_INSTANCE);
                update?.Invoke(_overlay, null);
                MethodInfo onGui = typeof(SandboxDebugOverlay).GetMethod("OnGUI", _PRIVATE_INSTANCE);
                onGui?.Invoke(_overlay, null);
            });
        }

        [Test]
        public void SandboxDebugOverlay_RequestHorde_RaisesChannelEventWithSize()
        {
            LogAssert.Expect(LogType.Log, new Regex(@"\[SandboxDebug "));

            SetChannelField(_channel);
            SetInputChannelField(_inputChannel);
            _gameObject.SetActive(true);

            int received = 0;
            int callCount = 0;
            _channel.OnHordeRequested += size => { received = size; callCount++; };

            InvokeRequestHorde(_overlay, 25);

            Assert.AreEqual(25, received);
            Assert.AreEqual(1, callCount);
        }

        [Test]
        public void SandboxDebugOverlay_RequestSpecial_RaisesWithCorrectKind()
        {
            LogAssert.Expect(LogType.Log, new Regex(@"\[SandboxDebug "));

            SetChannelField(_channel);
            SetInputChannelField(_inputChannel);
            _gameObject.SetActive(true);

            InfectedKind received = InfectedKind.Common;
            _channel.OnSpecialRequested += kind => received = kind;

            InvokePrivate("RequestSpecial", InfectedKind.Bulldozer);

            Assert.AreEqual(InfectedKind.Bulldozer, received);
        }

        [Test]
        public void SandboxDebugOverlay_RequestCrescendoStart_RaisesStart()
        {
            LogAssert.Expect(LogType.Log, new Regex(@"\[SandboxDebug "));

            SetChannelField(_channel);
            SetInputChannelField(_inputChannel);
            _gameObject.SetActive(true);

            int startCount = 0;
            int endCount = 0;
            _channel.OnCrescendoStart += () => startCount++;
            _channel.OnCrescendoEnd += () => endCount++;

            InvokePrivate("RequestCrescendoStart");

            Assert.AreEqual(1, startCount);
            Assert.AreEqual(0, endCount);
        }

        [Test]
        public void SandboxDebugOverlay_RequestCrescendoEnd_RaisesEnd()
        {
            LogAssert.Expect(LogType.Log, new Regex(@"\[SandboxDebug "));

            SetChannelField(_channel);
            SetInputChannelField(_inputChannel);
            _gameObject.SetActive(true);

            int startCount = 0;
            int endCount = 0;
            _channel.OnCrescendoStart += () => startCount++;
            _channel.OnCrescendoEnd += () => endCount++;

            InvokePrivate("RequestCrescendoEnd");

            Assert.AreEqual(0, startCount);
            Assert.AreEqual(1, endCount);
        }

        [Test, Explicit("Manual verification - see test plan humanVerification step.")]
        public void SandboxDebugOverlay_ClassIsEmptyInReleaseBuild()
        {
            Assert.Pass("Covered by humanVerification step: build as non-Development player and confirm no overlay / no logs.");
        }

        private void SetChannelField(SandboxDebugChannel channel)
        {
            FieldInfo field = typeof(SandboxDebugOverlay).GetField("_debugChannel", _PRIVATE_INSTANCE);
            field.SetValue(_overlay, channel);
        }

        private void SetInputChannelField(InputChannel channel)
        {
            FieldInfo field = typeof(SandboxDebugOverlay).GetField("_inputChannel", _PRIVATE_INSTANCE);
            field.SetValue(_overlay, channel);
        }

        private static void InvokeRequestHorde(SandboxDebugOverlay o, int size)
        {
            FieldInfo sizeField = typeof(SandboxDebugOverlay).GetField("_hordeSize", _PRIVATE_INSTANCE);
            sizeField.SetValue(o, size);
            MethodInfo m = typeof(SandboxDebugOverlay).GetMethod("RequestHorde", _PRIVATE_INSTANCE);
            m.Invoke(o, null);
        }

        private void InvokePrivate(string name, params object[] args)
        {
            MethodInfo m = typeof(SandboxDebugOverlay).GetMethod(name, _PRIVATE_INSTANCE);
            m.Invoke(_overlay, args);
        }
    }
}
#endif
