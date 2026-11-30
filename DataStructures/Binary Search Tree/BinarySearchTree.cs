using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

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
            return DeleteRec(ref _root, value);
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

            return node;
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

        private bool DeleteMin(ref Node<T> node)
        {
            if (node.Left == null)
            {
                node = node.Right;
                return true;
            }
            return DeleteMin(ref node.Left);
        }

        private bool DeleteRec(ref Node<T> root, Tkey Value)
        {
            if (root == null)
                return false;

            int keyComparison = _KeyCompareFunc(root.Value, Value);

            if (keyComparison > 0)
                return DeleteRec(ref root.Left, Value);

            else if (keyComparison < 0)
                return DeleteRec(ref root.Right, Value);

            else
            {
                if (root.Left == null && root.Right == null)
                {
                    root = null;
                    return true;
                }
                else if (root.Left == null)
                {
                    root = root.Right;
                    return true;
                }
                else if (root.Right == null)
                {
                    root = root.Left;
                    return true;
                }
                else
                {
                    Node<T> successor = FindMin(root.Right);
                    root.Value = successor.Value;
                    return DeleteMin(ref root.Right);
                }
            }
        }

        #endregion
    }
}