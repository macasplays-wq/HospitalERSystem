using System.Diagnostics;

namespace HospitalERSystem
{
    public static class Profiler
    {
        public static long FibRecursive(int n)
        {
            if (n <= 1)
            {
                return n;
            }
            return FibRecursive(n - 1) + FibRecursive(n - 2);
        }

        public static long FibIterative(int n)
        {
            if (n <= 1)
            {
                return n;
            }
            long previous = 0;
            long current = 1;
            for (int i = 2; i <= n; i++)
            {
                long next = previous + current;
                previous = current;
                current = next;
            }
            return current;
        }

        public static long FibMemo(int n, CustomMap<int, long> memo)
        {
            if (n <= 1)
            {
                return n;
            }
            if (memo.TryGet(n, out long cached))
            {
                return cached;
            }
            long result = FibMemo(n - 1, memo) + FibMemo(n - 2, memo);
            memo.Put(n, result);
            return result;
        }

        private static string Ms(Stopwatch sw)
        {
            return sw.Elapsed.TotalMilliseconds.ToString("F4");
        }

        public static string Run()
        {
            Stopwatch sw = new Stopwatch();
            string report = "=== PERFORMANCE PROFILE (milliseconds) ===\n";

            report += "\n[Test 1] Fibonacci: recursive vs iterative vs memoized\n";
            report += "n | Recursive | Iterative | Memoized\n";
            int[] fibSizes = { 20, 30, 35 };
            for (int i = 0; i < fibSizes.Length; i++)
            {
                int n = fibSizes[i];

                sw.Restart();
                FibRecursive(n);
                sw.Stop();
                string recursiveTime = Ms(sw);

                sw.Restart();
                FibIterative(n);
                sw.Stop();
                string iterativeTime = Ms(sw);

                sw.Restart();
                FibMemo(n, new CustomMap<int, long>());
                sw.Stop();
                string memoTime = Ms(sw);

                report += n + " | " + recursiveTime + " | " + iterativeTime + " | " + memoTime + "\n";
            }

            report += "\n[Test 2] Priority Queue: enqueue n patients, iterative vs recursive heapify-up\n";
            report += "n | Iterative | Recursive\n";
            int[] heapSizes = { 1000, 10000, 100000 };
            for (int i = 0; i < heapSizes.Length; i++)
            {
                int n = heapSizes[i];

                CustomPriorityQueue iterativeQueue = new CustomPriorityQueue();
                iterativeQueue.UseRecursiveHeapify = false;
                Random random1 = new Random(42);
                sw.Restart();
                for (int j = 0; j < n; j++)
                {
                    iterativeQueue.Enqueue(new Patient(j, "P", random1.Next(1, 6), ""));
                }
                sw.Stop();
                string iterativeTime = Ms(sw);

                CustomPriorityQueue recursiveQueue = new CustomPriorityQueue();
                recursiveQueue.UseRecursiveHeapify = true;
                Random random2 = new Random(42);
                sw.Restart();
                for (int j = 0; j < n; j++)
                {
                    recursiveQueue.Enqueue(new Patient(j, "P", random2.Next(1, 6), ""));
                }
                sw.Stop();
                string recursiveTime = Ms(sw);

                report += n + " | " + iterativeTime + " | " + recursiveTime + "\n";
            }

            report += "\n[Test 3] Time to insert n items into each ADT\n";
            report += "n | Stack Push | Queue Enqueue | Map Put+Get | Set Add\n";
            int[] scaleSizes = { 1000, 5000, 10000 };
            for (int i = 0; i < scaleSizes.Length; i++)
            {
                int n = scaleSizes[i];

                CustomStack<int> stack = new CustomStack<int>();
                sw.Restart();
                for (int j = 0; j < n; j++)
                {
                    stack.Push(j);
                }
                sw.Stop();
                string stackTime = Ms(sw);

                CustomQueue<int> queue = new CustomQueue<int>();
                sw.Restart();
                for (int j = 0; j < n; j++)
                {
                    queue.Enqueue(j);
                }
                sw.Stop();
                string queueTime = Ms(sw);

                CustomMap<int, int> map = new CustomMap<int, int>();
                sw.Restart();
                for (int j = 0; j < n; j++)
                {
                    map.Put(j, j);
                }
                for (int j = 0; j < n; j++)
                {
                    map.TryGet(j, out _);
                }
                sw.Stop();
                string mapTime = Ms(sw);

                CustomSet<int> set = new CustomSet<int>();
                sw.Restart();
                for (int j = 0; j < n; j++)
                {
                    set.Add(j);
                }
                sw.Stop();
                string setTime = Ms(sw);

                report += n + " | " + stackTime + " | " + queueTime + " | " + mapTime + " | " + setTime + "\n";
            }

            File.WriteAllText("profiling_log.txt", report);
            return report;
        }
    }
}