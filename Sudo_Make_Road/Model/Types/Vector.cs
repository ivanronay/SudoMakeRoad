using MessagePack;
using Sudo_Make_Road.Model.Types.Enums;
using System.Numerics;


namespace Sudo_Make_Road.Model.Types
{
    // A simple 2D vector struct that supports common Vector operations
    [MessagePackObject(AllowPrivate = true)]
    public struct Vector<T> where T : INumber<T>
    {
        #region Attributes
        [Key(0)]
        public T x { get; private set; }
        [Key(1)]
        public T y { get; private set; }
        #endregion

        #region Constructors
        public Vector(T x, T y)
        {
            this.x = x;
            this.y = y;
        }
        public Vector()
        {
            x = T.Zero; y = T.Zero;
        }
        #endregion

        #region Operators
        public static Vector<T> operator +(Vector<T> a, Vector<T> b) => new Vector<T>(a.x + b.x, a.y + b.y);
        public static Vector<T> operator -(Vector<T> a, Vector<T> b) => new Vector<T>(a.x - b.x, a.y - b.y);
        public static Vector<T> operator -(Vector<T> a) => new Vector<T>(-a.x, -a.y);
        public static Vector<T> operator *(Vector<T> a, T b) => new Vector<T>(a.x * b, a.y * b);
        public static Vector<T> operator *(T b, Vector<T> a) => new Vector<T>(a.x * b, a.y * b);
        public static Vector<T> operator *(Vector<T> a, (T x, T y) b) => new Vector<T>(a.x * b.x, a.y * b.y);
        public static T operator *(Vector<T> a, Vector<T> b) => a.x * b.x + a.y * b.y;
        public static Vector<T> operator /(Vector<T> a, T b) => new Vector<T>(a.x / b, a.y / b);
        public static bool operator ==(Vector<T> a, Vector<T> b) => a.x == b.x && a.y == b.y;
        public static bool operator !=(Vector<T> a, Vector<T> b) => !(a == b);
        public T dot(Vector<T> other) => x * other.x + y * other.y;
        public Vector<T> Rotate90(bool toRight)
        {
            T a = x; T b = y; // Fooling C# ...
            if (toRight) return new Vector<T>(-b, a);
            else return new Vector<T>(b, -a);
        }
        #endregion

        #region For Coding Experience
        public override string ToString() => $"({x.ToString()}, {y.ToString()})";
        public override bool Equals(object? obj)
        {
            if (obj == null) return false;
            if (obj is Vector<T> pos)
            {
                return this == pos;
            }
            return false;
        }
        public override int GetHashCode() => (x, y).GetHashCode();
        public void Deconstruct(out T X, out T Y)
        {
            // for tuples i.e. (x,y) = vector;
            X = x;
            Y = y;
        }
        #endregion

        #region Norms
        public T OneNorm() => T.Abs(x) + T.Abs(y);
        public T InfNorm() => T.Max(T.Abs(x), T.Abs(y));
        #endregion
    }

    public static class Vector
    {
        #region Const types
        public static readonly Vector<int> ZERO = new Vector<int>();
        public static readonly Vector<int> UP = new Vector<int>(0, -1);
        public static readonly Vector<int> DOWN = new Vector<int>(0, 1);
        public static readonly Vector<int> LEFT = new Vector<int>(-1, 0);
        public static readonly Vector<int> RIGHT = new Vector<int>(1, 0);
        public static readonly Vector<int>[] Directions = { UP, LEFT, DOWN, RIGHT };
        #endregion

        #region Factories and Conversion
        public static Vector<double> FromPolar(double angle, double magnitude) => new Vector<double>(Math.Cos(angle) * magnitude, Math.Sin(angle) * magnitude);
        public static Vector<double> Rotate(Vector<double> vec, double angleInRadians)
        {
            double cos = Math.Cos(angleInRadians);
            double sin = Math.Sin(angleInRadians);
            double newX = (vec.x * cos - vec.y * sin);
            double newY = (vec.x * sin + vec.y * cos);
            return new Vector<double>(newX, newY);
        }
        public static Vector<int> DoubleToInt(Vector<double> vec) => new Vector<int>((int)vec.x, (int)vec.y);
        public static Vector<int> FloatToInt(Vector<float> v) => new Vector<int>((int)v.x, (int)v.y);
        public static Vector<double> IntToDouble(Vector<int> v) => new Vector<double>((double)v.x, (double)v.y);
        public static Vector<float> IntToFloat(Vector<int> v) => new Vector<float>((float)v.x, (float)v.y);
        public static Vector<double> FloatToDouble(Vector<float> v) => new Vector<double>((double)v.x, (double)v.y);
        public static Vector<float> DoubleToFloat(Vector<double> v) => new Vector<float>((float)v.x, (float)v.y);
        public static Vector<int> FromConnection(Connection conn)
        {
            int x = 0, y = 0;
            if (conn.HasFlag(Connection.UP)) y -= 1;
            if (conn.HasFlag(Connection.DOWN)) y += 1;
            if (conn.HasFlag(Connection.LEFT)) x -= 1;
            if (conn.HasFlag(Connection.RIGHT)) x += 1;
            return new Vector<int>(x, y);
        }
        #endregion

        #region Norms
        public static Vector<double> NormalizeTwo(Vector<double> vec) => vec / TwoNorm(vec);
        public static Vector<double> NormalizeTwo(Vector<int> vec) => IntToDouble(vec) / TwoNorm(vec);
        public static double TwoNorm(Vector<double> vec) => Math.Sqrt(vec.x * vec.x + vec.y * vec.y);
        public static double TwoNorm(Vector<float> vec) => Math.Sqrt(vec.x * vec.x + vec.y * vec.y);
        public static double TwoNorm(Vector<int> vec) => Math.Sqrt(vec.x * vec.x + vec.y * vec.y);
        public static double TwoNormSquared(Vector<double> vec) => vec.x * vec.x + vec.y * vec.y;
        public static double TwoNormSquared(Vector<float> vec) => vec.x * vec.x + vec.y * vec.y;
        public static double TwoNormSquared(Vector<int> vec) => vec.x * vec.x + vec.y * vec.y;
        public static double PNorm(int p, Vector<double> vec) => Math.Pow(Math.Pow(Math.Abs(vec.x), p) + Math.Pow(Math.Abs(vec.y), p), 1.0d / p);
        public static double PNorm(int p, Vector<float> vec) => Math.Pow(Math.Pow(Math.Abs(vec.x), p) + Math.Pow(Math.Abs(vec.y), p), 1.0d / p);
        public static double PNorm(int p, Vector<int> vec) => Math.Pow(Math.Pow(Math.Abs(vec.x), p) + Math.Pow(Math.Abs(vec.y), p), 1.0d / p);
        #endregion
    }
}

