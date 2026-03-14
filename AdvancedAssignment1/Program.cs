using System;
using System.Collections;
using System.Collections.Generic;

namespace AdvancedAssignment1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // ===============================
            // Q1 Optimized Bubble Sort
            // ===============================
            int[] arr = { 5, 3, 8, 4, 2 };

            OptimizedBubbleSort(arr);

            Console.WriteLine("Sorted Array:");
            foreach (int n in arr)
                Console.Write(n + " ");


            // ===============================
            // Q2 Generic Range<T>
            // ===============================
            Range<int> range = new Range<int>(10, 20);

            Console.WriteLine("\n\nIs 15 in range? " + range.IsInRange(15));
            Console.WriteLine("Range Length: " + range.Length());


            // ===============================
            // Q3 Reverse ArrayList
            // ===============================
            ArrayList list = new ArrayList() { 1, 2, 3, 4, 5 };

            ReverseArrayList(list);

            Console.WriteLine("\nReversed ArrayList:");
            foreach (var item in list)
                Console.Write(item + " ");


            // ===============================
            // Q4 Get Even Numbers
            // ===============================
            List<int> numbers = new List<int>() { 1, 2, 3, 4, 5, 6 };

            List<int> evens = GetEvenNumbers(numbers);

            Console.WriteLine("\n\nEven Numbers:");
            foreach (var n in evens)
                Console.Write(n + " ");


            // ===============================
            // Q5 FixedSizeList
            // ===============================
            FixedSizeList<int> fixedList = new FixedSizeList<int>(3);

            fixedList.Add(10);
            fixedList.Add(20);
            fixedList.Add(30);

            Console.WriteLine("\n\nElement at index 1: " + fixedList.Get(1));


            // ===============================
            // Q6 First Non Repeated Character
            // ===============================
            string text = "leetcode";

            int index = FirstUniqueChar(text);

            Console.WriteLine("\nFirst Unique Character Index: " + index);
        }


        // ===============================
        // Q1 Optimized Bubble Sort
        // ===============================
        static void OptimizedBubbleSort(int[] arr)
        {
            bool swapped;

            for (int i = 0; i < arr.Length - 1; i++)
            {
                swapped = false;

                for (int j = 0; j < arr.Length - i - 1; j++)
                {
                    if (arr[j] > arr[j + 1])
                    {
                        int temp = arr[j];
                        arr[j] = arr[j + 1];
                        arr[j + 1] = temp;

                        swapped = true;
                    }
                }

                if (!swapped)
                    break;
            }
        }


        // ===============================
        // Q3 Reverse ArrayList
        // ===============================
        static void ReverseArrayList(ArrayList list)
        {
            int left = 0;
            int right = list.Count - 1;

            while (left < right)
            {
                object temp = list[left];
                list[left] = list[right];
                list[right] = temp;

                left++;
                right--;
            }
        }


        // ===============================
        // Q4 Get Even Numbers
        // ===============================
        static List<int> GetEvenNumbers(List<int> numbers)
        {
            List<int> result = new List<int>();

            foreach (int n in numbers)
            {
                if (n % 2 == 0)
                    result.Add(n);
            }

            return result;
        }


        // ===============================
        // Q6 First Non Repeated Character
        // ===============================
        static int FirstUniqueChar(string s)
        {
            Dictionary<char, int> freq = new Dictionary<char, int>();

            foreach (char c in s)
            {
                if (freq.ContainsKey(c))
                    freq[c]++;
                else
                    freq[c] = 1;
            }

            for (int i = 0; i < s.Length; i++)
            {
                if (freq[s[i]] == 1)
                    return i;
            }

            return -1;
        }
    }


    // ===============================
    // Q2 Range<T>
    // ===============================
    class Range<T> where T : IComparable<T>
    {
        public T Min { get; set; }
        public T Max { get; set; }

        public Range(T min, T max)
        {
            Min = min;
            Max = max;
        }

        public bool IsInRange(T value)
        {
            return value.CompareTo(Min) >= 0 && value.CompareTo(Max) <= 0;
        }

        public dynamic Length()
        {
            return (dynamic)Max - (dynamic)Min;
        }
    }


    // ===============================
    // Q5 FixedSizeList<T>
    // ===============================
    class FixedSizeList<T>
    {
        private T[] items;
        private int count = 0;

        public FixedSizeList(int capacity)
        {
            items = new T[capacity];
        }

        public void Add(T item)
        {
            if (count >= items.Length)
                throw new Exception("List is full");

            items[count++] = item;
        }

        public T Get(int index)
        {
            if (index < 0 || index >= count)
                throw new Exception("Invalid index");

            return items[index];
        }
    }
}