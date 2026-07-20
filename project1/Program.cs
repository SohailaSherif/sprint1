using System.Linq;
using System.Security.Cryptography.X509Certificates;

namespace project1
{
    internal class Program
    {
        static void Main()
        {
            // Basic exercise num.40:
            Console.WriteLine("Enter 1st number:");
            int fn= int.Parse(Console.ReadLine());
            Console.WriteLine("Enter 2nd number:");
            int sn= int.Parse(Console.ReadLine());
            int v1 = Math.Abs(20 - fn);
            int v2 = Math.Abs(20 - sn);
            if (v1 == v2)
            {
                Console.WriteLine("the two numbers are equal");
            }
            else if (v1 < v2)
            {
                Console.WriteLine(fn);
            }else {
                Console.WriteLine(sn);
            }

            // Basic exercise num.41:
            Console.WriteLine("Enter the letter contain (w) character");
            string letter = Console.ReadLine();
            char contain = 'w';
            int count =0;
            foreach (char w in letter)
            {
                if (w == contain)
                {
                    count++;
                }
            }
                Console.WriteLine(count >= 1 && count <= 3);

            // Basic exercise num.50:
            int[] a = { 1, 2, 8 };
            int t = a[0];
            for (int i = 0; i < a.Length - 1; i++)
            {
                a[i] = a[i + 1];

            }
            a[a.Length - 1] = t;
            Console.WriteLine(string.Join(",", a));

            //Basic exercise num.51:
            int[] b = { 1, 2, 5, 7, 8 };
            int g = b[0];
            for (int j = 0; j < b.Length; j++)
            {
                if (b[j] > b[0])
                    g = b[j];
            }
            Console.WriteLine(g);

            // Basic exercise num.52:
            int[] arr1 = { 1, 2, 5 };
            int[] arr2 = { 0, 3, 8 };
            int[] arr3 = { -1, 0, 2 };
            int[][] sumarr = { arr1, arr2, arr3 };
            int[] newarr = new int[3];
            for (int ar = 0; ar < sumarr.Length; ar++)
            {
                int midarr = (sumarr[ar].Length / 2);
                newarr[ar] = sumarr[ar][midarr];
            }
            Console.WriteLine(string.Join(", ", newarr));

            // Basic exercise num.53:
            int[] e = { 2, 4, 7, 8, 6, 5 };
            Console.WriteLine(odd(e));
            //print odd numbers in an array:
            for (int q = 0; q < e.Length; q++)
            {
                if (e[q] % 2 != 0)
                {
                    Console.WriteLine(e[q]);
                }
            }
            // check if an array contains an odd numbers:
            static bool odd(int[] r)
            {
                foreach (int d in r)
                {
                    if (d % 2 != 0)
                    {
                        return true;
                    }
                }
                return false;
            }

            // Basic exercise num.54:
            Console.WriteLine("Enter a year:");
            int y = int.Parse(Console.ReadLine());

            int c = y / 100;
            y %= 100;
            if (y > 0)
                c = c + 1;
            Console.WriteLine(c + "Century");

            // Basic exercise num.55,57:
            int[] maxarr = { 5, 8, 10, 3, 6, 5, 7, 15 };
            Console.WriteLine(max_product(new int[] { 2, 4, 2, 6, 9, 3 }) == 54);
            Console.WriteLine(max_product(maxarr));
            int max_product(int[] arr1)
            {
                int maxProduct = int.MinValue;
                for (int maxv = 0; maxv < arr1.Length - 1; ++maxv)
                {
                    int currentProduct = arr1[maxv] * arr1[maxv + 1];
                    maxProduct = Math.Max(maxProduct, currentProduct);
                }

                return maxProduct;
            }

            // Basic exercise num.58:
            int[] m = { 1, 3, 5, 7, 9 };
            int f = m.Min();
            int l = m.Max();
            var missingNumbers = Enumerable.Range(f, l - f + 1).Except(m);
            Console.WriteLine(string.Join(", ", missingNumbers));

            // Basic exercise num.59:
            int[] t1 = { 1, 2, 5, 7, 9 };
            Console.WriteLine(increasing_seq(t1));
            static bool increasing_seq(int[] test)
            {
                int count = 0;
                for (int i = 0; i < test.Length - 1; i++)
                {
                    if (test[1] >= test[i] + 1)

                        count++;
                    if (i + 2 < test.Length && test[i] >= test[i + 2])
                        count++;
                }
                return count <= 2;
            }

            // Basic exercise num.60:
            Console.WriteLine(sum_of_matrix(
                new int[][] {
                new int[]{0, 2, 3, 2},
                new int[]{0, 6, 0, 1},
                new int[]{4, 0, 3, 0}
                }));

            static int sum_of_matrix(int[][] matrix)
            {
                int sum = 0;
                for (int column = 0; column < matrix[0].Length; column++)
                    for (int row = 0; row < matrix.Length; row++)
                    {
                        if (matrix[row][column] != 0)
                            sum += matrix[row][column];
                        else
                            break;
                    }
                return sum;
            }

            // Conditional exercise num.1:
            /*            Console.WriteLine("Enter the first number:");
                     int num1= int.Parse(Console.ReadLine());
                        Console.WriteLine("enter the second number");
                        int num2= int.Parse(Console.ReadLine());
                        if (num1 == num2)
                        {
                            Console.WriteLine("The two numbers is equal");
                        }
                        else
                        {
                            Console.WriteLine("The two numbers is not equal");
                        }*/

        }

    }
}
