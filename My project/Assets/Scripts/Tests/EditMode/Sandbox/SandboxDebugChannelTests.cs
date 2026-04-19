using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using RaceForTheCure.Sandbox.Spawning;
using RaceForTheCure.ScriptableObjects.Sandbox;

namespace RaceForTheCure.Tests.EditMode.Sandbox
{
    [TestFixture]
    public class SandboxDebugChannelTests
    {
        private SandboxDebugChannel _channel;

        [SetUp]
        public void SetUp()
        {
            _channel = ScriptableObject.CreateInstance<SandboxDebugChannel>();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_channel);
        }

        [Test]
        public void SandboxDebugChannel_CreateInstance_HasNoSubscribers()
        {
            LogAssert.Expect(LogType.Log, new Regex(@"\[SandboxDebug "));
            LogAssert.Expect(LogType.Log, new Regex(@"\[SandboxDebug "));
            LogAssert.Expect(LogType.Log, new Regex(@"\[SandboxDebug "));
            LogAssert.Expect(LogType.Log, new Regex(@"\[SandboxDebug "));

            Assert.DoesNotThrow(() =>
            {
                _channel.RaiseHorde(1);
                _channel.RaiseSpecial(InfectedKind.Common);
                _channel.RaiseCrescendoStart();
                _channel.RaiseCrescendoEnd();
            });
        }

        [Test]
        public void SandboxDebugChannel_RaiseHorde_DeliversSizeToSubscriber()
        {
            LogAssert.Expect(LogType.Log, new Regex(@"\[SandboxDebug "));

            int received = 0;
            int callCount = 0;
            _channel.OnHordeRequested += size => { received = size; callCount++; };

            _channel.RaiseHorde(25);

            Assert.AreEqual(25, received);
            Assert.AreEqual(1, callCount);
        }

        [Test]
        public void SandboxDebugChannel_RaiseSpecial_DeliversKindToSubscriber()
        {
            LogAssert.Expect(LogType.Log, new Regex(@"\[SandboxDebug "));

            InfectedKind received = InfectedKind.Common;
            int callCount = 0;
            _channel.OnSpecialRequested += kind => { received = kind; callCount++; };

            _channel.RaiseSpecial(InfectedKind.Pouncer);

            Assert.AreEqual(InfectedKind.Pouncer, received);
            Assert.AreEqual(1, callCount);
        }

        [Test]
        public void SandboxDebugChannel_RaiseCrescendoStart_InvokesSubscriber()
        {
            LogAssert.Expect(LogType.Log, new Regex(@"\[SandboxDebug "));

            int callCount = 0;
            _channel.OnCrescendoStart += () => callCount++;

            _channel.RaiseCrescendoStart();

            Assert.AreEqual(1, callCount);
        }

        [Test]
        public void SandboxDebugChannel_RaiseCrescendoEnd_InvokesSubscriber()
        {
            LogAssert.Expect(LogType.Log, new Regex(@"\[SandboxDebug "));

            int callCount = 0;
            _channel.OnCrescendoEnd += () => callCount++;

            _channel.RaiseCrescendoEnd();

            Assert.AreEqual(1, callCount);
        }

        [Test]
        public void SandboxDebugChannel_RaiseHorde_NoSubscribers_DoesNotThrow()
        {
            LogAssert.Expect(LogType.Log, new Regex(@"\[SandboxDebug "));

            Assert.DoesNotThrow(() => _channel.RaiseHorde(25));
        }

        [Test]
        public void SandboxDebugChannel_RaiseHorde_NegativeSize_StillRaises()
        {
            LogAssert.Expect(LogType.Log, new Regex(@"\[SandboxDebug "));

            int received = 0;
            _channel.OnHordeRequested += size => received = size;

            _channel.RaiseHorde(-5);

            Assert.AreEqual(-5, received);
        }

        [Test]
        public void SandboxDebugChannel_Unsubscribe_NoLongerReceivesEvent()
        {
            LogAssert.Expect(LogType.Log, new Regex(@"\[SandboxDebug "));
            LogAssert.Expect(LogType.Log, new Regex(@"\[SandboxDebug "));

            int callCount = 0;
            System.Action<int> handler = _ => callCount++;
            _channel.OnHordeRequested += handler;

            _channel.RaiseHorde(1);
            Assert.AreEqual(1, callCount);

            _channel.OnHordeRequested -= handler;
            _channel.RaiseHorde(2);

            Assert.AreEqual(1, callCount);
        }

        [Test]
        public void SandboxDebugChannel_RaiseHorde_LogsWithSandboxDebugPrefix()
        {
            LogAssert.Expect(LogType.Log, new Regex(@"\[SandboxDebug "));

            _channel.RaiseHorde(25);
        }
    }
}
