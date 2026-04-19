using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using RaceForTheCure.Sandbox.Pickups;

namespace RaceForTheCure.Tests.EditMode.Sandbox
{
    [TestFixture]
    public class PickupMarkerTests
    {
        private GameObject _gameObject;
        private PickupMarker _marker;
        private PickupDefinition _definition;

        [SetUp]
        public void SetUp()
        {
            _gameObject = new GameObject("TestPickupMarker");
            _marker = _gameObject.AddComponent<PickupMarker>();
        }

        [TearDown]
        public void TearDown()
        {
            if (_gameObject != null) Object.DestroyImmediate(_gameObject);
            if (_definition != null) Object.DestroyImmediate(_definition);
        }

        [Test]
        public void PickupMarker_Position_ReturnsTransformPosition()
        {
            Vector3 expected = _gameObject.transform.position;

            Assert.AreEqual(expected, _marker.Position);
        }

        [Test]
        public void PickupMarker_Rotation_ReturnsTransformRotation()
        {
            Quaternion expected = _gameObject.transform.rotation;

            Assert.AreEqual(expected, _marker.Rotation);
        }

        [Test]
        public void PickupMarker_Definition_NullByDefault()
        {
            Assert.IsNull(_marker.Definition, "Definition should be null until explicitly assigned");
        }

        [Test]
        public void PickupMarker_Definition_AssignedReturnsAssigned()
        {
            _definition = ScriptableObject.CreateInstance<PickupDefinition>();

            FieldInfo field = typeof(PickupMarker).GetField("_definition", BindingFlags.NonPublic | BindingFlags.Instance);
            field.SetValue(_marker, _definition);

            Assert.AreSame(_definition, _marker.Definition, "Assigned definition reference must round-trip");
        }

        [Test]
        public void PickupMarker_AfterMove_PositionReflectsNewTransform()
        {
            Vector3 newPosition = new Vector3(3f, -2f, 17.5f);

            _gameObject.transform.position = newPosition;

            Assert.AreEqual(newPosition, _marker.Position);
        }
    }
}
