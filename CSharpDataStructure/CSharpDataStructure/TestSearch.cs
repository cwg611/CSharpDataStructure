using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpDataStructure
{
    class TestSearch
    {
        /// <summary>
        /// 二分查找  时间复杂度O（log n）
        /// </summary>
        /// <param name="arr"></param>
        /// <param name="target"></param>
        /// <returns></returns>
        public static int BinarySearch(int[] arr,int target)
        {
            int l = 0;
            int r = arr.Length - 1;

            while (l<=r)
            {
                //int mid = (r + 1) / 2;
                int mid = l + (r - l) / 2;

                if (target<arr[mid])
                {
                    r = mid - 1;
                }
                else if (target>arr[mid])
                {
                    l = mid + 1;
                }
                else
                {
                    return mid;
                }

            }
            return -1;
        }



    }
}
