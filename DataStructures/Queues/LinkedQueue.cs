using DataStructures;

namespace DataStructures.Queues
{
    public class LinkedQueue<T>
    {
        private EyadLinkedList<T> queue;

        public bool IsEmpty => queue.IsEmpty;

        public int Length => queue.Length;

        public void CheckEmptyErrorIf()
        {
            if (IsEmpty)
            {
                throw new InvalidOperationException("Queue is empty.");
            }
        }

        public LinkedQueue()
        {
            queue = new EyadLinkedList<T>();
        }

        public void Enqueue(T Value)
        {
            queue.InsertAtEnd(Value);
        }

        public void Dequeue()
        {
            CheckEmptyErrorIf();

            queue.DeleteFromBegining();
        }

        public T Peek()
        {
            CheckEmptyErrorIf();

            return queue[0];
        }

        public void Display()
        {
            Console.Write("Queue elements: ");
            queue.PrintList();
        }
    }
}