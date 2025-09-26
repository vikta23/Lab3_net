using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab1_Bereziuk.class_laba3
{
    public class Calculation1
    {
        private int a, b, c;
        public Calculation1()
        {
            a = 0; b = 0; c = 0;
        }

        public Calculation1(int a, int b, int c)
        {
            this.a = a; this.b = b; this.c = c;
        }

        public Calculation1(int[] numbers)
        {
            a = numbers[0]; b = numbers[1]; c = numbers[2];
        }

        public int A { get => a; set => a = value; }
        public int B { get => b; set => b=value; }
        public int C { get => c; set => c=value; }

        public int Calculate()
        {
            if (a > 0 || b > 0 || c > 0)
            {
                return (a + b + c) * (a + b + c);
            }
            else
            {
                return a * a + b * b + c * c;
            }
        }
    }
}
