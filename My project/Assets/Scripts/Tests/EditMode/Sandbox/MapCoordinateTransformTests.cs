using NUnit.Framework;
using UnityEngine;
using RaceForTheCure.Editor.Sandbox;

namespace RaceForTheCure.Tests.EditMode.Sandbox
{
    [TestFixture]
    public class MapCoordinateTransformTests
    {
        private static readonly Rect canvas = new Rect(10f, 20f, 200f, 100f);
        private static readonly Vector2 worldMin = new Vector2(-50f, -25f);
        private static readonly Vector2 worldMax = new Vector2(50f, 25f);
        private const float worldY = 7f;

        [Test]
        public void ScreenToWorld_CenterOfMap_ReturnsTargetOrigin()
        {
            MapCoordinateTransform transform = new MapCoordinateTransform(canvas, worldMin, worldMax, worldY);
            Vector2 center = new Vector2(canvas.xMin + canvas.width * 0.5f, canvas.yMin + canvas.height * 0.5f);

            Vector3 world = transform.ScreenToWorld(center);

            Assert.AreEqual(0f, world.x, 1e-4f);
            Assert.AreEqual(worldY, world.y, 1e-4f);
            Assert.AreEqual(0f, world.z, 1e-4f);
        }

        [Test]
        public void ScreenToWorld_TopLeftCorner_ReturnsMinXMaxZ()
        {
            MapCoordinateTransform transform = new MapCoordinateTransform(canvas, worldMin, worldMax, worldY);
            Vector2 topLeft = new Vector2(canvas.xMin, canvas.yMin);

            Vector3 world = transform.ScreenToWorld(topLeft);

            Assert.AreEqual(worldMin.x, world.x, 1e-4f);
            Assert.AreEqual(worldY, world.y, 1e-4f);
            Assert.AreEqual(worldMax.y, world.z, 1e-4f);
        }

        [Test]
        public void ScreenToWorld_OutsideCanvasBounds_Clamped()
        {
            MapCoordinateTransform transform = new MapCoordinateTransform(canvas, worldMin, worldMax, worldY);
            Vector2 outside = new Vector2(canvas.xMax + 500f, canvas.yMax + 500f);

            Vector3 world = transform.ScreenToWorld(outside);

            Assert.AreEqual(worldMax.x, world.x, 1e-4f, "X should clamp to world max when canvas right edge is exceeded");
            Assert.AreEqual(worldMin.y, world.z, 1e-4f, "Z should clamp to world min when canvas bottom edge is exceeded");
        }

        [Test]
        public void WorldToScreen_RoundTrip_ReturnsOriginalCanvasPosition()
        {
            MapCoordinateTransform transform = new MapCoordinateTransform(canvas, worldMin, worldMax, worldY);
            Vector2 original = new Vector2(canvas.xMin + canvas.width * 0.25f, canvas.yMin + canvas.height * 0.75f);

            Vector3 world = transform.ScreenToWorld(original);
            Vector2 roundtrip = transform.WorldToScreen(world);

            Assert.AreEqual(original.x, roundtrip.x, 1e-3f);
            Assert.AreEqual(original.y, roundtrip.y, 1e-3f);
        }
    }
}
