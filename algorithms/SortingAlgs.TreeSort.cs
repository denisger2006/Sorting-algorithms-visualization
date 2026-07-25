namespace Визуализация_алгоритмов_сортировки
{
    public static partial class SortingAlgs
    {
        public static void TreeSort(int[] array)
        {
            var tree = new BinarySearchTree<int>();

            foreach (var item in array)
            {
                tree.Insert(item);
            }

            var sortedArray = tree.InOrder().ToArray();

            for (int i = 0; i < sortedArray.Length; i++)
            {
                Set(array, i, sortedArray[i]);
            }
        }
    }
}