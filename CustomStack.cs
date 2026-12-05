namespace HospitalERSystem
{
    public class CustomStack<T>
    {
        private T[] items;
        private int top;   // number of items; also the next free slot

        public int Count => top;
        public bool IsEmpty => top == 0;

        public CustomStack(int capacity = 4)
        {
            items = new T[capacity];
            top = 0;
        }

        public void Push(T item)
        {
            if (top == items.Length)
            {
                T[] bigger = new T[items.Length * 2];
                for (int i = 0; i < top; i++)
                {
                    bigger[i] = items[i];
                }
                items = bigger;
                items[top] = item;
                top++;
            }

        }

        public T Pop()
        {
            if (top == 0)
            {
                throw new InvalidOperationException("Stack underflow: the stack is empty.");
            }
            top--;
            T value = items[top];
            items[top] = default!;
            return value;
        }

        public T Peek()
        {
            if (top == 0)
            {
                throw new InvalidOperationException("Stack is empty. Nothing to peek.");
            }
            return items[top - 1];
        }
    }
}