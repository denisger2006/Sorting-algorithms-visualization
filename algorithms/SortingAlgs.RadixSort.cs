namespace Визуализация_алгоритмов_сортировки
{
    public static partial class SortingAlgs
    {
        // основное ограничение - только целые числа
        public static void RadixSort(int[] A)
        {
            if (A == null || A.Length <= 1) return;

            int N = A.Length;

            int min = A.Min();

            Transform(A, min);

            int radixCount = MaxRadixCount(A);

            var radixBuckets = new List<List<int>>(10);

            for (int i = 0; i < 10; i++)
            {
                radixBuckets
                .Add(new List<int>());
            }

            for (int count = 0; count < radixCount; count++)
            {
                //распределение по корзинам
                for (int i = 0; i < N; i++)
                {
                    int radix = GetRadix(A[i], count);
                    radixBuckets[radix].Add(A[i]);
                }

                //возврат обратно в массив
                int iA = 0;
                foreach (var bucket in radixBuckets)
                {
                    foreach (var item in bucket)
                        Set(A, iA++, item);   
                }

                //очистка корзин
                for (int i = 0; i < 10; i++)
                    radixBuckets[i].Clear();
            }

            Transform(A, min, subtract: false);
        }
    }
}