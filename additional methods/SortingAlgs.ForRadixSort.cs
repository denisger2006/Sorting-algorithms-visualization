namespace Визуализация_алгоритмов_сортировки
{
    public static partial class SortingAlgs
    {
        public static int GetRadix(int number, int position)
        {
            for (int i = 0; i < position; i++)
            {
                number /= 10;
            }

            return number % 10;
        }

        public static int MaxRadixCount(int[] A)
        {
            int max = A.Max();
            int radixCount = 0;

            while (max > 0)
            {
                radixCount++;
                max /= 10;
            }

            return radixCount;
        }

        public static void Transform(int[] A, int min, bool subtract = true)
        {
            if (min >= 0) return;

            int n = A.Length;

            if (subtract)
            {
                for (int i = 0; i < n; i++)
                    A[i] -= min;
            }
            else
            {
                for (int i = 0; i < n; i++)
                    A[i] += min;
            }

        }
    }
}