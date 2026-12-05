namespace HospitalERSystem
{
    public class CustomPriorityQueue
    {
        private Patient[] heap;
        private int count;

        public int Count => count;
        public bool IsEmpty => count == 0;
        public bool UseRecursiveHeapify { get; set; } = false;

        public CustomPriorityQueue(int capacity = 4)
        {
            heap = new Patient[capacity];
            count = 0;
        }

        public void Enqueue(Patient patient)
        {
            if (count == heap.Length)
            {
                Patient[] bigger = new Patient[heap.Length * 2];
                for (int i = 0; i < count; i++)
                {
                    bigger[i] = heap[i];
                }
                heap = bigger;
            }
            heap[count] = patient;
            if (UseRecursiveHeapify)
            {
                HeapifyUpRecursive(count);
            }
            else
            {
                HeapifyUp(count);
            }
            count++;
        }

        public Patient Dequeue()
        {
            if (count == 0)
            {
                throw new InvalidOperationException("Priority queue underflow: the queue is empty.");
            }
            Patient top = heap[0];
            count--;
            heap[0] = heap[count];
            heap[count] = null!;
            if (count > 0)
            {
                HeapifyDown(0);
            }
            return top;
        }

        public Patient Peek()
        {
            if (count == 0)
            {
                throw new InvalidOperationException("Priority queue is empty. Nothing to peek.");
            }
            return heap[0];
        }

        private void HeapifyUp(int index)
        {
            while (index > 0)
            {
                int parent = (index - 1) / 2;
                if (heap[index].Severity >= heap[parent].Severity)
                {
                    break;
                }
                Swap(index, parent);
                index = parent;
            }
        }

        private void HeapifyDown(int index)
        {
            while (true)
            {
                int left = 2 * index + 1;
                int right = 2 * index + 2;
                int smallest = index;
                if (left < count && heap[left].Severity < heap[smallest].Severity)
                {
                    smallest = left;
                }
                if (right < count && heap[right].Severity < heap[smallest].Severity)
                {
                    smallest = right;
                }
                if (smallest == index)
                {
                    break;
                }
                Swap(index, smallest);
                index = smallest;
            }
        }

        private void HeapifyUpRecursive(int index)
        {
            if (index == 0)
            {
                return;
            }
            int parent = (index - 1) / 2;
            if (heap[index].Severity >= heap[parent].Severity)
            {
                return;
            }
            Swap(index, parent);
            HeapifyUpRecursive(parent);
        }
        private void Swap(int a, int b)
        {
            Patient temp = heap[a];
            heap[a] = heap[b];
            heap[b] = temp;
        }
    }
}