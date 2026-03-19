namespace Sorting;

interface ISortingStrategy
{
    public abstract void Sort<T>(T[] arr, Comparison<T> comp);
}

class BubbleSort : ISortingStrategy
{
    public void Sort<T>(T[] arr, Comparison<T> comp)
    {
        for (int i = 0; i < arr.Length - 1; i++)
        {
            for (int j = 0; j < arr.Length - i - 1; j++)
            {
                if (comp(arr[j], arr[j + 1]) > 0)
                {
                    // Swap arr[j] and arr[j + 1]
                    T temp = arr[j];
                    arr[j] = arr[j + 1];
                    arr[j + 1] = temp;
                }
            }
        }
    }
}

class SelectionSort : ISortingStrategy
{
    public void Sort<T>(T[] arr, Comparison<T> comp)
    {
        int n = arr.Length;
        for (int i = 0; i < n - 1; i++)
        {
            int minIndex = i;
            for (int j = i + 1; j < n; j++)
            {
                if (comp(arr[j], arr[minIndex]) < 0)
                {
                    minIndex = j;
                }
            }
            // Swap arr[i] and arr[minIndex]
            T temp = arr[i];
            arr[i] = arr[minIndex];
            arr[minIndex] = temp;
        }
    }
}

class Sorter
{
    //This is the context. The important part is that the context does not have to change when choosing a new strategy. You simply supply it through the constructor or setter.
    private ISortingStrategy _sortingStrategy;

    public Sorter(ISortingStrategy sortingStrategy)
    {
        _sortingStrategy = sortingStrategy;
    }

    public void SetSortingStrategy(ISortingStrategy sortingStrategy)
    {
        _sortingStrategy = sortingStrategy;
    }

    public void Sort<T>(T[] arr, Comparison<T> comp)
    {
        _sortingStrategy.Sort(arr, comp);
    }

}
