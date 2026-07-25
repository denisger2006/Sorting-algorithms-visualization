namespace Визуализация_алгоритмов_сортировки
{
    public static partial class SortingAlgs
    {
        public static void BubbleSort(int[] A)
        {
            if (A == null || A.Length <= 1) return;

            int N = A.Length;

            for (int j = 0; j < N; j++)
            {
                bool isSwapped = false;

                for (int i = 0; i < N - j - 1; i++)
                {
                    if (A[i] > A[i + 1])
                    {
                        Swap(A, i, i + 1);
                        isSwapped = true;
                    }
                }

                if (!isSwapped) break;
            }
        }
    }
}
