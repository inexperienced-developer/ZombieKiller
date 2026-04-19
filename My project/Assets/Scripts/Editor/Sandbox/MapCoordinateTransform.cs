using UnityEngine;

namespace RaceForTheCure.Editor.Sandbox
{
    /// <summary>Converts a canvas-space point inside a Rect into a world XZ position on a fixed Y plane.</summary>
    public class MapCoordinateTransform
    {
        private readonly Rect _canvasRect;
        private readonly Vector2 _worldMin;
        private readonly Vector2 _worldMax;
        private readonly float _worldY;

        public MapCoordinateTransform(Rect canvasRect, Vector2 worldMin, Vector2 worldMax, float worldY)
        {
            _canvasRect = canvasRect;
            _worldMin = worldMin;
            _worldMax = worldMax;
            _worldY = worldY;
        }

        public Vector3 ScreenToWorld(Vector2 canvasPos)
        {
            float clampedX = Mathf.Clamp(canvasPos.x, _canvasRect.xMin, _canvasRect.xMax);
            float clampedY = Mathf.Clamp(canvasPos.y, _canvasRect.yMin, _canvasRect.yMax);

            float tX = (clampedX - _canvasRect.xMin) / _canvasRect.width;
            float tY = (clampedY - _canvasRect.yMin) / _canvasRect.height;

            float worldX = Mathf.Lerp(_worldMin.x, _worldMax.x, tX);
            float worldZ = Mathf.Lerp(_worldMax.y, _worldMin.y, tY);

            return new Vector3(worldX, _worldY, worldZ);
        }

        public Vector2 WorldToScreen(Vector3 world)
        {
            float tX = (world.x - _worldMin.x) / (_worldMax.x - _worldMin.x);
            float tY = (world.z - _worldMax.y) / (_worldMin.y - _worldMax.y);

            float canvasX = _canvasRect.xMin + tX * _canvasRect.width;
            float canvasY = _canvasRect.yMin + tY * _canvasRect.height;

            return new Vector2(canvasX, canvasY);
        }
    }
}
