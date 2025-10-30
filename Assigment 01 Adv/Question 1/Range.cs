using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment_01_Adv.Question_1
{
    internal class Range<T> where T : IComparable<T>
    {
        public T? Maximum { get; set; }
        public T? Minimum { get;set; }

        public Range(T Min , T Max)
        {
            if(Min.CompareTo(Max) > 0) //Check That Min <= Max
            {
                throw new ArgumentException("Min Must be <= Max");
            }
            Maximum = Max;
            Minimum = Min;
        }

        public bool IsInRange(T Value)
        {
            return Value.CompareTo(Minimum) >= 0 && Value.CompareTo(Maximum) <=0;//Return True If Value >= min && Value <= Max
        }

        public double Length()
        {
            if(IsNumeric(typeof(T)))//if value numeric apply the body if not throw exception
            {
                double minVal = Convert.ToDouble(Minimum);
                double maxVal = Convert.ToDouble(Maximum);
                return maxVal - minVal;
            }
            throw new Exception("Enter a numeric value");
        }
        private static bool IsNumeric(Type t)
        {
            return t == typeof(byte) ||
                   t == typeof(sbyte) ||
                   t == typeof(short) ||
                   t == typeof(ushort) ||
                   t == typeof(int) ||
                   t == typeof(uint) ||
                   t == typeof(long) ||
                   t == typeof(ulong) ||
                   t == typeof(float) ||
                   t == typeof(double) ||
                   t == typeof(decimal);
        }


    }
}
