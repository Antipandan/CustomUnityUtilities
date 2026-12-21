using System.Runtime.CompilerServices;
using UnityEngine;

namespace CustomUtility
{
    public static class BoundsExtensions
    {
        /// <summary>
        /// Returns a new Bounds that is of size zero. To be used as a default value.
        /// This is probably the same as default(bounds) but sounds cooler
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Bounds ZeroBounds(this Bounds bounds)
        {
            return ZeroBounds();
        }

        /// <summary>
        /// Returns a new Bounds that is of size zero. To be used as a default value.
        /// This is probably the same as default(bounds) but sounds cooler
        /// </summary>
        public static Bounds ZeroBounds()
        {
            return new Bounds(Vector3.zero, Vector3.zero);
        }
        
        /// <summary>
        /// Used to draw the bounds of something as a gizmo. Use this method under event function OnGizmo...
        /// Intended to be used in 2D projects
        /// </summary>
        /// <param name="bounds">Bounds to draw outline around</param>
        public static void DrawAABBOutlineGizmo2D(this Bounds bounds, Vector2 extraSize = default)
        {
            // First this method was inlined here, but it didn't make sense so now there are two of them???
            DrawAABBOutlineGizmos2D(bounds, extraSize);
        }

        /// <summary>
        /// Used to draw the bounds of something as a gizmo. Use this method under event function OnGizmo...
        /// </summary>
        /// <param name="bounds">Bounds to draw outline around</param>
        public static void DrawAABBOutlineGizmo3D(this Bounds bounds, Vector3 extraSize = default)
        {
            // First this method was inlined here, but it didn't make sense so now there are two of them???
            DrawAABBOutlineGizmos3D(bounds, extraSize);
        }

        /// <summary>
        /// Returns the front facing positions of a given bounds.
        /// Useful for making visualizations with gizmos or line renderer. The points are ordered as such
        /// <br/>2 - 3<br/>1 - 4
        /// </summary>
        /// <param name="bounds">Bounds to get front faces of</param>
        /// <returns>Front face of bounds</returns>
        public static Vector3[] CreateFrontFacePositions(this Bounds bounds, Vector3 extraSize = default)
        {
            Vector3 scaledExtents = new Vector3(bounds.extents.x, bounds.extents.y, bounds.extents.z).MultiplyWith(extraSize);
            
            Vector3 bottomLeftFront = bounds.center - scaledExtents;
            Vector3 topLeftFront = bounds.center + new Vector3(-scaledExtents.x, scaledExtents.y, -scaledExtents.z);
            Vector3 topRightFront = bounds.center + new Vector3(scaledExtents.x, scaledExtents.y, -scaledExtents.z);
            Vector3 bottomRightFront = bounds.center + new Vector3(scaledExtents.x, -scaledExtents.y, -scaledExtents.z);
            return new []{bottomLeftFront, topLeftFront, topRightFront, bottomRightFront};
        }

        /// <summary>
        /// Returns the front facing positions of a given bounds.
        /// Useful for making visualizations with gizmos or line renderer. The points are ordered as such
        /// <br/>2 - 3<br/>1 - 4. Values are converted to Vector2 for easier integration in 2D projects
        /// </summary>
        /// <param name="bounds">Bounds to get front faces of</param>
        /// <param name="extraSize">Extra size of the drawn object. Note that this setting the extraSize to (1,1)
        /// will double the dimensions on all axis. Value (0,0) is standard
        /// and won't make the object be drawn bigger</param>
        /// <returns>Front face of bounds</returns>
        public static Vector2[] CreateFrontFacePositions2D(this Bounds bounds, Vector2 extraSize = default)
        {
            return Convert(bounds.CreateFrontFacePositions(extraSize));

            static Vector2[] Convert(Vector3[] positions)
            {
                Vector2[] result = new Vector2[positions.Length];
                for (int i = 0; i < positions.Length; i++)
                {
                    result[i] = new Vector2(positions[i].x, positions[i].y);
                }

                return result;
            }
        }

        /// <summary>
        /// Returns the back facing positions of a given bounds.
        /// Useful for making visualizations with gizmos or line renderer. The points are ordered as such
        /// <br/>2 - 3<br/>1 - 4<br/>The ordering of the positions are so that when face is viewed from a forward perspective,
        /// The first position will be directly behind the first position of the front face when back side if
        /// viewed forward the order will be as follows<br/>3 - 2<br/>4 - 1.
        /// See docs <see cref="CreateFrontFacePositions"/> for more information
        /// </summary>
        /// <param name="bounds">Bounds to get front faces of</param>
        /// <returns>Front face of bounds</returns>
        public static Vector3[] CreateBackFacePositions(this Bounds bounds, Vector3 extraSize = default)
        { 
            Vector3 scaledExtents = new Vector3(bounds.extents.x, bounds.extents.y, bounds.extents.z).MultiplyWith(extraSize);
            
            Vector3 bottomLeftBack = bounds.center + new Vector3(-scaledExtents.x, -scaledExtents.y, scaledExtents.z);
            Vector3 topLeftBack = bounds.center + new Vector3(-scaledExtents.x, scaledExtents.y, scaledExtents.z);
            Vector3 topRightBack = bounds.center + scaledExtents;
            Vector3 bottomRightBack = bounds.center + new Vector3(scaledExtents.x, -scaledExtents.y, scaledExtents.z);
            
            return new []{bottomLeftBack, topLeftBack, topRightBack, bottomRightBack};
        }

        /// <summary>
        /// Used to draw the bounds of something as a gizmo. Use this method under event function OnGizmo...
        /// Intended to be used in 2D projects
        /// </summary>
        /// <param name="bounds">Bounds to draw outline around</param>
        /// <param name="extraSize">Extra size of the drawn object. Note that this setting the extraSize to (1,1,1)
        /// will double the dimensions on all axis. Value (0,0,0) is standard
        /// and won't make the object be drawn bigger</param>
        public static void DrawAABBOutlineGizmos2D(Bounds bounds, Vector2 extraSize = default)
        {
            Vector2[] frontFacePositions = bounds.CreateFrontFacePositions2D(extraSize);
            Vector2 bottomLeft = frontFacePositions[(int)frontFaceIndices.bottomLeftFront];
            Vector2 topRight = frontFacePositions[(int)frontFaceIndices.topRightFront];
            Vector2 topLeft = frontFacePositions[(int)frontFaceIndices.topLeftFront];
            Vector2 bottomRight = frontFacePositions[(int)frontFaceIndices.bottomRightFront];
            
            Gizmos.DrawLine(bottomLeft, topLeft); // left
            Gizmos.DrawLine(topLeft, topRight); // up
            Gizmos.DrawLine(topRight, bottomRight); // right
            Gizmos.DrawLine(bottomRight, bottomLeft); // bottom
        }

        /// <summary>
        /// Used to draw the bounds of something as a gizmo. Use this method under event function OnGizmo...
        /// </summary>
        /// <param name="bounds">Bounds to draw outline around</param>
        /// <param name="extraSize">Extra size of the drawn object. Note that this setting the extraSize to (1,1,1)
        /// will double the dimensions on all axis. Value (0,0,0) is standard
        /// and won't make the object be drawn bigger</param>
        public static void DrawAABBOutlineGizmos3D(Bounds bounds, Vector3 extraSize = default)
        {
            Vector3[] frontFacePositions = bounds.CreateFrontFacePositions(extraSize);
            Vector3[] backFacePositions = bounds.CreateBackFacePositions(extraSize);
            
            Vector3 bottomLeftFront = frontFacePositions[(int)frontFaceIndices.bottomLeftFront];
            Vector3 topRightBack = backFacePositions[(int)BackFaceIndices.TopRightBack];

            Vector3 bottomRightFront = frontFacePositions[(int)frontFaceIndices.bottomRightFront];
            Vector3 bottomRightBack = backFacePositions[(int)BackFaceIndices.BottomRightBack];
            
            Vector3 bottomLeftBack = backFacePositions[(int)BackFaceIndices.bottomLeftBack];
            Vector3 topLeftFront = frontFacePositions[(int)frontFaceIndices.topLeftFront];
            
            Vector3 topRightFront = frontFacePositions[(int)frontFaceIndices.topRightFront];
            Vector3 topLeftBack = backFacePositions[(int)BackFaceIndices.topLeftBack];
            
            // front face
            Gizmos.DrawLine(bottomLeftFront, topLeftFront); // front left
            Gizmos.DrawLine(topLeftFront, topRightFront); // front top
            Gizmos.DrawLine(topRightFront, bottomRightFront); // front right
            Gizmos.DrawLine(bottomRightFront, bottomLeftFront); // front bottom
            
            // back face
            Gizmos.DrawLine(bottomLeftBack, topLeftBack); // back left
            Gizmos.DrawLine(topLeftBack, topRightBack); // back top
            Gizmos.DrawLine(topRightBack, bottomRightBack); // back right
            Gizmos.DrawLine(bottomRightBack, bottomLeftBack); // back bottom
            
            // side faces
            Gizmos.DrawLine(bottomLeftFront, bottomLeftBack); // side left bottom
            Gizmos.DrawLine(topLeftFront, topLeftBack); // side left top
            Gizmos.DrawLine(topRightFront, topRightBack); // side right top
            Gizmos.DrawLine(bottomRightFront, bottomRightBack); // side right bottom
        }
        
        /// <summary>
        /// Sets up a LineRenderer component so that it can draw an outline in 2D
        /// </summary>
        /// <param name="lineRenderer">LineRenderer to modify</param>
        /// <param name="bounds">Bounds to draw</param>
        /// <returns>LineRenderer reference for further modifications</returns>
        public static LineRenderer SetupAABBOutlineLineRenderer2D(LineRenderer lineRenderer, Bounds bounds)
        {
            Vector2[] frontFacePositions = bounds.CreateFrontFacePositions2D();
            
            Vector2 bottomLeftFront = frontFacePositions[(int)frontFaceIndices.bottomLeftFront];
            Vector2 topLeftFront = frontFacePositions[(int)frontFaceIndices.topLeftFront];
            Vector2 topRightFront = frontFacePositions[(int)frontFaceIndices.topRightFront];
            Vector2 bottomRightFront = frontFacePositions[(int)frontFaceIndices.bottomRightFront];
            
            lineRenderer.positionCount = 4;
            lineRenderer.SetPosition(0, bottomLeftFront);
            lineRenderer.SetPosition(1, topLeftFront);
            lineRenderer.SetPosition(2, topRightFront);
            lineRenderer.SetPosition(3, bottomRightFront);
            return lineRenderer;
        }

        /// <summary>
        /// Sets up a LineRenderer component so that it can draw an outline in 3D
        /// </summary>
        /// <param name="lineRenderer">LineRenderer to modify</param>
        /// <param name="bounds">Bounds to draw</param>
        /// <returns>LineRenderer reference for further modifications</returns>
        public static LineRenderer SetupAABBOutlineLineRenderer3D(LineRenderer lineRenderer, Bounds bounds)
        {
            Vector3[] frontFacePositions = bounds.CreateFrontFacePositions();
            Vector3[] backFacePositions = bounds.CreateBackFacePositions();
            
            Vector3 bottomLeftFront = frontFacePositions[(int)frontFaceIndices.bottomLeftFront];
            Vector3 topLeftFront = frontFacePositions[(int)frontFaceIndices.topLeftFront];
            Vector3 topRightFront = frontFacePositions[(int)frontFaceIndices.topRightFront];
            Vector3 bottomRightFront = frontFacePositions[(int)frontFaceIndices.bottomRightFront];

            Vector3 bottomLeftBack = backFacePositions[(int)BackFaceIndices.bottomLeftBack];
            Vector3 topLeftBack = backFacePositions[(int)BackFaceIndices.topLeftBack];
            Vector3 topRightBack = backFacePositions[(int)BackFaceIndices.TopRightBack];
            Vector3 bottomRightBack = backFacePositions[(int)BackFaceIndices.BottomRightBack];
            
            lineRenderer.positionCount = 16;
            lineRenderer.SetPosition(0, bottomLeftFront);
            lineRenderer.SetPosition(1, topLeftFront);
            lineRenderer.SetPosition(2, topRightFront);
            lineRenderer.SetPosition(3, bottomRightFront);
            lineRenderer.SetPosition(4, bottomLeftFront);
            
            lineRenderer.SetPosition(5, bottomLeftBack);
            lineRenderer.SetPosition(6, topLeftBack);
            lineRenderer.SetPosition(7, topRightBack);
            lineRenderer.SetPosition(8, bottomRightBack);
            lineRenderer.SetPosition(9, bottomLeftBack);
            lineRenderer.SetPosition(10, topLeftBack);
            lineRenderer.SetPosition(11, topLeftFront);
            lineRenderer.SetPosition(12, topRightFront);
            lineRenderer.SetPosition(13, topRightBack);
            lineRenderer.SetPosition(14, bottomRightBack);
            lineRenderer.SetPosition(15, bottomRightFront);
            
            return lineRenderer;
        }
    }
    
    /// <summary>
    /// Provides indices for easier indexing into front face array
    /// </summary>
    internal enum frontFaceIndices
    {
        bottomLeftFront = 0,
        topLeftFront = 1,
        topRightFront = 2,
        bottomRightFront = 3,
    }

    /// <summary>
    /// Provides indices for easier indexing into back face array
    /// </summary>
    internal enum BackFaceIndices
    {
        bottomLeftBack = 0,
        topLeftBack = 1,
        TopRightBack = 2,
        BottomRightBack = 3,
    }
}