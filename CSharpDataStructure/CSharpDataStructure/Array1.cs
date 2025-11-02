using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpDataStructure
{
    /// <summary>
    /// 动态数组
    /// </summary>
    class Array1<T>
    {
        private T[] data;
        private int N;

        public Array1(int capacity)
        {
            data = new T[capacity];
            N = 0;
        }

        public Array1() : this(10) { }

        //public Array1()
        //{
        //    data = new int[10];
        //    N = 0;
        //}

        public int Capacity
        {
            get { return data.Length; }
        }

        public int Count
        {
            get { return N; }
        }

        public bool IsEmpty
        {
            get { return N == 0; }
        }

        #region 增删改查

        //添加的时候倒叙移动，再添加
        public void Add(int index, T e)
        {
            if (index < 0||index>N)
            {
                throw new ArgumentException("数组索引越界");
            }
            if (N==data.Length)
            {
                ResetCapacity(2*data.Length);
            }


            for (int i = N-1; i >= index; i--)
            {
                data[i + 1] = data[i];
            }
            data[index] = e;
            N++;
        }

        public void AddLast(T e)
        {
            Add(N,e);
        }

        public void AddFirst(T e)
        {
            Add(0,e);
        }

        public T Get(int index)
        {
            if (index<0||index>=N)
            {
                throw new ArgumentException("索引越界");
            }
            return data[index];
        }

        public T GetFirst()
        {
            return data[0];
        }

        public T GetEnd()
        {
            return data[N-1];
        }

        public void Set(int index, T newE)
        {
            if (index < 0 || index >= N)
            {
                throw new ArgumentException("索引越界");
            }
            data[index] = newE;
        }

        public bool Contains(int e)
        {
            for (int i = 0; i < N; i++)
            {
                if (data[i].Equals(e))
                {
                    return true;
                }
            }
            return false;
        }

        public int IndexOf(int e)
        {
            for (int i = 0; i < N; i++)
            {
                if (data[i].Equals(e))
                {
                    return i;
                }
            }
            return -1;
        }

        public T RemoveAt(int index)
        {
            if (index<0||index>=N)
            {
                throw new ArgumentException("索引越界");
            }
            T del = data[index];

            for (int i = index+1; i <=N-1; i++)
            {
                data[i - 1] = data[i];
            }

            N--;
            data[N] = default(T);

            //数组缩容
            if (N==data.Length/4)
            {
                ResetCapacity(data.Length/2);
            }

            return del;
        }

        public T RemoveFirst()
        {
            return RemoveAt(0);
        }

        public T RemoveLast()
        {
            return RemoveAt(N-1);
        }

        public void Remove(int e)
        {
            int index = IndexOf(e);
            if (index!=-1)
            {
                RemoveAt(index);
            }
        }

        #endregion

        //数组扩容
        private void ResetCapacity(int newCapacity)
        {
            T[] newData = new T[newCapacity];
            for (int i = 0; i < N; i++)
            {
                newData[i] = data[i];
            }
            data = newData;
        }

        public override string ToString()
        {
            StringBuilder res = new StringBuilder();
            res.Append(string.Format("Array:count={0}  capacity={1}\n",N,data.Length));
            res.Append("[");
            for (int i = 0; i < N; i++)
            {
                res.Append(data[i]);
                if (i!=N-1)
                {
                    res.Append(", ");
                }
                
            }
            res.Append("]");

            return res.ToString();
        }
    }
}
