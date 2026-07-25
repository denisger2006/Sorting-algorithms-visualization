namespace Визуализация_алгоритмов_сортировки
{
    public static partial class SortingAlgs
    {
        public static void MergeSort(int [] A)
        {
            if (A == null || A.Length <= 1) return;
            MergeSortRecursive(A, 0, A.Length - 1);
        }

        private static void MergeSortRecursive(int[] A, int left, int right)
        {
            if (left < right)
            {
                int mid = left + (right - left) / 2;
                MergeSortRecursive(A, left, mid);
                MergeSortRecursive(A, mid + 1, right);
                Merge(A, left, mid, right);
            }
        }

        private static void Merge(int[] A, int left, int mid, int right)
        {
            int leftLen = mid - left + 1;
            int rightLen = right - mid;

            int[] leftArray = new int[leftLen];
            int[] rightArray = new int[rightLen];

            for (int i = 0; i < leftLen; ++i) leftArray[i] = A[left + i];
            for (int j = 0; j < rightLen; ++j) rightArray[j] = A[mid + 1 + j];

            int iLeft = 0, iRight = 0;
            int k = left;

            while (iLeft < leftLen && iRight < rightLen)
            {
                if (leftArray[iLeft] <= rightArray[iRight])
                {
                    Set(A, k, leftArray[iLeft]); 
                    iLeft++;
                }
                else
                {
                    Set(A, k, rightArray[iRight]); 
                    iRight++;
                }
                k++;
            }

            while (iLeft < leftLen) Set(A, k++, leftArray[iLeft++]);
            while (iRight < rightLen) Set(A, k++, rightArray[iRight++]);
        }
    }
}