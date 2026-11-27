using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace CustomUtility
{
    /// <summary>
    /// Row major matrix2x2 read as follows:
    /// <br/>
    /// [ - Row1 - ] being m00, m01 <br/>
    /// [ - Row2 - ] being m10, m11
    /// read from left to right from row 1 to the last row
    /// </summary>
    public struct Matrix2x2
    {
        // row major 
        private float m00, m01;
        private float m10, m11;

        public Matrix2x2(float m00, float m01, float m10, float m11)
        {
            this.m00 = m00; this.m01 = m01;
            this.m10 = m10; this.m11 = m11;
        }

        public Matrix2x2(Matrix2x2 matrix)
        {
            this.m00 = matrix.m00; this.m01 = matrix.m01;
            this.m10 = matrix.m10; this.m11 = matrix.m11;
        }

        /// <summary>
        /// Constructs a new matrix that is an Identity matrix
        /// </summary>
        public static Matrix2x2 Identity()
        {
            return new Matrix2x2(1f, 0f, 0f, 1f);
        }
        /// <summary>
        /// Transposes a matrix. Useful for converting matricies between row and column major matricies. 
        /// </summary>
        /// <param name="matrix">Matrix to transpose</param>
        /// <returns>Transposed matrix</returns>
        public static Matrix2x2 Transpose(Matrix2x2 matrix)
        {
            float m00Transpose = matrix[0, 0];
            float m01Transpose = matrix[1, 0];
            float m10Transpose = matrix[0, 1];
            float m11Transpose = matrix[1, 1];
            return new Matrix2x2(
                m00Transpose, m01Transpose, m10Transpose, m11Transpose);
        }

        /// <summary>
        /// Transposes a matrix. Useful for converting matricies between row and column major matricies. 
        /// </summary>
        /// <returns>Transposed matrix</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Matrix2x2 Transpose()
        {
            return Matrix2x2.Transpose(this);
        }

        /// <summary>
        /// Constructs a Cofactor matrix from another matrix
        /// </summary>
        public static Matrix2x2 ConstructCofactor(Matrix2x2 matrix)
        {
            return new Matrix2x2(matrix.m11, -matrix.m10, -matrix.m01, matrix.m00);
        }

        /// <summary>
        /// Constructs a Cofactor matrix
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Matrix2x2 ConstructCofactor()
        {
            return Matrix2x2.ConstructCofactor(this);
        }

        /// <summary>
        /// Constructs a matrix that can be used for 2D rotations. Takes radians not degrees!
        /// </summary>
        /// <param name="radians">How far an object should rotate specified in radians</param>
        /// <returns>Rotation matrix</returns>>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix2x2 ConstructRotationMatrix(float radians)
        {
            float m00 = Mathf.Cos(radians); float m01 = Mathf.Sin(radians);
            float m10 = -Mathf.Sin(radians); float m11 = Mathf.Cos(radians);
            return new Matrix2x2(m00, m01, m10, m11);
        }
        
        /// <summary>
        /// Constructs a matrix that can be used for 2D rotations. Takes degrees not radians!
        /// </summary>
        /// <param name="degrees">How far an object should rotate specified in degrees</param>
        /// <returns>Rotation matrix</returns>>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix2x2 ConstructRotationMatrixDegrees(float degrees)
        {
            float radians = degrees * Mathf.Deg2Rad;
            return ConstructRotationMatrix(radians);
        }

        /// <summary>
        /// Calculates the Determinant of a matrix
        /// </summary>
        /// <param name="matrix"></param>
        /// <returns>Scalar</returns>
        public static float Determinant(Matrix2x2 matrix)
        {
            float diagLeft = matrix.m00 * matrix.m11;
            float diagRight = matrix.m01 * matrix.m10;
            return diagLeft - diagRight;
        }

        /// <summary>
        /// Calculates the Determinant of a matrix
        /// </summary>
        /// <returns>Scalar</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public float Determinant()
        {
            return Matrix2x2.Determinant(this);
        }

        /// <summary>
        /// Multiplies two matrices together
        /// </summary>
        /// <param name="left">Left hand side matrix</param>
        /// <param name="right">Right hand side matrix</param>
        /// <returns>Multiplied matrix</returns>
        public static Matrix2x2 operator *(Matrix2x2 left, Matrix2x2 right)
        {
            float m00 = left.m00 * right.m00 + left.m01 * right.m10;
            float m01 = left.m00 * right.m01 + left.m01 * right.m11;
            float m10 = left.m10 * right.m00 + left.m11 * right.m10;
            float m11 = left.m10 * right.m01 + left.m11 * right.m11;
            return new Matrix2x2(m00, m01, m10, m11);
        }

        /// <summary>
        /// Multiply a UnityEngine.Vector2 with a matrix. 
        /// </summary>
        /// <param name="left">Vector</param>
        /// <param name="matrix">Matrix</param>
        /// <returns>Vector2</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector2 operator *(Vector2 left, Matrix2x2 matrix)
        {
            return new Vector2(
                left.x * matrix.m00 + left.y * matrix.m10,
                left.x * matrix.m01 + left.y * matrix.m11);
        }

        /// <summary>
        /// Multiply a matrix by a scalar
        /// </summary>
        /// <param name="scalar">Scalar</param>
        /// <param name="matrix">Matrix</param>
        /// <returns>Multiplied matrix</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix2x2 operator *(float scalar, Matrix2x2 matrix)
        {
            return new Matrix2x2(matrix.m00 * scalar, matrix.m01 * scalar, matrix.m10 * scalar, matrix.m11 * scalar);
        }

        /// <summary>
        /// Multiply a matrix by a scalar
        /// </summary>
        /// <param name="scalar">Scalar</param>
        /// <param name="matrix">Matrix</param>
        /// <returns>Multiplied matrix</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Matrix2x2 operator *(Matrix2x2 matrix, float scalar)
        {
            return scalar * matrix;
        }

        /// <summary>
        /// Gets a row at a given column position.
        /// e.g column index 0 will get the first row [ - Row1 - ] or [ -x-, -y- ]
        /// </summary>
        /// <returns>Row of values</returns>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        public Vector2 GetRow(uint columnIndex)
        {
            if (columnIndex >= 2) throw new ArgumentOutOfRangeException();
            float x = this[columnIndex, 0];
            float y = this[columnIndex, 1];
            return new Vector2(x, y);
        }

        /// <summary>
        /// Gets a column at a given row position.
        /// e.g row index 0 will get the first column transposed([ - Column1 - ]) or transposed([ -x-, -y- ])
        /// </summary>
        /// <returns>Column of values</returns>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        public Vector2 GetColumn(uint rowIndex)
        {
            if (rowIndex >= 2) throw new ArgumentOutOfRangeException();
            float x = this[0, rowIndex];
            float y = this[1, rowIndex];
            return new Vector2(x, y);
        }

        /// <summary>
        /// Index 00 for column 1 row 1. Index 01 for column 1 row 2.
        /// Index 10 for column 2 row 1. Index 11 for column 2 row 2 
        /// </summary>
        /// <param name="column">What column to index into. Equivalent to Y-axis</param>
        /// <param name="row">What row to index into. Equivalent to X-axis</param>
        /// <exception cref="ArgumentOutOfRangeException">If one of the indices are incorrect
        /// then an ArgumentOutOfRangeException is thrown</exception>
        // https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/indexers/
        public float this[uint column, uint row]
        {
            get
            {
                if (column == 0 && row == 0) return m00;
                if (column == 0 && row == 1) return m01;
                if (column == 1 && row == 0) return m10;
                if (column == 1 && row == 1) return m11;
                throw new ArgumentOutOfRangeException();
            }
            set
            {
                if (column == 0 && row == 0) m00 = value;
                if (column == 0 && row == 1) m01 = value;
                if (column == 1 && row == 0) m10 = value;
                if (column == 1 && row == 1) m11 = value;
                throw new ArgumentOutOfRangeException();
            }
        }

        /// <summary>
        /// Indexes into the matrix with a 1D index. Not recommanded to use.
        /// returns the row index based on (index + 1) % 2 and for column index (index + 1) / 2
        /// where integer division is performed. Any index beyond 3 or smallar than 0 is considered out of range
        /// </summary>
        /// <param name="index">Index to used to retrieve a matrix value</param>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        public float this[uint index]
        {
            get
            {
                if (index == 0) return m00;
                if (index == 1) return m01;
                if (index == 2) return m10;
                if (index == 3) return m11;
                throw new ArgumentOutOfRangeException();
            }
            set
            {
                if (index == 0) m00 = value;
                if (index == 1) m01 = value;
                if (index == 2) m10 = value;
                if (index == 3) m11 = value;
                throw new ArgumentOutOfRangeException();
            }
        }
    }
}