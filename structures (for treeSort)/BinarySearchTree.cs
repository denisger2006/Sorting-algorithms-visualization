namespace Визуализация_алгоритмов_сортировки
{
    public class BinarySearchTree<T>
        where T : IComparable<T>
    {
        public Node<T> Root { get; private set; }
        public int Count { get; private set; }

        public void Insert(T data)
        {
            if (Root == null)
            {
                Root = new Node<T>(data);
                Count = 1;
                return;
            }

            var current = Root;

            if (Root.Add(data)) Count++;
        }

        public List<T> PreOrder()
        {
            if (Root == null) return new List<T>();
            return Preorder(Root);
        }

        public List<T> PostOrder()
        {

            if (Root == null) return new List<T>();
            return Postorder(Root);
        }

        public List<T> InOrder()
        {

            if (Root == null) return new List<T>();
            return Inorder(Root);
        }

        private List<T> Preorder(Node<T> node)
        {
            var list = new List<T>();

            if (node != null)
            {
                list.Add(node.Data);
                if (node.Left != null)
                    list.AddRange(Preorder(node.Left));
                if (node.Right != null)
                    list.AddRange(Preorder(node.Right));
            }

            return list;
        }

        private List<T> Postorder(Node<T> node)
        {
            var list = new List<T>();

            if (node != null)
            {
                if (node.Left != null)
                    list.AddRange(Postorder(node.Left));
                if (node.Right != null)
                    list.AddRange(Postorder(node.Right));
                list.Add(node.Data);
            }

            return list;
        }

        private List<T> Inorder(Node<T> node)
        {
            var list = new List<T>();

            if (node != null)
            {
                if (node.Left != null)
                    list.AddRange(Inorder(node.Left));
                list.Add(node.Data);
                if (node.Right != null)
                    list.AddRange(Inorder(node.Right));
            }

            return list;
        }
    }
}
