using DataStructures.LinkedList;
namespace DataStructures.Binary_Search_Tree
{
    public class BinarySearchTree<T, Tkey>
    {
        #region Fields

        private Node<T> _root;
        private Comparison<T> _comparison;
        private Func<T, Tkey, int> _KeyCompareFunc;



        #endregion

        #region Properties

        public int Count
        {
            get { return CountRecursive(_root); }

        }

        public int Height
        {
            get { return GetHeight(_root); }
        }

        #endregion

        #region Constructors

        public BinarySearchTree(Comparison<T> comparison, Func<T, Tkey, int> keyCompareFunc)
        {
            _comparison = comparison;
            _KeyCompareFunc = keyCompareFunc;
        }

        #endregion

        #region Public Methods

        public void Insert(T value)
        {
            _root = InsertRecursive(_root, value);

        }

        public Node<T>? SearchForValue(Tkey value)
        {
            return SearchForValueRecursive(_root, value);
        }

        public bool ValueExists(Tkey value)
        {
            return SearchForValue(value) != null;
        }

        public bool Delete(Tkey value)
        {
            bool isDeleted = DeleteRec(ref _root, value);
            return isDeleted;
        }

        public void Print(Node<T>? root)
        {
            if (root == null)
                return;
            Print(root.Left);
            Console.WriteLine(root.Value);
            Print(root.Right);
        }

        public void PrintBfs()
        {
            if (_root == null)
                return;
            Queue<Node<T>> queue = new Queue<Node<T>>();
            queue.Enqueue(_root);
            while (queue.Count > 0)
            {
                Node<T> current = queue.Dequeue();
                Console.WriteLine(current.Value);
                if (current.Left != null)
                    queue.Enqueue(current.Left);
                if (current.Right != null)
                    queue.Enqueue(current.Right);
            }
        }

        #endregion

        #region Private Methods


        private Node<T> InsertRecursive(Node<T> node, T value)
        {
            if (node == null)
                return new Node<T>(value);

            int comparison = _comparison(value, node.Value);

            if (comparison < 0) //smaller than the current node, go left
                node.Left = InsertRecursive(node.Left, value);


            else if (comparison > 0) //greater than the current node, go right
                node.Right = InsertRecursive(node.Right, value);


            return Balance(node);
        }

        private int CountRecursive(Node<T> node)
        {
            if (node == null)
                return 0;

            return 1 + CountRecursive(node.Left) + CountRecursive(node.Right);
        }

        private Node<T>? SearchForValueRecursive(Node<T> node, Tkey value)
        {
            if (node == null)
                return null;

            int keyComparison = _KeyCompareFunc(node.Value, value);

            if (keyComparison == 0)
                return node;

            else if (keyComparison > 0)
                return SearchForValueRecursive(node.Left, value);

            else
                return SearchForValueRecursive(node.Right, value);
        }

        private Node<T> FindMin(Node<T> root)
        {
            if (root is null || root.Left is null)
                return root;

            return FindMin(root.Left);
        }

        private void DeleteMin(ref Node<T> node)
        {
            if (node.Left == null)
            {
                node = node.Right;
                return;
            }

            DeleteMin(ref node.Left);
            node = Balance(node);
        }

        private bool DeleteRec(ref Node<T> root, Tkey value)
        {
            if (root == null)
                return false;

            bool isDeleted;
            int keyComparison = _KeyCompareFunc(root.Value, value);

            if (keyComparison > 0)
            {
                isDeleted = DeleteRec(ref root.Left, value);
            }
            else if (keyComparison < 0)
            {
                isDeleted = DeleteRec(ref root.Right, value);
            }
            else
            {
                if (root.Left == null)
                {
                    root = root.Right; // Handles both 0-child (null) and right-only child
                    return true;       // Already balanced (or null)
                }
                else if (root.Right == null)
                {
                    root = root.Left;  // Left-only child
                    return true;       // Already balanced
                }
                else
                {
                    Node<T> successor = FindMin(root.Right);
                    root.Value = successor.Value;
                    DeleteMin(ref root.Right);
                    isDeleted = true; // The node was found and deleted, but we need to balance the tree
                }
            }

            if (isDeleted)
                root = Balance(root); // Runs for the 2-child case AND every ancestor on the way up

            return isDeleted;
        }




        private void RotateRight(ref Node<T> root)
        {
            if (root == null || root.Left == null)
                return;

            Node<T> newRoot = root.Left;
            root.Left = newRoot.Right;
            newRoot.Right = root;
            root = newRoot;
        }

        private void RotateLeft(ref Node<T> root)
        {
            if (root == null || root.Right == null)
                return;

            Node<T> newRoot = root.Right;
            root.Right = newRoot.Left;
            newRoot.Left = root;
            root = newRoot;
        }


        private int GetHeight(Node<T>? root)
        {
            if (root is null)
            {
                return 0;
            }

            return 1 + Math.Max(GetHeight(root.Left), GetHeight(root.Right));
        }

        private Node<T> Balance(Node<T> root)
        {
            if (root == null)
                return null;
            int balanceFactor = GetBalanceFactor(root);
            if (balanceFactor > 1) // left heavy
            {
                if (GetBalanceFactor(root.Left) < 0) // left-right case
                    RotateLeft(ref root.Left);
                RotateRight(ref root);
            }
            else if (balanceFactor < -1) // right heavy
            {
                if (GetBalanceFactor(root.Right) > 0) // right-left case
                    RotateRight(ref root.Right);
                RotateLeft(ref root);
            }
            return root;
        }

        private int GetBalanceFactor(Node<T>? node)
        {
            if (node is null)
                return 0;

            return GetHeight(node.Left) - GetHeight(node.Right);

        }
        #endregion
    }
}