namespace HospitalERSystem
{
    public class CustomQueue<T>
    {
        private class Node
        {
            public T Value;
            public Node? Next;
            public Node(T value) { Value = value; }
        }

        private Node? head;   // front of the line
        private Node? tail;   // back of the line
        private int count;

        public int Count => count;
        public bool IsEmpty => count == 0;

        public void Enqueue(T item)
        {
            Node newNode = new Node(item);
            if (tail == null)
            {
                head = newNode;
                tail = newNode;
            }
            else
            {
                tail.Next = newNode;
                tail = newNode;
            }
            count++;
        }

        public T Dequeue()
        {
            if (head == null)
            {
                throw new InvalidOperationException("Queue underflow: the queue is empty.");
            }
            T value = head.Value;
            head = head.Next;
            if (head == null)
            {
                tail = null;
            }
            count--;
            return value;
        }

        public T Peek()
        {
            if (head == null)
            {
                throw new InvalidOperationException("Queue is empty. Nothing to peek.");
            }
            return head.Value;
        }
    }
}