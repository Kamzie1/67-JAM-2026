using System;
using UnityEditor.PackageManager.Requests;

namespace YANG.Core.Map
{
    public class Axial : IEquatable<Axial>
    {
        public int Q;
        public int R;
        
        public int S => -Q -R;
        public Axial(int q, int r)
        {
            Q = q;
            R = r;
        }

        /// <summary>
        /// Returns a corresponding direction
        /// </summary>
        /// <returns></returns>
        public Direction GetDirection()
        {
            switch ((Q, R))
            {
                case (1,-1): return Direction.NorthEast;
                case (0,-1): return Direction.NorthWest;
                case (1,0): return Direction.East;
                case (-1,0): return Direction.West;
                case (0,1): return Direction.SouthEast;
                case (-1,1): return Direction.SouthWest;
                default: return Direction.None;
            }
        }

        /// <summary>
        /// returns corresponding position in cartesian coordinates for center being the origin(0,0)
        /// </summary>
        /// <param name="center">the center of axial coordinate system in cartesian coordinate system</param>
        /// <returns>Corresponding position</returns>
        public Position ToPosition(Position center)
        {
            int row = R + center.X;
            int centerQ = center.Y - (center.X + (center.X & 1)) / 2;
            int q = Q + centerQ;
            int col = q + (row + (row & 1)) / 2;

            return new Position(row, col);
        }

        /// <summary>
        /// Moves by the axial coordinate
        /// </summary>
        /// <param name="axial"></param>
        /// <returns>A new axial coordinate</returns>
        public Axial Move(Axial axial)
        {
            return Move(axial, 1);
        }

        /// <summary>
        /// Moves in axial coordinate direction for a number of steps
        /// </summary>
        /// <param name="axial">axial coordinate direction</param>
        /// <param name="steps">number of steps</param>
        /// <returns>New axial coordinate</returns>
        public Axial Move(Axial axial, int steps)
        {
            return new Axial(Q + axial.Q*steps, R + axial.R*steps);
        }

        /// <summary>
        /// Moves in a direction
        /// </summary>
        /// <param name="dir">Direction to move in</param>
        /// <returns>New axial coordinate</returns>
        public Axial Move(Direction dir)
        {
            return Move(dir, 1);
        }

        /// <summary>
        /// Moves in a direction for number of steps
        /// </summary>
        /// <param name="dir">Direction to move in</param>
        /// <param name="steps">Number of steps</param>
        /// <returns>New axial coordinate</returns>
        public Axial Move(Direction dir, int steps)
        {
            return Move(dir.ToAxial(), steps);
        }

        public bool Equals(Axial other)
        {
            if (other is null) return false;
            if (ReferenceEquals(this, other)) return true;
            return Q == other.Q && R == other.R;
        }

        public override bool Equals(object obj)
        {
            if (obj is null) return false;
            if (ReferenceEquals(this, obj)) return true;
            if (obj.GetType() != GetType()) return false;
            return Equals((Axial)obj);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Q, R);
        }
    }
}