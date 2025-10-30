using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment_01_Adv.Question_4
{
    internal class FixedSizeList <T>
    {
        private T[] Numbers;
        private int count;//Count OF Elements in lists
        private int Capacity;

        public FixedSizeList(int capacity)
        {
            

           this. Capacity = capacity;
            Numbers = new T[this.Capacity];//Make List With the specific Size
            count = 0;  

        }

        public void Add (T item)
        {
            if (count >= Capacity)
                throw new Exception("List is full");

           Numbers[count] = item;
            count++;
        }
        public T Get (int index)
        {
            if (index < 0 || index >= count)
                throw new Exception("Invalid index");

            return this.Numbers[index];
        }
    }
}
