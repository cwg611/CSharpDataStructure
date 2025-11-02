using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpDataStructure
{
    /// <summary>
    /// 具备尾指针的链表
    /// </summary>
    /// <typeparam name="E"></typeparam>
    class LinkedList2<E>
    {
        private class Node
        {
            public E e;
            public Node next;
            public Node(E e, Node next)
            {
                this.e = e;
                this.next = next;
            }
            public Node(E e)
            {
                this.e = e;
                this.next = null;
            }
            public override string ToString()
            {
                return e.ToString();
            }
        }



        private Node head;

        private Node tail;
        private int N;

        public LinkedList2()
        {
            head = null;
            tail = null;
            N = 0;
        }

        public int Count { get { return N; } }

        public bool IsEmpty { get { return N == 0; } }

        //public void Add(int index, E e)
        //{
        //    if (index < 0 || index > N)
        //    {
        //        throw new ArgumentException("非法索引");
        //    }
        //    if (index == 0)
        //    {
        //        //Node node = new Node(e);
        //        //node.next = head;
        //        //head = node;

        //        head = new Node(e, head);
        //    }
        //    else
        //    {
        //        Node pre = head;
        //        for (int i = 0; i < index - 1; i++)
        //        {
        //            pre = pre.next;
        //        }
        //        //Node node = new Node(e);

        //        pre.next = new Node(e, pre.next);
        //    }
        //    N++;
        //}

        //public void AddFirst(E e)
        //{
        //    Add(0, e);
        //}

        public void AddLast(E e)
        {
            Node node = new Node(e);

            if (IsEmpty)
            {
                head = node;
                tail = node ;
            }
            else
            {
                tail.next = node;
                tail = node;
            }
            N++;
        }

        //public E Get(int index)
        //{
        //    if (index < 0 || index > N)
        //    {
        //        throw new ArgumentException("非法索引");
        //    }
        //    Node cur = head;
        //    for (int i = 0; i < index; i++)
        //    {
        //        cur = cur.next;
        //    }
        //    return cur.e;
        //}

        public E GetFirst()
        {
            if (IsEmpty)
            {
                throw new InvalidOperationException("空");
            }
            return head.e;
        }

        //public void Set(int index, E newE)
        //{
        //    Node cur = head;
        //    for (int i = 0; i < index; i++)
        //    {
        //        cur = cur.next;
        //    }
        //    cur.e = newE;
        //}

        //public bool Contains(E e)
        //{
        //    Node cur = head;
        //    while (cur != null)
        //    {
        //        if (cur.e.Equals(e))
        //        {
        //            return true;
        //        }
        //        cur = cur.next;
        //    }
        //    return false;
        //}

        //public E RemoveAt(int index)
        //{
        //    if (index < 0 || index >= N)
        //    {
        //        throw new ArgumentException("非法索引");
        //    }
        //    if (index == 0)
        //    {
        //        Node delNode = head;
        //        head = head.next;
        //        return delNode.e;
        //    }
        //    else
        //    {
        //        Node pre = head;
        //        for (int i = 0; i < index - 1; i++)
        //        {
        //            pre = pre.next;
        //        }
        //        Node delNode = pre.next;
        //        pre.next = delNode.next;
        //        N--;
        //        return delNode.e;
        //    }
        //}

        public E RemoveFirst()
        {
            if (IsEmpty)
            {
                throw new InvalidOperationException("空");
            }
            E e = head.e;
            head = head.next;
            N--;
            return e;
        }

        //public E RemoveLast()
        //{
        //    return RemoveAt(N - 1);
        //}

        public void Remove(E e)
        {
            if (head == null)
            {
                return;
            }
            if (head.e.Equals(e))
            {
                head = head.next;
                N--;
            }
            else
            {
                Node cur = head;
                Node pre = null;
                while (cur != null)
                {
                    if (cur.e.Equals(e))
                    {
                        break;
                    }
                    pre = cur;
                    cur = pre.next;
                }
                if (cur != null)
                {
                    pre.next = pre.next.next;
                    N--;
                }
            }
        }

        public override string ToString()
        {
            StringBuilder res = new StringBuilder();

            Node cur = head;

            while (cur != null)
            {
                res.Append(cur + "->");
                cur = cur.next;
            }
            res.Append("Null");
            return res.ToString();
        }
    }
}
