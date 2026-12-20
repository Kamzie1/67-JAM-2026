using System;
using System.Collections.Generic;
using System.Linq;

namespace YANG.Core.Map
{
    public struct Position : IEquatable<Position>
    {
        public int X;
        public int Y;
        
        public Position(int x, int y)
        {
            this.X = x;
            this.Y = y;
        }

        /// <summary>
        /// Yields the neighbours of the Position
        /// </summary>
        /// <returns></returns>
        public IEnumerable<Position> Neighbours()
        {
            Position origin = new Position(0, 0);
            Axial a = this.ToAxial(origin);
            Direction d = Direction.NorthEast;
            for (int i = 0; i < 6; i++)
            {
                yield return a.Move(d).ToPosition(origin);
                d = d.Next();
            }
        }

        /// <summary>
        /// Converts to axial, where (0,0) in axial is center
        /// </summary>
        /// <param name="center"></param>
        /// <returns></returns>
        public Axial ToAxial(Position center)
        {
            int row = X;
            int col = Y;
            int q = col - (row + (row & 1)) / 2;
            int centerQ = center.Y - (center.X + (center.X & 1)) / 2;

            return new Axial(q - centerQ, row - center.X);
        }

        /// <summary>
        /// Checks if two positions are neighbours
        /// </summary>
        /// <param name="position"></param>
        /// <returns></returns>
        public bool AreNeighbours(Position position)
        {
            return Neighbours().Contains(position);
        }

        /// <summary>
        /// Calculates the distance between two positions
        /// </summary>
        /// <param name="position"></param>
        /// <returns></returns>
        public int Distance(Position position)
        {
            Position center = new Position(0, 0);
            Axial a = ToAxial(center);
            Axial b = position.ToAxial(center);
            return Math.Max(Math.Max(Math.Abs(a.Q-b.Q),  Math.Abs(a.R-b.R)), Math.Abs(a.S-b.S));
        }

        public readonly bool Equals(Position other)
        {
            return X == other.X && Y == other.Y;
        }
        
        /// <summary>
        /// Checks if a positions is inside a map
        /// </summary>
        /// <param name="rows"></param>
        /// <param name="cols"></param>
        /// <returns></returns>
        public bool IsValid(int rows, int cols)
        {
            return X >= 0 && Y >= 0 && X < rows && Y < cols;
        }

        public override bool Equals(object obj)
        {
            return obj is Position other && Equals(other);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(X, Y);
        }
        public override string ToString() => $"({X}, {Y})";
    }
}