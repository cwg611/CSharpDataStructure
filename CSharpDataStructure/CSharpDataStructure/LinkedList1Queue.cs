using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpDataStructure
{
    class LinkedList1Queue<T> : IQueue<T>
    {
        private LinkedList1<T> linkedList1;

        public LinkedList1Queue()
        {
            linkedList1 = new LinkedList1<T>();
        }

        public int Count => linkedList1.Count;

        public bool IsEmpty => linkedList1.Count==0;

        public T Dequeue()
        {
            return linkedList1.RemoveFirst();
        }

        public void Enqueue(T e)
        {
            linkedList1.AddLast(e);
        }

        public T Peek()
        {
            return linkedList1.GetFirst();
        }
    }
}
