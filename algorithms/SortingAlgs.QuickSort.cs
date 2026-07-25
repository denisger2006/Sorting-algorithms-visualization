namespace Визуализация_алгоритмов_сортировки
{
    public static partial class SortingAlgs
    {
        public static void QuickSort(int[] A)
        {
            if (A == null || A.Length <= 1) return;

            int left = 0, right = A.Length - 1;

            QuickSortMethod(A, left, right);
        }

        private static void QuickSortMethod(int[] A, int left, int right)
        {
            if (left >= right) return;

            int i = left, j = right;
            int mid = (left + right) / 2;
            int pivot = A[mid];

            while (i <= j)
            {
                while (A[i] < pivot) i++;
                while (A[j] > pivot) j--;

                if (i <= j)
                {
                    Swap(A, i, j);
                    i++; j--;
                }
            }

            QuickSortMethod(A, left, j);
            QuickSortMethod(A, i, right);
        }
    }
}