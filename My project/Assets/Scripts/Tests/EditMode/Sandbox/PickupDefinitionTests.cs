using NUnit.Framework;
using UnityEngine;
using RaceForTheCure.Sandbox.Pickups;

namespace RaceForTheCure.Tests.EditMode.Sandbox
{
    [TestFixture]
    public class PickupDefinitionTests
    {
        private PickupDefinition _definition;
        private GameObject _prefab;

        [SetUp]
        public void SetUp()
        {
            _definition = ScriptableObject.CreateInstance<PickupDefinition>();
        }

        [TearDown]
        public void TearDown()
        {
            if (_definition != null) Object.DestroyImmediate(_definition);
            if (_prefab != null) Object.DestroyImmediate(_prefab);
        }

        [Test]
        public void PickupDefinition_CreateInstance_HasDefaultFieldsAccessible()
        {
            Assert.IsNotNull(_definition, "CreateInstance should return a non-null PickupDefinition");
            Assert.IsNotNull(_definition.DisplayName, "DisplayName should be accessible (even if empty default)");
            Assert.IsNull(_definition.Prefab, "Prefab should be null on fresh instance");
            Assert.DoesNotThrow(() => { var _c = _definition.GizmoColor; }, "GizmoColor should be accessible");
            Assert.DoesNotThrow(() => { var _k = _definition.Kind; }, "Kind should be accessible");
        }

        [Test]
        public void PickupDefinition_AssignedPrefab_ReturnsSamePrefabReference()
        {
            _prefab = new GameObject("FakePrefab");

            SetPrivateField("_prefab", _prefab);

            Assert.AreSame(_prefab, _definition.Prefab, "Prefab getter must return the exact assigned reference");
        }

        [Test]
        public void PickupDefinition_PickupKind_DefaultsToWeapon()
        {
            Assert.AreEqual(PickupKind.Weapon, _definition.Kind, "Default Kind on a fresh PickupDefinition should be Weapon");
        }

        [Test]
        public void PickupDefinition_NullPrefab_IsDetectableByCaller()
        {
            Assert.IsNull(_definition.Prefab, "Prefab should be null when no prefab is assigned");
        }

        private void SetPrivateField(string name, object value)
        {
            var field = typeof(PickupDefinition).GetField(name, System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            Assert.IsNotNull(field, $"Private field {name} should exist on PickupDefinition");
            field.SetValue(_definition, value);
        }
    }
}
