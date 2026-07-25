namespace Визуализация_алгоритмов_сортировки
{
    public static partial class SortingAlgs
    {
        public static void Down(int[] A, int k, int N)
        {
            while (2 * k + 1 < N)
            {
                int j = 2 * k + 1;

                if (j + 1 < N && A[j + 1] > A[j]) j++;

                if (A[k] > A[j]) break;

                Swap(A, k, j);
                k = j;
            }
        }

        public static void HeapSort(int[] A)
        {
            if (A == null || A.Length <= 1) return;

            int N = A.Length;

            for (int i = N / 2 - 1; i >= 0; i--) Down(A, i, N);

            for (int i = N - 1; i > 0; i--)
            {
                Swap(A, i, 0);
                Down(A, 0, i);
            }
        }
    }
}