using System.Collections;

namespace Section01
{
    internal class Program
    {
        #region Q2
        //static void ReverseArrayList(ArrayList list)
        //{
        //    int left = 0;
        //    int right = list.Count - 1;

        //    while (left < right)
        //    {
        //        // Swap elements at left and right indices
        //        object temp = list[left];
        //        list[left] = list[right];
        //        list[right] = temp;

        //        left++;
        //        right--;
        //    }
        //} 
        #endregion
        #region Q3
        //static List<int> GetEvenNumbers(List<int> numbers)
        //{
        //    return numbers.Where(n => n % 2 == 0).ToList();
        //} 


        #endregion
        #region Q5
        //static int FirstNonRepeatedCharIndex(string s)
        //{
        //    if (string.IsNullOrEmpty(s))
        //        return -1;

        //    Dictionary<char, int> charCount = new Dictionary<char, int>();

        //    foreach (char c in s)
        //    {
        //        if (charCount.ContainsKey(c))
        //            charCount[c]++;
        //        else
        //            charCount[c] = 1;
        //    }

        //    for (int i = 0; i < s.Length; i++)
        //    {
        //        if (charCount[s[i]] == 1)
        //            return i;
        //    }

        //    return -1; 
        //} 
        #endregion

        static void Main(string[] args)
        {
            #region Q1
            //Range<int> intRange = new Range<int>(10, 20);
            //Console.WriteLine(intRange);
            //Console.WriteLine($"Is 15 in range? {intRange.IsInRange(15)}");
            //Console.WriteLine($"Length: {intRange.Length()}");
            //Range<double> doubleRange = new Range<double>(1.5, 5.8);
            //Console.WriteLine(doubleRange);
            //Console.WriteLine($"Is 3.2 in range? {doubleRange.IsInRange(3.2)}");
            //Console.WriteLine($"Length: {doubleRange.Length()}"); 
            #endregion
            #region Q2
            //ArrayList list = new ArrayList { 1, 2, 3, 4, 5 };

            //Console.WriteLine("Original ArrayList:");
            //foreach (var item in list)
            //    Console.Write(item + " ");

            //ReverseArrayList(list);

            //Console.WriteLine("\nReversed ArrayList:");
            //foreach (var item in list)
            //    Console.Write(item + " "); 
            #endregion
            #region Q3
            //List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

            //List<int> evenNumbers = GetEvenNumbers(numbers);

            //Console.WriteLine("Even numbers:");
            //foreach (var num in evenNumbers)
            //{
            //    Console.Write(num + " ");
            //} 
            #endregion
            #region Q5
            //string input = "swiss";
            //int index = FirstNonRepeatedCharIndex(input);
            //Console.WriteLine($"Input: {input}");
            //Console.WriteLine($"Index of first non-repeated character: {index}"); 
            #endregion
        }
    }
}
