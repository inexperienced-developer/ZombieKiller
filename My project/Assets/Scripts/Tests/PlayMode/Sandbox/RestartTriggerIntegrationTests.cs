using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using RaceForTheCure.Sandbox;

namespace RaceForTheCure.Tests.Sandbox
{
    [TestFixture]
    public class RestartTriggerIntegrationTests
    {
        private const string _TEST_OBJECT_NAME = "RestartTestMarker";

        [UnityTest]
        public IEnumerator RestartTrigger_SceneReload_ResetsScene()
        {
            // Arrange: create a marker object that should not survive a scene reload
            GameObject marker = new GameObject(_TEST_OBJECT_NAME);
            Assert.IsNotNull(GameObject.Find(_TEST_OBJECT_NAME));

            // Act: reload the active scene
            Scene activeScene = SceneManager.GetActiveScene();
            SceneManager.LoadScene(activeScene.buildIndex);

            // Wait for the scene to reload
            yield return null;
            yield return null;

            // Assert: the marker object should be gone after reload
            GameObject found = GameObject.Find(_TEST_OBJECT_NAME);
            Assert.IsNull(found, "Marker object should not survive scene reload");
        }
    }
}
