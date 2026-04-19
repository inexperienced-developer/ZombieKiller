using NUnit.Framework;
using UnityEngine;
using RaceForTheCure.Sandbox;

namespace RaceForTheCure.Tests.Sandbox
{
    [TestFixture]
    public class SurvivorSpawnAnchorTests
    {
        private GameObject _gameObject;
        private SurvivorSpawnAnchor _anchor;

        [SetUp]
        public void SetUp()
        {
            _gameObject = new GameObject("TestSpawnAnchor");
            _anchor = _gameObject.AddComponent<SurvivorSpawnAnchor>();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_gameObject);
        }

        [Test]
        public void SpawnPosition_Default_ReturnsTransformPosition()
        {
            Vector3 expected = _gameObject.transform.position;

            Assert.AreEqual(expected, _anchor.SpawnPosition);
        }

        [Test]
        public void SpawnRotation_Default_ReturnsTransformRotation()
        {
            Quaternion expected = _gameObject.transform.rotation;

            Assert.AreEqual(expected, _anchor.SpawnRotation);
        }

        [Test]
        public void SpawnPosition_AfterMove_ReflectsNewPosition()
        {
            Vector3 newPosition = new Vector3(10f, 0f, 5f);
            _gameObject.transform.position = newPosition;

            Assert.AreEqual(newPosition, _anchor.SpawnPosition);
        }

        [Test]
        public void FindSpawnAnchor_NoneInScene_ReturnsEmptyArray()
        {
            Object.DestroyImmediate(_gameObject);

            SurvivorSpawnAnchor[] found = Object.FindObjectsByType<SurvivorSpawnAnchor>(FindObjectsSortMode.None);

            Assert.AreEqual(0, found.Length);
        }
    }
}
