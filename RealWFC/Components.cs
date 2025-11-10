using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RealWFC
{
    internal class Components
    {
        (int, int) startPos = (0, 0);
        public int[] components = new int[9];
        public Func<int[,], (int, int), int, bool>[] rules = new Func<int[,], (int, int), int, bool>[3];

        public void SetUp()
        {
            for (int i = 0; i < components.Length; i++)
            {
                components[i] = (i + 1);
            }

            //Checks if square is empty
            rules[0] = (map, pos, value) =>
            {
                if (map[pos.Item1, pos.Item2] != 0)
                    return false;

                return true;
            };

            //Checks if the value is not already in place horizontally or vertically
            rules[1] = (map, pos, value) =>
            {
                for (int i = 0; i < map.GetLength(0); i++)
                {
                    if (value == map[pos.Item1, i])
                        return false;
                }

                for (int i = 0; i < map.GetLength(1); i++)
                {
                    if (value == map[i, pos.Item2])
                        return false;
                }

                return true;
            };

            //Checks that the sub-square does not contain the value
            rules[2] = (map, pos, value) =>
            {

                startPos.Item1 = pos.Item1 - pos.Item1 % 3;

                startPos.Item2 = pos.Item2 - pos.Item2 % 3;

                for (int i = 0; i < 3; i++)
                {
                    for (int j = 0; j < 3; j++)
                    {
                        if (map[startPos.Item1 + i, startPos.Item2 + j] == value)
                            return false;

                    }
                }

                return true;
            };
        }
    }

    /*
     * ----------------------------
     * |__|__|__|__|__|__|__|__|__| 0
     * |__|__|__|__|__|__|__|__|__|
     * |__|__|__|__|__|__|__|__|__| 2
     * |__|__|__|__|__|__|__|__|__| 3
     * |__|__|__|__|__|__|__|__|__| 
     * |__|__|__|__|__|__|__|__|__| 5
     * |__|__|__|__|__|__|__|__|__| 6
     * |__|__|__|__|__|__|__|__|__|
     * |__|__|__|__|__|__|__|__|__| 8
     *  0      2  3     5  6     8  
     */
}
