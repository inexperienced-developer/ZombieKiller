using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using RaceForTheCure.Player;
using RaceForTheCure.Sandbox;

namespace RaceForTheCure.Tests.PlayMode.Player
{
    [TestFixture]
    public class SurvivorSpawnerTests
    {
        private readonly List<GameObject> _createdObjects = new List<GameObject>();
        private readonly List<GameObject> _spawnedObjects = new List<GameObject>();

        [TearDown]
        public void TearDown()
        {
            foreach (GameObject go in _createdObjects)
            {
                if (go != null) Object.DestroyImmediate(go);
            }
            _createdObjects.Clear();

            // Clean up any player instances that may have been spawned
            foreach (GameObject go in _spawnedObjects)
            {
                if (go != null) Object.DestroyImmediate(go);
            }
            _spawnedObjects.Clear();

            // Catch any stray "TestPlayerPrefab(Clone)" lingering from spawner Instantiate
            foreach (GameObject go in Object.FindObjectsByType<GameObject>(FindObjectsSortMode.None))
            {
                if (go != null && go.name.Contains("(Clone)")) Object.DestroyImmediate(go);
            }
        }

        [UnityTest]
        public IEnumerator SurvivorSpawner_OnStart_SpawnsPlayerAtFirstAnchorPositionAndRotation()
        {
            Vector3 anchorPos = new Vector3(7f, 1f, 3f);
            Quaternion anchorRot = Quaternion.Euler(0f, 45f, 0f);
            CreateAnchor("Anchor1", anchorPos, anchorRot);
            GameObject prefab = CreatePrefab("TestPrefab");

            CreateSpawner(prefab);
            yield return null;

            GameObject[] clones = FindClones("TestPrefab(Clone)");
            Assert.AreEqual(1, clones.Length, "Exactly one player instance should exist");
            Assert.That(Vector3.Distance(clones[0].transform.position, anchorPos), Is.LessThan(0.001f));
            Assert.That(Quaternion.Angle(clones[0].transform.rotation, anchorRot), Is.LessThan(0.01f));
        }

        [UnityTest]
        public IEnumerator SurvivorSpawner_MultipleAnchors_UsesFirstFound()
        {
            CreateAnchor("AnchorA", new Vector3(0f, 0f, 0f), Quaternion.identity);
            CreateAnchor("AnchorB", new Vector3(50f, 0f, 50f), Quaternion.identity);
            GameObject prefab = CreatePrefab("MultiPrefab");

            CreateSpawner(prefab);
            yield return null;

            GameObject[] clones = FindClones("MultiPrefab(Clone)");
            Assert.AreEqual(1, clones.Length, "Only one player instance should be spawned");
        }

        [UnityTest]
        public IEnumerator SurvivorSpawner_NoAnchorInScene_LogsErrorAndDoesNotSpawn()
        {
            GameObject prefab = CreatePrefab("NoAnchorPrefab");

            LogAssert.Expect(LogType.Error, new Regex(@"SurvivorSpawner.*no SurvivorSpawnAnchor.*"));
            CreateSpawner(prefab);
            yield return null;

            GameObject[] clones = FindClones("NoAnchorPrefab(Clone)");
            Assert.AreEqual(0, clones.Length, "No player should be spawned");
        }

        [UnityTest]
        public IEnumerator SurvivorSpawner_NullPrefab_LogsErrorAndDoesNotSpawn()
        {
            CreateAnchor("Anchor", Vector3.zero, Quaternion.identity);

            LogAssert.Expect(LogType.Error, new Regex(@"SurvivorSpawner.*no player prefab.*"));
            CreateSpawner(null);
            yield return null;

            // No clones of any kind should be created
            GameObject[] all = Object.FindObjectsByType<GameObject>(FindObjectsSortMode.None);
            foreach (GameObject go in all)
            {
                Assert.IsFalse(go.name.Contains("(Clone)"), $"No clones should exist; found {go.name}");
            }
        }

        // -- helpers --

        private void CreateAnchor(string name, Vector3 pos, Quaternion rot)
        {
            GameObject go = new GameObject(name);
            go.transform.position = pos;
            go.transform.rotation = rot;
            go.AddComponent<SurvivorSpawnAnchor>();
            _createdObjects.Add(go);
        }

        private GameObject CreatePrefab(string name)
        {
            GameObject prefab = new GameObject(name);
            prefab.transform.position = new Vector3(0f, -1000f, 0f);
            _createdObjects.Add(prefab);
            return prefab;
        }

        private SurvivorSpawner CreateSpawner(GameObject prefab)
        {
            GameObject spawnerGo = new GameObject("Spawner");
            SurvivorSpawner spawner = spawnerGo.AddComponent<SurvivorSpawner>();
            typeof(SurvivorSpawner).GetField("_playerPrefab", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).SetValue(spawner, prefab);
            _createdObjects.Add(spawnerGo);
            return spawner;
        }

        private GameObject[] FindClones(string name)
        {
            List<GameObject> matches = new List<GameObject>();
            foreach (GameObject go in Object.FindObjectsByType<GameObject>(FindObjectsSortMode.None))
            {
                if (go != null && go.name == name)
                {
                    matches.Add(go);
                    _spawnedObjects.Add(go);
                }
            }
            return matches.ToArray();
        }
    }
}
