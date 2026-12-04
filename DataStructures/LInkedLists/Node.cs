namespace DataStructures.LinkedList
{
    public class Node<T>
    {
        public T Value;
        public Node<T> previous;
        public Node<T> next;

        public Node<T> Left;

        public Node<T> Right;
        public Node(T value, Node<T> previous = null, Node<T> next = null)
        {
            this.Value = value;
            this.previous = previous;
            this.next = next;
        }
    }
}
