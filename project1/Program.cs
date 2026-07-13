using System.Security.Cryptography.X509Certificates;

namespace project1
{
    internal class Program
    {
        static void Main()
        {
            // Basic excercise num.50:
            int[] a = { 1, 2, 8 };
            int t = a[0];
            for (int i = 0; i < a.Length - 1; i++)
            {
                a[i] = a[i + 1];

            }
            a[a.Length - 1] = t;
            Console.WriteLine(string.Join(",", a));

            //Basic excersise num.51:
            int[] b = { 1, 2, 5, 7, 8 };
            int g = b[0];
            for (int j = 0; j < b.Length; j++)
            {
                if (b[j] > b[0])
                    g = b[j];
            }
            Console.WriteLine(g);

            int[] r = { 2, 4, 7, 8, 6 };
            static bool odd(int[] r)
            {
                foreach (int d in r)
                {
                    if (d/2 != 0)
                        return true;
                }
            }
        }
    }

}
