using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using RaceForTheCure.Editor.Sandbox;
using RaceForTheCure.Sandbox.Pickups;
using RaceForTheCure.Sandbox.Spawning;

namespace RaceForTheCure.Tests.EditMode.Sandbox
{
    [TestFixture]
    public class PlaceMarkerCommandTests
    {
        private GameObject _dummyPrefab;
        private PickupDefinition _definition;
        private GameObject _createdMarker;

        [TearDown]
        public void TearDown()
        {
            if (_createdMarker != null) Object.DestroyImmediate(_createdMarker);
            if (_definition != null) Object.DestroyImmediate(_definition);
            if (_dummyPrefab != null) Object.DestroyImmediate(_dummyPrefab);
        }

        [Test]
        public void Execute_PickupEntry_CreatesPickupMarkerAtWorldPosition()
        {
            _dummyPrefab = new GameObject("DummyPrefab");
            _definition = ScriptableObject.CreateInstance<PickupDefinition>();
            _definition.name = "TestPickupDef";
            FieldInfo prefabField = typeof(PickupDefinition).GetField("_prefab", BindingFlags.NonPublic | BindingFlags.Instance);
            prefabField.SetValue(_definition, _dummyPrefab);

            PaletteEntry entry = new PaletteEntry
            {
                Kind = PaletteEntryKind.Pickup,
                PickupDefinition = _definition,
                DisplayName = "Pickup: Test",
            };
            Vector3 worldPos = new Vector3(4f, 2.5f, -6f);

            _createdMarker = PlaceMarkerCommand.Execute(entry, worldPos);

            Assert.IsNotNull(_createdMarker, "Execute should return the created GameObject");
            PickupMarker marker = _createdMarker.GetComponent<PickupMarker>();
            Assert.IsNotNull(marker, "Created object must have a PickupMarker component");
            Assert.AreSame(_definition, marker.Definition, "Definition should be assigned on the marker");
            Assert.AreEqual(worldPos, _createdMarker.transform.position);
        }

        [Test]
        public void Execute_InfectedEntry_CreatesInfectedSpawnMarkerWithKind()
        {
            PaletteEntry entry = new PaletteEntry
            {
                Kind = PaletteEntryKind.Infected,
                InfectedKind = InfectedKind.Pouncer,
                DisplayName = "Infected: Pouncer",
            };
            Vector3 worldPos = new Vector3(-1f, 0f, 12f);

            _createdMarker = PlaceMarkerCommand.Execute(entry, worldPos);

            Assert.IsNotNull(_createdMarker);
            InfectedSpawnMarker marker = _createdMarker.GetComponent<InfectedSpawnMarker>();
            Assert.IsNotNull(marker, "Created object must have an InfectedSpawnMarker component");
            Assert.AreEqual(InfectedKind.Pouncer, marker.Kind);
            Assert.AreEqual(worldPos, _createdMarker.transform.position);
        }
    }
}
