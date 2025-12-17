namespace _1217_05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] arr = { 89, 34, 78, 45 };
            BubbleSort(arr,0);
            Console.WriteLine(string.Join(", ", arr));

            BubbleSort(arr, 1);
            Console.WriteLine(string.Join(", ", arr));

            BubbleSort(arr, 2);
            Console.WriteLine(string.Join(", ", arr));
        }

        static void BubbleSort(int[] data , int j)
        {
            if (data[j] > data[ j+1 ])
            {
                int temp = data[j];
                data[j] = data[j + 1];
                data[j + 1] = temp;
            }
        }
    }
}
