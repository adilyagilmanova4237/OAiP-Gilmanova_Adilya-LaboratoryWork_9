using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OAiP_9Laba_Gilmanova
{
    public class RadixSort : IStrategy
    {
        public int[] Algorithm(int[] array, bool flag = true)
        {
            SortingData.Reset();

            Stopwatch timer = new Stopwatch();
            timer.Start();

            int max = array[0];
            for (int i = 1; i < array.Length; i++)
            {
                if (array[i] > max)
                    max = array[i];
            }

            int maxDigits = 0;
            while (max > 0)
            {
                maxDigits++;
                max /= 10;
            }

            if (maxDigits == 0) maxDigits = 1;

            int range = 10;

            ArrayList[] lists = new ArrayList[range];
            for (int i = 0; i < range; i++)
            {
                lists[i] = new ArrayList();
            }

            for (int step = 0; step < maxDigits; step++)
            {
                for (int i = 0; i < array.Length; i++)
                {

                    int digit = (array[i] / (int)Math.Pow(10, step)) % 10;

                    SortingData.comparison++;
                    SortingData.InputInfoAboutComparison(array[i], digit);

                    lists[digit].Add(array[i]);
                }

                int k = 0;
                for (int i = 0; i < range; i++)
                {
                    for (int j = 0; j < lists[i].Count; j++)
                    {
                        array[k++] = (int)lists[i][j];

                        if (j > 0 || i > 0)
                        {
                            SortingData.permutation++;
                        }
                    }
                }

                for (int i = 0; i < range; i++)
                {
                    lists[i].Clear();
                }
            }

            timer.Stop();

            var getTime = timer.Elapsed;
            SortingData.time = string.Format("{0:00}:{1:00}:{2:00}.{3:000}",
                getTime.Hours, getTime.Minutes, getTime.Seconds, getTime.Milliseconds);

            return array;
        }
    }
}
