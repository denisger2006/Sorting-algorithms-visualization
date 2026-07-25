namespace Визуализация_алгоритмов_сортировки
{
    public static partial class SortingAlgs
    {
        public static void ShellSort(int[] A)
        {
            if (A == null || A.Length <= 1) return;

            int N = A.Length;

            for (int step = N / 2; step >= 1; step /= 2)
            {
                for (int i = step; i < N; i++)
                {
                    int currElem = A[i];
                    int j = i - step;

                    //перед сравнением проверка - не произойдет ли выход за нижнюю границу массива?
                    while (j >= 0 && A[j] > currElem)
                    {
                        Set(A, j + step, A[j]);
                        j -= step;
                    }

                    Set(A, j + step, currElem);
                }
            }
        }
    }
}
