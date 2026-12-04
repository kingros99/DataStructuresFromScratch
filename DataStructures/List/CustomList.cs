using Microsoft.VisualBasic;
using System.Collections;
using System.Runtime.Intrinsics.X86;
using System.Text.RegularExpressions;

namespace DataStructures.List
{
    internal class CustomList<T> : IEnumerable<T>, ICollection<T>, IList<T>
    {
        #region Fields

        private T[] _Items;
        private const int DefaultCapacity = 4;
        private int _Capacity = DefaultCapacity;
        private readonly IEqualityComparer<T> _Comparer = EqualityComparer<T>.Default;
        private Stack<T> _Stack;
        #endregion

        #region Properties

        public int Count { get; private set; }

        public bool IsReadOnly => false;

        public T this[int index]
        {
            get
            {
                if (index < 0 || index >= Count)
                    throw new IndexOutOfRangeException();

                return _Items[index];
            }
            set
            {
                if (index < 0 || index >= Count)
                    throw new IndexOutOfRangeException();

                _Items[index] = value;
            }
        }

        public List<T> this[string indexes]
        {
            get
            {
                if (string.IsNullOrEmpty(indexes))
                    throw new ArgumentNullException();

                string[] indexesArray = indexes.Split(',');
                List<T> list = new List<T>();

                foreach (string indexStr in indexesArray)
                {
                    if (!int.TryParse(indexStr, out int index))
                        continue;

                    if (index < 0 || index >= Count)
                        continue;

                    list.Add(_Items[index]);
                }

                return list;
            }
        }

        #endregion

        #region Constructors

        public CustomList()
        {
            _Items = new T[_Capacity];
            _Stack = new Stack<T>();
        }

        public CustomList(IEqualityComparer<T> comparer) : this()
        {
            if (comparer != null) //as we cant assign directly
                _Comparer = comparer;
        }

        public CustomList(int capacity)
        {
            if (capacity <= 0)
                throw new ArgumentException("Capacity must be greater than zero.");

            _Capacity = capacity;
            _Items = new T[_Capacity];
            _Stack = new Stack<T>();
        }

        public CustomList(IEnumerable<T> collection)
        {
            _Items = new T[collection.Count()];

            Count = collection.Count();
            _Capacity = collection.Count();
            int index = 0;
            foreach (T item in collection)
            {
                _Items[index++] = item;
            }
            _Stack = new Stack<T>();
        }

        #endregion

        #region Add Methods

        public void Add(T item)
        {
            if (Count == _Capacity)
                _Resize();

            _Items[Count++] = item;
        }

        public void AddRange(IEnumerable<T> collection)
        {
            foreach (T item in collection)
            {
                Add(item);
            }
        }

        public void AddNonNullRange(IEnumerable<T> collection)
        {
            foreach (T item in collection)
            {
                if (item is not null)
                {
                    Add(item);
                }
            }
        }

        #endregion

        #region Insert Methods

        public void Insert(int index, T item)
        {
            if (index < 0 || index > Count)
                throw new ArgumentOutOfRangeException(nameof(index));

            if (Count + 1 > _Capacity)
                _Resize();

            _ShiftRight(index, 1);
            _Items[index] = item;
            Count++;
        }

        public void InsertRange(int index, IEnumerable<T> collection)
        {
            if (collection is null)
                throw new ArgumentNullException(nameof(collection));

            if (index < 0 || index > Count)
                throw new ArgumentOutOfRangeException(nameof(index));

            int numberOfItemsToAdd = collection.Count();

            if (numberOfItemsToAdd == 0)
                return;

            while (Count + numberOfItemsToAdd > _Capacity)
            {
                _Resize();
            }

            _ShiftRight(index, numberOfItemsToAdd);

            foreach (var item in collection)
            {
                _Items[index++] = item;
            }

            Count += numberOfItemsToAdd;
        }

        #endregion

        #region Remove Methods

        public bool Remove(T item, IEqualityComparer<T> compare = null)
        {
            int index = IndexOf(item, compare);

            if (index == -1)
                return false;

            RemoveAt(index);
            return true;
        }

        public bool Remove(T item)
        {
            int index = IndexOf(item);

            if (index == -1)
                return false;

            RemoveAt(index);
            return true;
        }

        public void RemoveAt(int index)
        {
            if (index < 0 || index >= Count)
                throw new ArgumentOutOfRangeException(nameof(index));

            _Stack.Push(_Items[index]); // Pushed safely here once
            _ShiftLeft(index);
            Count--;
            _Items[Count] = default;
        }

        public void RemoveRange(int index, int numberOfItemsToRemove)
        {
            if (index < 0 ||
                index >= Count ||
                numberOfItemsToRemove < 0 ||
                numberOfItemsToRemove > Count ||
                index + numberOfItemsToRemove > Count)
            {
                throw new ArgumentOutOfRangeException(nameof(index));
            }

            for (int i = index; i + numberOfItemsToRemove < Count; i++)
            {
                _Stack.Push(_Items[i]);
                _Items[i] = _Items[i + numberOfItemsToRemove];
            }

            while (numberOfItemsToRemove > 0)
            {
                _Items[--Count] = default;
                numberOfItemsToRemove--;
            }
        }

        public void RemoveAll(Predicate<T> predicate)
        {
            if (predicate == null)
                throw new ArgumentNullException(nameof(predicate));

            // Looping backwards prevents skipping elements during shifts
            for (int i = Count - 1; i >= 0; i--)
            {
                if (predicate(_Items[i]))
                {
                    RemoveAt(i);
                }
            }
        }

        #endregion

        #region Undo Methods

        public void Undo()
        {
            if (_Stack.Count > 0)
            {
                T item = _Stack.Pop();
                Add(item);
            }
        }

        public void UndoAll()
        {
            // Changed to while loop to prevent InvalidOperationException
            while (_Stack.Count > 0)
            {
                Add(_Stack.Pop());
            }
        }
        #endregion

        #region Search Methods

        public int IndexOf(T item, IEqualityComparer<T> compare = null)
        {
            var activeComparer = compare ?? _Comparer;

            for (int i = 0; i < Count; i++)
            {
                if (activeComparer.Equals(_Items[i], item))
                    return i;
            }

            return -1;
        }

        public int IndexOf(T item)
        {
            for (int i = 0; i < Count; i++)
            {
                if (_Comparer.Equals(_Items[i], item))
                    return i;
            }

            return -1;
        }
        #endregion

        #region Utility Methods

        public T[] ToArray()
        {
            T[] items = new T[Count];
            Array.Copy(_Items, items, Count);
            return items;
        }

        public void Clear()
        {
            _Items = new T[DefaultCapacity];
            Count = 0;
            _Stack.Clear();
        }

        public void Reverse()
        {
            int left = 0;
            int right = Count - 1;
            T temp;

            while (left <= right)
            {
                temp = _Items[left];
                _Items[left] = _Items[right];
                _Items[right] = temp;

                left++;
                right--;
            }
        }

        #endregion

        #region Capacity Methods

        public void TrimExcess()
        {
            _Capacity = Count == 0 ? DefaultCapacity : Count;

            T[] reItems = new T[_Capacity];

            if (Count > 0)
            {
                Array.Copy(_Items, reItems, Count);
            }

            _Items = reItems;
        }

        #endregion

        #region Private Helpers

        private void _Resize()
        {
            _Capacity *= 2;

            T[] reItems = new T[_Capacity];
            Array.Copy(_Items, reItems, Count);

            _Items = reItems;
        }

        private void _ShiftRight(int index, int numberOfShifts)
        {
            for (int i = Count-1; i >= index; i--)
            {
                _Items[i + numberOfShifts] = _Items[i];
            }
            
        }//hard

        private void _ShiftLeft(int index)
        {
 
            for (int i = index; i < Count - 1; i++)
            {
                _Items[i] = _Items[i + 1];
            }
        }

        public IEnumerator<T> GetEnumerator()
        {
            // Changed to standard loop to only return valid active items
            for (int i = 0; i < Count; i++)
            {
                yield return _Items[i];
            }
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        public bool Contains(T item)
        {
            if (item == null) { return false; }
            if (IndexOf(item) == -1) { return false; }
            return true;
        }

        public void CopyTo(T[] array, int arrayIndex)
        {
            Array.Copy(_Items, 0, array, arrayIndex, Count);
        }

        #endregion
    }
}