using UnityEngine;

namespace CustomUtility
{
    public static class PolygonCollider2DExtensions
    {
        public static PolygonCollider2D WithAutoTilling(this PolygonCollider2D instance, bool autoTilling)
        {
            instance.autoTiling = autoTilling;
            return instance;
        }

        public static PolygonCollider2D WithPoints(this PolygonCollider2D instance, Vector2[] points)
        {
            instance.points = points;
            return instance;
        }

        public static PolygonCollider2D WithPathCount(this PolygonCollider2D instance, int pathCount)
        {
            instance.pathCount = pathCount;
            return instance;
        }

        public static PolygonCollider2D WithUseDelaunayMesh(this PolygonCollider2D instance, bool useDelaunayMesh)
        {
            instance.useDelaunayMesh = useDelaunayMesh;
            return instance;
        }
    }
}