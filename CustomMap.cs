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
            return 0;
        }

        public void Put(TKey key, TValue value)
        {
            // TODO
        }

        public bool TryGet(TKey key, out TValue value)
        {
            // TODO
            value = default!;
            return false;
        }

        public bool Remove(TKey key)
        {
            // TODO
            return false;
        }
    }
}