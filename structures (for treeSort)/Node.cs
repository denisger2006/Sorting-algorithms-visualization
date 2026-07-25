namespace Визуализация_алгоритмов_сортировки
{
    public class Node<T>
        where T : IComparable<T>
    {
        public T Data { get; private set; }
        public Node<T> Left { get; private set; }
        public Node<T> Right { get; private set; }

        public Node(T data) => Data = data;

        public bool Add(T data)
        {
            var node = new Node<T>(data);

            var compResult = node.Data.CompareTo(Data);

            switch (compResult)
            {
                case < 0:
                    if (Left == null)
                    {
                        Left = new Node<T>(data);
                        return true;
                    }
                    return Left.Add(data);

                case >= 0:
                    if (Right == null)
                    {
                        Right = new Node<T>(data);
                        return true;
                    }
                    return Right.Add(data);
            }
        }
    }
}
