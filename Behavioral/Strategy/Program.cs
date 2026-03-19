using Sorting;
namespace Strategy
{
    internal class Program
    {
        //This is the client
        static void Main(string[] args)
        {
            int[] arr = { 5, 2, 9, 1, 5, 6 };

            //can set the sorting strategy easily at runtim
            Sorter sorter = new Sorter(new BubbleSort());
            sorter.SetSortingStrategy(new SelectionSort());


            //and adding new sorting techinques simply involves
            //creating a class, implementing ISortingStrategy, and using it in the client.

            sorter.Sort(arr, Comparer<int>.Default.Compare);
        }
    }
}
