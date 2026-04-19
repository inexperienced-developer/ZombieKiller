using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using RaceForTheCure.Sandbox.Pickups;

namespace RaceForTheCure.Tests.PlayMode.Sandbox
{
    [TestFixture]
    public class PickupSpawnerTests
    {
        private readonly List<GameObject> _createdObjects = new List<GameObject>();
        private readonly List<ScriptableObject> _createdDefinitions = new List<ScriptableObject>();

        [TearDown]
        public void TearDown()
        {
            // Destroy spawned pickup instances first (they are not tracked in _createdObjects).
            foreach (GameObject go in _createdObjects)
            {
                if (go == null) continue;
                PickupSpawner spawner = go.GetComponent<PickupSpawner>();
                if (spawner == null) continue;
                foreach (GameObject spawned in spawner.SpawnedInstances)
                {
                    if (spawned != null) Object.DestroyImmediate(spawned);
                }
            }

            foreach (GameObject go in _createdObjects)
            {
                if (go != null) Object.DestroyImmediate(go);
            }
            _createdObjects.Clear();

            foreach (ScriptableObject so in _createdDefinitions)
            {
                if (so != null) Object.DestroyImmediate(so);
            }
            _createdDefinitions.Clear();
        }

        [UnityTest]
        public IEnumerator PickupSpawner_Start_SpawnsOneInstancePerMarker()
        {
            GameObject prefab = CreatePrimitivePrefab("Pickup_Primitive");
            PickupDefinition def = CreateDefinition("Def_A", prefab);
            CreateMarker("Marker_A", new Vector3(0, 0, 0), def);
            CreateMarker("Marker_B", new Vector3(1, 0, 0), def);
            CreateMarker("Marker_C", new Vector3(2, 0, 0), def);

            PickupSpawner spawner = CreateSpawner();

            yield return null;

            Assert.AreEqual(3, spawner.SpawnedCount, "Spawner should spawn one instance per marker on Start");
        }

        [UnityTest]
        public IEnumerator PickupSpawner_Start_SpawnedInstancePositionMatchesMarker()
        {
            GameObject prefab = CreatePrimitivePrefab("Pickup_Primitive");
            PickupDefinition def = CreateDefinition("Def_A", prefab);
            Vector3 markerPos = new Vector3(5.5f, 2.0f, -3.25f);
            CreateMarker("Marker_Pos", markerPos, def);

            PickupSpawner spawner = CreateSpawner();

            yield return null;

            Assert.AreEqual(1, spawner.SpawnedCount, "Should have exactly one instance spawned");
            bool anyMatched = false;
            foreach (GameObject instance in spawner.SpawnedInstances)
            {
                float distance = Vector3.Distance(instance.transform.position, markerPos);
                if (distance < 0.001f) anyMatched = true;
            }
            Assert.IsTrue(anyMatched, "A spawned instance should be within 0.001 of the marker position");
        }

        [UnityTest]
        public IEnumerator PickupSpawner_Respawn_DestroysOldInstancesAndSpawnsFresh()
        {
            GameObject prefab = CreatePrimitivePrefab("Pickup_Primitive");
            PickupDefinition def = CreateDefinition("Def_A", prefab);
            CreateMarker("Marker_A", Vector3.zero, def);
            CreateMarker("Marker_B", new Vector3(1, 0, 0), def);

            PickupSpawner spawner = CreateSpawner();
            yield return null;

            HashSet<EntityId> oldInstanceIds = new HashSet<EntityId>();
            foreach (GameObject go in spawner.SpawnedInstances) oldInstanceIds.Add(go.GetEntityId());

            spawner.Respawn();
            yield return null;

            Assert.AreEqual(2, spawner.SpawnedCount, "Post-respawn instance count should match marker count");

            foreach (GameObject go in spawner.SpawnedInstances)
            {
                Assert.IsFalse(oldInstanceIds.Contains(go.GetEntityId()), "Post-respawn instances must be fresh objects");
            }
        }

        [UnityTest]
        public IEnumerator PickupSpawner_Respawn_NoOrphanedInstancesLeft()
        {
            GameObject prefab = CreatePrimitivePrefab("Pickup_Primitive");
            PickupDefinition def = CreateDefinition("Def_A", prefab);
            const int markerCount = 4;
            for (int i = 0; i < markerCount; i++)
            {
                CreateMarker($"Marker_{i}", new Vector3(i, 0, 0), def);
            }

            PickupSpawner spawner = CreateSpawner();
            yield return null;

            spawner.Respawn();
            yield return null;

            Assert.AreEqual(markerCount, spawner.SpawnedCount, "Scene must not leak old pickup instances after Respawn");
        }

        [UnityTest]
        public IEnumerator PickupSpawner_Respawn_CompletesUnderOneSecond()
        {
            GameObject prefab = CreatePrimitivePrefab("Pickup_Primitive");
            PickupDefinition def = CreateDefinition("Def_A", prefab);
            const int markerCount = 20;
            for (int i = 0; i < markerCount; i++)
            {
                CreateMarker($"Marker_{i}", new Vector3(i, 0, 0), def);
            }

            PickupSpawner spawner = CreateSpawner();
            yield return null;

            Stopwatch sw = Stopwatch.StartNew();
            spawner.Respawn();
            sw.Stop();

            Assert.Less(sw.ElapsedMilliseconds, 1000L, $"Respawn with 20 markers took {sw.ElapsedMilliseconds}ms, must be <1000ms");
            yield return null;
        }

        [UnityTest]
        public IEnumerator PickupSpawner_NoMarkers_StartDoesNotThrow()
        {
            PickupSpawner spawner = null;
            Assert.DoesNotThrow(() => { spawner = CreateSpawner(); });

            yield return null;

            Assert.AreEqual(0, spawner.SpawnedCount, "With no markers, SpawnedCount should be 0");
        }

        [UnityTest]
        public IEnumerator PickupSpawner_MarkerWithNullDefinition_SkippedWithWarning()
        {
            GameObject markerGo = new GameObject("Marker_NullDef");
            markerGo.AddComponent<PickupMarker>();
            _createdObjects.Add(markerGo);

            LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex("no PickupDefinition assigned"));

            PickupSpawner spawner = CreateSpawner();
            yield return null;

            Assert.AreEqual(0, spawner.SpawnedCount, "Marker with null definition should be skipped");
        }

        [UnityTest]
        public IEnumerator PickupSpawner_MarkerWithNullPrefabInDefinition_SkippedWithWarning()
        {
            PickupDefinition def = CreateDefinition("Def_NoPrefab", prefab: null);
            CreateMarker("Marker_BadDef", Vector3.zero, def);

            LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex("no prefab"));

            PickupSpawner spawner = CreateSpawner();
            yield return null;

            Assert.AreEqual(0, spawner.SpawnedCount, "Marker whose definition has null prefab should be skipped");
        }

        [UnityTest]
        public IEnumerator PickupSpawner_MultipleRespawns_StableCount()
        {
            GameObject prefab = CreatePrimitivePrefab("Pickup_Primitive");
            PickupDefinition def = CreateDefinition("Def_A", prefab);
            const int markerCount = 3;
            for (int i = 0; i < markerCount; i++)
            {
                CreateMarker($"Marker_{i}", new Vector3(i, 0, 0), def);
            }

            PickupSpawner spawner = CreateSpawner();
            yield return null;

            for (int i = 0; i < 5; i++)
            {
                spawner.Respawn();
                yield return null;
                Assert.AreEqual(markerCount, spawner.SpawnedCount, $"SpawnedCount should stay at {markerCount} after Respawn iteration {i}");
            }
        }

        // -- helpers --

        private GameObject CreatePrimitivePrefab(string name)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.position = new Vector3(10000f, 10000f, 10000f);
            _createdObjects.Add(go);
            return go;
        }

        private PickupDefinition CreateDefinition(string name, GameObject prefab)
        {
            PickupDefinition def = ScriptableObject.CreateInstance<PickupDefinition>();
            def.name = name;
            if (prefab != null)
            {
                FieldInfo field = typeof(PickupDefinition).GetField("_prefab", BindingFlags.NonPublic | BindingFlags.Instance);
                field.SetValue(def, prefab);
            }
            _createdDefinitions.Add(def);
            return def;
        }

        private PickupMarker CreateMarker(string name, Vector3 position, PickupDefinition def)
        {
            GameObject go = new GameObject(name);
            go.transform.position = position;
            PickupMarker marker = go.AddComponent<PickupMarker>();
            if (def != null)
            {
                FieldInfo field = typeof(PickupMarker).GetField("_definition", BindingFlags.NonPublic | BindingFlags.Instance);
                field.SetValue(marker, def);
            }
            _createdObjects.Add(go);
            return marker;
        }

        private PickupSpawner CreateSpawner()
        {
            GameObject go = new GameObject("PickupSpawner");
            PickupSpawner spawner = go.AddComponent<PickupSpawner>();
            _createdObjects.Add(go);
            return spawner;
        }
    }
}
