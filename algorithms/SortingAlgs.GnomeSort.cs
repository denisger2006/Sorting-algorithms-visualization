namespace Визуализация_алгоритмов_сортировки
{
    public static partial class SortingAlgs
    {
        public static void GnomeSort(int[] A)
        {
            if (A == null || A.Length <= 1) return;

            int N = A.Length;

            for (int i = 1; i < N;)
            {
                if (A[i - 1] > A[i])
                {
                    Swap(A, i - 1, i);
                    if (i > 1) i--;
                }
                else i++;
            }
        }
    }
}