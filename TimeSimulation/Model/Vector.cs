using System.Numerics;

namespace TimeSimulation
{
    public readonly struct Vector<T> where T : INumber<T>
    {
        private readonly T _x, _y;
        public T x { get { return _x; } }
        public T y { get { return _y; } }

        public Vector(T x, T y)
        {
            _x = x;
            _y = y;
        }

        public static Vector<T> operator +(Vector<T> a, Vector<T> b) => new Vector<T>(a.x + b.x, a.y + b.y);
        public static Vector<T> operator -(Vector<T> a, Vector<T> b) => new Vector<T>(a.x - b.x, a.y - b.y);
        public static Vector<T> operator *(Vector<T> a, T b) => new Vector<T>(a.x * b, a.y * b);
        public static Vector<T> dynamic_scale<S>(Vector<T> a, S c) where S : INumber<T> => new Vector<T>((dynamic)a.x * c, (dynamic)a.y * c);
        // C# runtime dark magic
        public static bool operator ==(Vector<T> a, Vector<T> b) => a.x == b.x && a.y == b.y;
        public static bool operator !=(Vector<T> a, Vector<T> b) => !(a == b);

        public String ToString() => $"({_x.ToString()}, {_y.ToString()})";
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
        public Vector<T> RotateRight(int times)
        {
            times = times % 4;
            T a = x; T b = y; // Fooling C# ...
            return times switch
            {
                0 => this,
                1 => new Vector<T>(b, -a),
                2 => new Vector<T>(-a, -b),
                3 => new Vector<T>(-b, a),
            };
        }
    }
}

