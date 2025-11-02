using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpDataStructure
{
    /// <summary>
    /// 
    /// </summary>
    /// <typeparam name="T"></typeparam>
    class LinkedList2Queue<T> : IQueue<T>
    {
        private LinkedList2<T> linkedList2;

        public LinkedList2Queue()
        {
            linkedList2 = new LinkedList2<T>();
        }

        public int Count => linkedList2.Count;

        public bool IsEmpty => linkedList2.Count == 0;

        public T Dequeue()
        {
            return linkedList2.RemoveFirst();
        }

        public void Enqueue(T e)
        {
            linkedList2.AddLast(e);
        }

        public T Peek()
        {
            return linkedList2.GetFirst();
        }
    }
}
