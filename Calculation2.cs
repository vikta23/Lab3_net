using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lab1_Bereziuk.class_laba3
{
    public class Calculation2
    {
        private int a, b;
        public Calculation2()
        {
            a = 0; b = 0;
        }

        public Calculation2(int a, int b)
        {
            this.a = a; this.b = b;
        }

        public Calculation2(int[] numbers)
        {
            a = numbers[0]; b = numbers[1];
        }

        public int A { get { return a; } }
        public int B { get { return b; } }
        
        public int CountNums()
        {
        if (a>b) 
                throw
                    new ArgumentOutOfRangeException("а має бути більшим за b");
            if (a == b) return 0;
            int count = 0;
            for (int i=a ; i<=b; i++)
            {
                if(i%29==0 && i%2==0 && i % 5 == 2)
                {
                    count++;
                }
            }
            return count;
        }
    }
}
