using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Buffers;

namespace CSharpDataStructure
{
    class Program
    {
        static void Main(string[] args)
        {

            //ArrayTest();
            ListAndArray();
            //LinkTest();

            //int N = 10000000;
            //Array1Stack<int> array1Stack = new  Array1Stack<int>(N);
            //long t1 = TestStack(array1Stack, N);

            //Console.WriteLine(t1);

            //LinkedListStack<int> linkedListStack = new LinkedListStack<int>();

            //long t2 = TestStack(linkedListStack,N);

            //Console.WriteLine(t2);

            //ArrayQueueTest();
            Console.Read();


        }

        static void ArrayTest()
        {
            Array1<int> a = new Array1<int>(20);
            for (int i = 0; i < 10; i++)
            {
                a.AddLast(i);
            }

            a.AddFirst(99);

            for (int i = 0; i < 6; i++)
            {
                a.RemoveAt(i);
                Console.WriteLine(a);
            }
        }

        //装箱拆箱测试
        static void ListAndArray()
        {
            int n = 1000000;

            Stopwatch t1 = new Stopwatch();
            Stopwatch t2 = new Stopwatch();
            Stopwatch t3 = new Stopwatch();

            t1.Start();
            List<int> l = new List<int>();

            for (int i = 0; i < n; i++)
            {
                l.Add(i);
            }
            t1.Stop();
            Console.WriteLine("List time:" + t1.ElapsedMilliseconds + "ms");
            t2.Start();
            ArrayList a = new ArrayList();
            for (int i = 0; i < n; i++)
            {
                a.Add(i);
                int x = (int)a[i];
            }
            t2.Stop();
            Console.WriteLine("Array time:" + t2.ElapsedMilliseconds + "ms");
            
            t3.Start();
            List<String> sList = new List<string>();//10000000
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < n; i++)
            {
                sb.Append(i);
                sList.Add(sb.ToString());
                //int x = (int)a[i];
            }
            t3.Stop();
            Console.WriteLine("List time:" + t3.ElapsedMilliseconds + "ms");
            Console.Read();
            
            
            
            char[] buffer = ArrayPool<char>.Shared.Rent(1024 * 1024); // 租用1MB的缓冲区
            try
            {
                // 使用这个buffer来构建你的字符串数据，例如通过字符操作填充它
                // ... 你的逻辑 ...

                // 当你需要最终的字符串时，再使用这个buffer创建
                string finalString = new string(buffer, 0, actualLengthUsed);
            }
            finally
            {
                // 使用完毕后，将缓冲区归还给池
                ArrayPool<char>.Shared.Return(buffer);
            }
            /*
             * 泛型数组两个优势
             * 对于存储值类型数据性能更优
             * 代码更清晰保证类型安全
             */
            /**
             * t3的时间最长，大量动态生成字符串时候耗时比装箱还要长，分配内存保存字符串数据的过程耗时
             */
        }

        static void LinkTest()
        {
            LinkedList1<int> link = new LinkedList1<int>();

            for (int i = 0; i < 5; i++)
            {
                link.AddFirst(i);
            }
            link.RemoveAt(4);
            link.Remove(2);
            Console.WriteLine(link);
        }

        static long TestStack(IStack<int> stack,int N)
        {
            Stopwatch t = new Stopwatch();
            t.Start();
            for (int i = 0; i < N; i++)
            {
                stack.Push(i);
            }
            for (int i = 0; i < N; i++)
            {
                stack.Pop();
            }
            t.Stop();
            return t.ElapsedMilliseconds;
        }

        static void ArrayQueueTest()
        {
            //入队列时间复杂度1，出队列时间复杂度On
            Array1Queue<int> array1Queue = new Array1Queue<int>(5);
            array1Queue.Enqueue(1);
            array1Queue.Enqueue(2);
            array1Queue.Enqueue(3);
            array1Queue.Dequeue();
            Console.WriteLine(array1Queue);
        }

        static void Analyse()
        {
            /*
             * 影响程序运行的总时间：
             * 1.执行每条语句的耗时
             * 2.执行每条语句的频率
             * 前者主要取决于计算机性能、编译器、操作系统
             * 后者主要取决于程序本身和输入
             * 
             * 大O表示法
             */
        }

        //C#数据结构
        //数组Array 链表Linklist 

        //二分查找
        /*
         * 只能对有序排列进行高效查找
         * 1.mid l和r
         * 2.mid l和r
         */
    }
}
