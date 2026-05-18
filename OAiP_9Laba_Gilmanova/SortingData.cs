using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OAiP_9Laba_Gilmanova
{
    class SortingData
    {
        public static int comparison = 0;
        public static int permutation = 0; 
        public static string time = "0";

        public static string content = "";

        public static string InputInfoAboutComparison(int first, int second)
        {
            content += "Сравниваем " + Convert.ToString(first) +
                       " и " + Convert.ToString(second) + '\n';
            return "Сравниваем " + Convert.ToString(first) +
                   " и " + Convert.ToString(second) + '\n';
        }

        public static string InputInfoAboutPermutation(int first, int second)
        {
            content += "Перестановка " + Convert.ToString(first) +
                       " и " + Convert.ToString(second) + '\n';
            return "Перестановка " + Convert.ToString(first) +
                   " и " + Convert.ToString(second) + '\n';
        }

        public static void Reset()
        {
            comparison = 0;
            permutation = 0;
            time = "0";
            content = "";
        }
    }
}
