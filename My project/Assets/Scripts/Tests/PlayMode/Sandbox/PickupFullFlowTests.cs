using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using RaceForTheCure.Sandbox.Pickups;

namespace RaceForTheCure.Tests.PlayMode.Sandbox
{
    [TestFixture]
    public class PickupFullFlowTests
    {
        private readonly List<GameObject> _createdObjects = new List<GameObject>();
        private readonly List<ScriptableObject> _createdSOs = new List<ScriptableObject>();

        [TearDown]
        public void TearDown()
        {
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

            foreach (ScriptableObject so in _createdSOs)
            {
                if (so != null) Object.DestroyImmediate(so);
            }
            _createdSOs.Clear();
        }

        [UnityTest]
        public IEnumerator FullFlow_MixedPickupKinds_AllSpawnCorrectly()
        {
            PickupDefinition weaponDef = CreateDefinition("WeaponDef", PickupKind.Weapon, CreatePrimitive("WeaponPrefab"));
            PickupDefinition ammoDef = CreateDefinition("AmmoDef", PickupKind.Ammo, CreatePrimitive("AmmoPrefab"));
            PickupDefinition healDef = CreateDefinition("HealDef", PickupKind.HealItem, CreatePrimitive("HealPrefab"));

            Vector3 weaponPos = new Vector3(0, 0, 0);
            Vector3 ammoPos = new Vector3(3, 0, 0);
            Vector3 healPos = new Vector3(6, 0, 0);
            CreateMarker("M_Weapon", weaponPos, weaponDef);
            CreateMarker("M_Ammo", ammoPos, ammoDef);
            CreateMarker("M_Heal", healPos, healDef);

            GameObject spawnerGo = new GameObject("Spawner");
            PickupSpawner spawner = spawnerGo.AddComponent<PickupSpawner>();
            _createdObjects.Add(spawnerGo);
            yield return null;

            Assert.AreEqual(3, spawner.SpawnedCount, "Should spawn one instance per kind (weapon/ammo/heal)");

            AssertClosestInstanceStartsWith(spawner, weaponPos, "WeaponPrefab");
            AssertClosestInstanceStartsWith(spawner, ammoPos, "AmmoPrefab");
            AssertClosestInstanceStartsWith(spawner, healPos, "HealPrefab");
        }

        [UnityTest]
        public IEnumerator FullFlow_ResetAfterManualDestroy_StillRecoversCount()
        {
            GameObject prefab = CreatePrimitive("Prefab");
            PickupDefinition def = CreateDefinition("Def", PickupKind.Weapon, prefab);
            CreateMarker("M0", new Vector3(0, 0, 0), def);
            CreateMarker("M1", new Vector3(1, 0, 0), def);
            CreateMarker("M2", new Vector3(2, 0, 0), def);

            GameObject spawnerGo = new GameObject("Spawner");
            PickupSpawner spawner = spawnerGo.AddComponent<PickupSpawner>();
            _createdObjects.Add(spawnerGo);
            yield return null;

            Assert.AreEqual(3, spawner.SpawnedCount);

            // Manually destroy one spawned instance.
            GameObject victim = null;
            foreach (GameObject go in spawner.SpawnedInstances)
            {
                if (go != null) { victim = go; break; }
            }
            Assert.IsNotNull(victim);
            Object.Destroy(victim);
            yield return null;

            spawner.Respawn();
            yield return null;

            Assert.AreEqual(3, spawner.SpawnedCount, "After Respawn, count should return to marker count");
        }

        // -- helpers --

        private void AssertClosestInstanceStartsWith(PickupSpawner spawner, Vector3 pos, string prefix)
        {
            GameObject closest = null;
            float bestDist = float.MaxValue;
            foreach (GameObject go in spawner.SpawnedInstances)
            {
                if (go == null) continue;
                float d = Vector3.Distance(go.transform.position, pos);
                if (d < bestDist) { bestDist = d; closest = go; }
            }
            Assert.IsNotNull(closest, $"No spawned instance found near {pos}");
            Assert.Less(bestDist, 0.001f, $"Closest instance to {pos} should be within 0.001 (got {bestDist})");
            Assert.IsTrue(closest.name.StartsWith(prefix), $"Instance at {pos} should have name starting with '{prefix}', got '{closest.name}'");
        }

        private GameObject CreatePrimitive(string name)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.position = new Vector3(10000, 10000, 10000);
            _createdObjects.Add(go);
            return go;
        }

        private PickupDefinition CreateDefinition(string name, PickupKind kind, GameObject prefab)
        {
            PickupDefinition def = ScriptableObject.CreateInstance<PickupDefinition>();
            def.name = name;
            typeof(PickupDefinition).GetField("_prefab", BindingFlags.NonPublic | BindingFlags.Instance).SetValue(def, prefab);
            typeof(PickupDefinition).GetField("_kind", BindingFlags.NonPublic | BindingFlags.Instance).SetValue(def, kind);
            _createdSOs.Add(def);
            return def;
        }

        private void CreateMarker(string name, Vector3 position, PickupDefinition def)
        {
            GameObject go = new GameObject(name);
            go.transform.position = position;
            PickupMarker marker = go.AddComponent<PickupMarker>();
            FieldInfo field = typeof(PickupMarker).GetField("_definition", BindingFlags.NonPublic | BindingFlags.Instance);
            field.SetValue(marker, def);
            _createdObjects.Add(go);
        }
    }
}
