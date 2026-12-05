namespace HospitalERSystem
{
    public class CustomSet<T> where T : notnull
    {
        private T[] items;
        private int count;

        public int Count => count;

        public CustomSet(int capacity = 4)
        {
            items = new T[capacity];
            count = 0;
        }

        public bool Contains(T item)
        {
            for (int i = 0; i < count; i++)
            {
                if (items[i].Equals(item))
                {
                    return true;
                }
            }
            return false;
        }

        public bool Add(T item)
        {
            if (Contains(item))
            {
                return false;
            }
            if (count == items.Length)
            {
                T[] bigger = new T[items.Length * 2];
                for (int i = 0; i < count; i++)
                {
                    bigger[i] = items[i];
                }
                items = bigger;
            }
            items[count] = item;
            count++;
            return true;
        }

        public T GetAt(int index)
        {
            if (index < 0 || index >= count)
            {
                throw new ArgumentOutOfRangeException(nameof(index));
            }
            return items[index];
        }

        public CustomSet<T> Union(CustomSet<T> other)
        {
            CustomSet<T> result = new CustomSet<T>();
            for (int i = 0; i < count; i++)
            {
                result.Add(items[i]);
            }
            for (int i = 0; i < other.Count; i++)
            {
                result.Add(other.GetAt(i));
            }
            return result;
        }

        public CustomSet<T> Intersection(CustomSet<T> other)
        {
            CustomSet<T> result = new CustomSet<T>();
            for (int i = 0; i < count; i++)
            {
                if (other.Contains(items[i]))
                {
                    result.Add(items[i]);
                }
            }
            return result;
        }

        public CustomSet<T> Difference(CustomSet<T> other)
        {
            CustomSet<T> result = new CustomSet<T>();
            for (int i = 0; i < count; i++)
            {
                if (!other.Contains(items[i]))
                {
                    result.Add(items[i]);
                }
            }
            return result;
        }
    }
}