using Assigment_01_Adv.Question_1;
using Assigment_01_Adv.Question_4;
using System.Collections;

namespace Assigment_01_Adv
{
    internal class Program
    {
        public static void ReverseArray(ArrayList Array)//ArrayList --> implemented class in .net can take elements in diff data type
        {
            int left = 0;
            int right = Array.Count - 1;

            while (left < right)
            {

                dynamic ?temp = Array[left];//Var --> we cannot change type after compile bec. , type determined in compile time , Dynamic --> the type determined in run time so we can change type


                Array[left] = Array[right];
                Array[right] = temp;


                left++;
                right--;
            }
         }

        public static List<int> GetEvenNumbers(List<int> numbers) //Function return int list & Take int list
        {
            List<int> EvenList = new List<int>(); //make New list

            foreach (int num in numbers)
            {
                if (num % 2 == 0) 
                {
                    EvenList.Add(num); 
                }
            }

            return EvenList;
        }

        public static int FirstNonRepeatedChar(string str)
        {
            Dictionary<char, int> charCount = new Dictionary<char, int>();

           
            foreach (char c in str)//count all letters
            {
                if (charCount.ContainsKey(c)) //ContainsKey --> check if key exist or no
                    charCount[c]++;
                else
                    charCount[c] = 1;
            }

            for (int i = 0; i < str.Length; i++)//loop 2nd time to find First Non Repeated Char
            {
                if (charCount[str[i]] == 1)
                    return i; 
            }

      
            return -1;//if there is no one 
        }

        static void Main()
        {
            #region Question 1
            /*
            var range = new Range<int>(10, 20);

            Console.WriteLine(range.IsInRange(15)); 
            Console.WriteLine(range.IsInRange(25)); 
            Console.WriteLine(range.Length());    
            */
            #endregion

            #region Question 2
            /*
            ArrayList myArray = new ArrayList() { 1, 2, 3, 4, 5 };
                Console.WriteLine("Before Reverse: ");
                foreach (var item in myArray)
                    Console.Write(item + " ");

                ReverseArray(myArray);

                Console.WriteLine("\nAfter Reverse: ");
                foreach (var item in myArray)
                    Console.Write(item + " ");
            */
            #endregion

            #region Question 3
            /*
            List<int> originalList = new List<int>() { 1, 2, 3, 4, 5, 6, 7, 8 };

           
            List<int> evenNumbers = GetEvenNumbers(originalList);

            Console.WriteLine("Even Numbers:");
            foreach (int num in evenNumbers)
            {
                Console.Write(num + " ");
            }
            */
            #endregion

            #region Question 4
            /*
            FixedSizeList<int> list = new FixedSizeList<int>(3);

            list.Add(10);
            list.Add(20);
            list.Add(30);

            Console.WriteLine(list.Get(0)); 
            Console.WriteLine(list.Get(2));
            */
            #endregion

            #region Question 5
            /*
            Console.WriteLine(FirstNonRepeatedChar("Maysoon"));  
            Console.WriteLine(FirstNonRepeatedChar("aabbccdd")); 
            Console.WriteLine(FirstNonRepeatedChar("asmaa")); 
            */
            #endregion
        }
    }
}
