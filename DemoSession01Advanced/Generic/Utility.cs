namespace DemoSession01Advanced.Generic
{
    internal class Utility
    {
        public int Value { get; set; }//Object MEmeber
        public static void Swap<T>(ref T a, ref T b)
        {
            T temp = a;
            a=b;
            b=temp;
        }

        public static void PrintArray<T>(T[] items)
        {
            Console.WriteLine(string.Join(" , ", items));
        }

        public static T FindMax<T>(T[] items) where T : IComparable<T>
        {
            T max = items[0];
            foreach (T item in items)
            {
                //if (item > max)
                if (item.CompareTo(max) > 0)
                    max=item;
            }

            //T copied = (T)max.Clone();
            return max;
        }

    }
}
