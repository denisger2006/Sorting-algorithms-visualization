namespace Визуализация_алгоритмов_сортировки
{
    public static partial class SortingAlgs
    {
        public static Action<int, int> OnSwapEvent;
        public static Action<int, int> OnCompareEvent;
        public static Action<int, int> OnSetEvent;

        public static void Swap(int[] A, int index1, int index2)
        {
            OnSwapEvent?.Invoke(index1, index2);

            int temp = A[index1];
            A[index1] = A[index2];
            A[index2] = temp;
        }

        public static void Set(int[] A, int index, int value)
        {
            OnSetEvent?.Invoke(index, value);
            A[index] = value;
        }
    }

}