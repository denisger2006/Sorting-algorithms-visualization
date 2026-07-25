namespace Визуализация_алгоритмов_сортировки
{
    public static partial class SortingAlgs
    {
        public static void CocktailSort(int[] A)
        {
            if (A == null || A.Length <= 1) return;

            int left = 0, right = A.Length - 1;

            while (left < right)
            {
                bool isSwapped = false;
                for (int i = left; i < right; i++)
                {
                    if (A[i] > A[i + 1])
                    {
                        Swap(A, i, i + 1);
                        isSwapped = true;
                    }
                }

                right--;
                if (!isSwapped) break;

                isSwapped = false;

                for (int i = right; i > left; i--)
                {
                    if (A[i - 1] > A[i])
                    {
                        Swap(A, i - 1, i);
                        isSwapped = true;
                    }
                }

                left++;
                if (!isSwapped) break;
            }

        }
    }
}