using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpDataStructure
{
    /// <summary>
    /// 链表栈
    /// </summary>
    /// <typeparam name="T"></typeparam>
    internal class LinkedListStack<T> : IStack<T>
    {
        private LinkedList1<T> list;

        public LinkedListStack()
        {
            list = new LinkedList1<T>();
        }

        public int Count => list.Count;

        public bool IsEmpty => list.Count==0;

        public T Peek()
        {
            return list.GetFirst();
        }

        public T Pop()
        {
            return list.RemoveLast();
        }
        //在链表的头部添加
        public void Push(T e)
        {
            list.AddFirst(e);
        }

        public override string ToString()
        {
            return "Strack:top" + list.ToString();
        }
    }
}
