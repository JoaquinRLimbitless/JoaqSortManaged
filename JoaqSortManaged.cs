using System;

namespace JoaqSortManaged
{
    public class JoaqSort
    {
        public static void Sort(int[] array)
        {
            if (array == null || array.Length <= 1)
                return;
            Array.Sort(array);
        }
    }
}
