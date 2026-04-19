using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using RaceForTheCure.Sandbox.Spawning;

namespace RaceForTheCure.Tests.EditMode.Sandbox
{
    [TestFixture]
    public class InfectedSpawnMarkerTests
    {
        private GameObject _gameObject;
        private InfectedSpawnMarker _marker;

        [SetUp]
        public void SetUp()
        {
            _gameObject = new GameObject("TestInfectedMarker");
            _marker = _gameObject.AddComponent<InfectedSpawnMarker>();
        }

        [TearDown]
        public void TearDown()
        {
            if (_gameObject != null) Object.DestroyImmediate(_gameObject);
        }

        [Test]
        public void InfectedSpawnMarker_Kind_DefaultsToCommon()
        {
            Assert.AreEqual(InfectedKind.Common, _marker.Kind);
        }

        [Test]
        public void InfectedSpawnMarker_Kind_CanBeSetToDummy()
        {
            SetKind(InfectedKind.Dummy);

            Assert.AreEqual(InfectedKind.Dummy, _marker.Kind);
        }

        [Test]
        public void InfectedSpawnMarker_Position_ReturnsTransformPosition()
        {
            _gameObject.transform.position = new Vector3(1f, 2f, 3f);

            Assert.AreEqual(_gameObject.transform.position, _marker.Position);
        }

        private void SetKind(InfectedKind kind)
        {
            FieldInfo field = typeof(InfectedSpawnMarker).GetField("_kind", BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.IsNotNull(field, "_kind field must exist on InfectedSpawnMarker");
            field.SetValue(_marker, kind);
        }
    }
}
