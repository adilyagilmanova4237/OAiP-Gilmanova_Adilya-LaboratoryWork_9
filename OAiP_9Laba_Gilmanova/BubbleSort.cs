using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OAiP_9Laba_Gilmanova
{
    public class BubbleSort : IStrategy
    {
        public int[] Algorithm(int[] array, bool flag = true)
        {
            SortingData.Reset();

            Stopwatch timer = new Stopwatch();
            timer.Start();

            int temp;

            for (int i = 0; i < array.Length - 1; i++)
            {
                for (int j = 0; j < array.Length - i - 1; j++)
                {
                    SortingData.comparison++;

                    SortingData.InputInfoAboutComparison(array[j], array[j + 1]);

                    if (array[j] > array[j + 1])
                    {
                        SortingData.permutation++;

                        SortingData.InputInfoAboutPermutation(array[j], array[j + 1]);

                        temp = array[j];
                        array[j] = array[j + 1];
                        array[j + 1] = temp;
                    }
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
