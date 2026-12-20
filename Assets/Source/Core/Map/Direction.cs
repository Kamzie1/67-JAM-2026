namespace YANG.Core.Map
{
    public enum Direction
    {
         NorthEast,
         NorthWest,
         East,
         West,
         SouthEast,
         SouthWest,
         None
    }

    public static class DirectionEnum
    {
        /// <summary>
        /// Returns opposite direction
        /// </summary>
        /// <param name="dir"></param>
        /// <returns></returns>
        public static Direction Opposite(this Direction dir)
        {
            switch (dir)
            {
                case Direction.NorthEast: return Direction.SouthWest;
                case Direction.NorthWest : return Direction.SouthEast;
                case Direction.East : return Direction.West;
                case Direction.West : return Direction.East;
                case Direction.SouthEast : return Direction.NorthWest;
                case Direction.SouthWest: return Direction.NorthEast;
                default: return Direction.None;
            }
        }

        /// <summary>
        /// Rotates Direction by number of steps
        /// </summary>
        /// <returns></returns>
        public static Direction Rotate(this Direction dir, int steps)
        {
            Direction result = dir;
            if (steps < 0)
            {
                for(int i=steps; i<0; i++)
                {
                    result = result.Back();
                }
            }
            else
            {
                for(int i=0; i<steps; i++)
                {
                    result = result.Next();
                }
            }
            return result;
        }

        /// <summary>
        /// Rotates bvy exactly one step to the right
        /// </summary>
        /// <param name="dir"></param>
        /// <returns></returns>
        public static Direction Next(this Direction dir)
        {
            switch(dir) {
                case Direction.NorthEast : return Direction.East;
                case Direction.NorthWest : return Direction.NorthEast;
                case Direction.East :
                    return Direction.SouthEast;
                case Direction.West :
                    return Direction.NorthWest;
                case Direction.SouthEast :
                    return Direction.SouthWest;
                case Direction.SouthWest :
                    return Direction.West;
                default: return Direction.None;
            }
        }

        /// <summary>
        /// Rotates exactly one step to the left
        /// </summary>
        /// <param name="dir"></param>
        /// <returns></returns>
        public static Direction Back(this Direction dir)
        {
            switch(dir) {
                case Direction.NorthEast : return Direction.NorthWest;
                case Direction.NorthWest : return Direction.West;
                case Direction.East :
                    return Direction.NorthEast;
                case Direction.West :
                    return Direction.SouthWest;
                case Direction.SouthEast :
                    return Direction.East;
                case Direction.SouthWest :
                    return Direction.SouthEast;
                default: return Direction.None;
            }
        }

        /// <summary>
        /// Returns a corresponding axial coordinate
        /// </summary>
        /// <param name="dir"></param>
        /// <returns></returns>
        public static Axial ToAxial(this Direction dir)
        {
            switch (dir)
            {
                case Direction.NorthEast: return new Axial(1, -1);
                case Direction.NorthWest: return new Axial(0, -1);
                case Direction.East: return new Axial(1, 0);
                case Direction.West: return new Axial(-1, 0);
                case Direction.SouthEast: return new Axial(0, 1);
                case Direction.SouthWest: return new Axial(-1, 1);
                default: return new Axial(0, 0);
            }
        }
    }
}