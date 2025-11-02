using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpDataStructure
{
    /// <summary>
    /// 数组栈
    /// </summary>
    /// <typeparam name="E"></typeparam>
    internal class Array1Stack<E> : IStack<E>
    {
        private Array1<E> arr;
        public int Count => arr.Count;

        public bool IsEmpty => arr.Count==0;


        public Array1Stack(int capacity)
        {
            arr = new Array1<E>(capacity);
        }
        public E Peek()
        {
            return arr.GetEnd();
        }

        public E Pop()
        {
            return arr.RemoveLast();
        }

        public void Push(E e)
        {
            //数组的尾部添加元素
            arr.AddLast(e);
        }

        public override string ToString()
        {
            return "Stack:" + arr.ToString() + "Top";
        }
    }
}
