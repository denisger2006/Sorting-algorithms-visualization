namespace Визуализация_алгоритмов_сортировки
{
    public static partial class SortingAlgs
    {
        public static void SelectionSort(int[] A)
        {
            if (A == null || A.Length <= 1) return;

            int N = A.Length;

            for (int i = 0; i < N - 1; i++)
            {
                int minIndex = i;
                for (int j = i + 1; j < N; j++)
                {
                    if (A[j] < A[minIndex])
                    {
                        minIndex = j;
                    }
                }

                Swap(A, i, minIndex);
            }
        }
    }
}
