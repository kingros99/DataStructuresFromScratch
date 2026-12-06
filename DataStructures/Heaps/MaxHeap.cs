using System;
using System.Collections.Generic;
using System.Text;

namespace DataStructures.Heaps
{
    public class MaxHeap
    {
        private List<int> heap;

        public int Count => heap.Count;

        public int MaxValue => Peek();

        public MaxHeap(int size)
        {
            heap = new List<int>(size);
        }

        public void Insert(int value)
        {
            heap.Add(value);
            HeapifyUp(Count - 1);
        }

        public void HeapifyUp(int index)
        {
            while (index > 0)
            {
                bool heapifyUp = heap[ParentIndex(index)] < heap[index];

                if (!heapifyUp) break;

                (heap[index], heap[ParentIndex(index)]) = (heap[ParentIndex(index)], heap[index]);

                index = ParentIndex(index);
            }
        }

        public int Peek()
        {
            if (Count == 0) throw new InvalidOperationException("Heap is empty.");

            return heap[0];
        }

        public int Delete()
        {
            if (Count == 0) throw new InvalidOperationException("Heap is empty.");

            int value = heap[0];
            heap[0] = heap[Count - 1];
            heap.RemoveAt(Count - 1);

            if (Count > 0) HeapifyDown(0);

            return value;
        }

        public void HeapifyDown(int index)
        {
            while (index < Count)
            {
                if (LeftChildIndex(index) >= Count) break;

                int right = RightChildIndex(index) < Count ? RightChildIndex(index) : LeftChildIndex(index);

                int chosen = heap[LeftChildIndex(index)] < heap[right] ? right : LeftChildIndex(index);

                bool heapifyDown = heap[index] < heap[chosen];

                if (!heapifyDown) break;

                (heap[index], heap[chosen]) = (heap[chosen], heap[index]);

                index = chosen;
            }
        }

        private int ParentIndex(int index)
        {
            return (index - 1) / 2;
        }

        private int LeftChildIndex(int index)
        {
            return 2 * index + 1;
        }

        private int RightChildIndex(int index)
        {
            return 2 * index + 2;
        }
    }
}
