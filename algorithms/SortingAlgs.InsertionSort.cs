namespace Визуализация_алгоритмов_сортировки
{
    public static partial class SortingAlgs
    {
        public static void InsertionSort(int[] A)
        {
            if (A == null || A.Length <= 1) return;

            int minIndex = 0, N = A.Length;

            for (int i = 0; i < N; i++)
            {
                if (A[i] <A[minIndex])
                {
                    minIndex = i;
                }
            }

            Swap(A, minIndex, 0);

            for (int i = 2; i < N; i++)
            {
                int currElem = A[i];
                int j = i - 1;

                while (A[j] >currElem)
                {
                    Set(A, j + 1, A[j]);
                    j--;
                }

                Set(A, j + 1, currElem);
            }
        }
    }
}
