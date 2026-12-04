using DataStructures.LinkedList;

namespace DataStructures.Queues
{
    public class LinkedQueue<T>
    {
        private DataStructures.LinkedList.LinkedList<T> queue;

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
            queue = new DataStructures.LinkedList.LinkedList<T>();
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