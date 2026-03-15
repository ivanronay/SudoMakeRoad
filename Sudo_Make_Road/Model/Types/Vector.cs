using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Sudo_Make_Road.Model.Types
{
    // A simple 2D vector struct that supports common Vector operations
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
        public static Vector<double> VectorFromPolar(double angle, double magnitude){
            return new Vector<double>(Math.Cos(angle)*magnitude,Math.Sin(angle)*magnitude);
        }
        public static Vector<T> operator +(Vector<T> a, Vector<T> b) => new Vector<T>(a.x + b.x, a.y + b.y);
        public static Vector<T> operator -(Vector<T> a, Vector<T> b) => new Vector<T>(a.x - b.x, a.y - b.y);
        public static Vector<T> operator *(Vector<T> a, T b) => new Vector<T>(a.x * b, a.y * b);
        public static bool operator ==(Vector<T> a, Vector<T> b) => a.x == b.x && a.y == b.y;
        public static bool operator !=(Vector<T> a, Vector<T> b) => !(a == b);

        public override string ToString() => $"({_x.ToString()}, {_y.ToString()})";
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
        public Vector<T> Rotate(bool toRight)
        {
            T a = x; T b = y; // Fooling C# ...
            if (toRight) return new Vector<T>(b, -a);
            else return new Vector<T>(-b, a);
        }

        public T dot(Vector<T> other) => x * other.x + y * other.y;
    }
}

