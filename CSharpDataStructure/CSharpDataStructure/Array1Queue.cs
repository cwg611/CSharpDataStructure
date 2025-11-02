using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpDataStructure
{
    class Array1Queue<E>:IQueue<E>
    {
        private Array1<E> arr;
        public Array1Queue(int capacity)
        {
            arr = new Array1<E>(capacity);
        }

        public int Count { get { return arr.Count; } }

        public bool IsEmpty { get { return arr.Count==0; } }

        public E Dequeue()
        {
            return arr.RemoveFirst();
        }

        public void Enqueue(E e)
        {
            arr.AddLast(e);
        }

        public E Peek()
        {
            return arr.GetFirst();
        }

        public override string ToString()
        {
            return "Queue:front" + arr.ToString() ;
        }
    }
}
