using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pacman
{
    public class Ghost
    {
        public int i;
        public int j;
        public int previousI = 0;
        public int previousJ = 0;
        public char CurrentChar = ' ';

        public Ghost(int startI, int startJ)
        {
            i = startI;
            j = startJ;
        }
    }
}
