namespace HospitalERSystem
{
    public class CustomMap<TKey, TValue> where TKey : notnull
    {
        private class Node
        {
            public TKey Key;
            public TValue Value;
            public Node? Next;
            public Node(TKey key, TValue value) { Key = key; Value = value; }
        }

        private Node?[] buckets;
        private int count;

        public int Count => count;

        public CustomMap(int capacity = 16)
        {
            buckets = new Node?[capacity];
        }

        private int GetIndex(TKey key)
        {
            // TODO: use key.GetHashCode(), make sure it is never negative
            // (hint: hash & 0x7FFFFFFF), then % buckets.Length
            int hash = key.GetHashCode();
            hash = hash & 0x7FFFFFFF;
            return hash % buckets.Length;
        }

        public void Put(TKey key, TValue value)
        {
            int index = GetIndex(key);
            Node? current = buckets[index];
            while (current != null)
        {
            if (current.Key.Equals(key))
        {
            current.Value = value;
            return;
        }
        current = current.Next;
    }
    Node newNode = new Node(key, value);
    newNode.Next = buckets[index];
    buckets[index] = newNode;
    count++;
        }

        public bool TryGet(TKey key, out TValue value)
        {
            int index = GetIndex(key);
            Node? current = buckets[index];
            while (current != null)
            {
                if (current.Key.Equals(key))
                {
                    value = current.Value;
                    return true;
                }
                current = current.Next;
            }
            value = default!;
            return false;
        }

        public bool Remove(TKey key)
        {
            int index = GetIndex(key);
            Node? current = buckets[index];
            Node? previous = null;
            while (current != null)
            {
                if (current.Key.Equals(key))
                {
                     if (previous == null)
                    {
                        buckets[index] = current.Next;
                    }
                    else
                    {
                        previous.Next = current.Next;
                    }           
                     count--;
                     return true;
                }
                previous = current;
                current = current.Next;
            }
            return false;
        }
    }
}