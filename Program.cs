namespace _20251028_IfWhileDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region while / do while / for

            int first = 125;
            int second = 325;

            //int first = 25;
            //int second = 25;;

            while (first != second)
            {
                if (first > second)
                {
                    first -= second;
                }
                else
                {
                    second -= first;
                }
            }

            Console.WriteLine("Result: {0}", first);
            Console.WriteLine("Result: {0}", second);

            first = 125;
            second = 35;

            int sum = 0;

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("while:");

            int i = first;
            while (i <= second)
            {
                sum += i;    // sum = sum + i;
                ++i;         // i = i + 1;

                Console.Write("i = {0} ", i);
            }
            Console.WriteLine();

            Console.WriteLine("Sum: {0}", sum);

            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("do..while:");

            first = 125;
            second = 35;

            i = first;

            sum = 0;

            //if (i <= second)
            //{
            //    do
            //    {
            //        sum += i;    // sum = sum + i;
            //        ++i;         // i = i + 1;

            //        Console.Write("i = {0} ", i);
            //    } while (i <= second);
            //}

            
            do
            {
                if (i > second)
                {
                    break;
                }

                sum += i;    // sum = sum + i;
                ++i;         // i = i + 1;

                Console.Write("i = {0} ", i);
            } while (i <= second);

            Console.WriteLine();

            Console.WriteLine("Sum: {0}", sum);
            Console.WriteLine();

            first = -5;
            second = 5;

            int positiveItemsSum = 0;

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("while (with continue):");

            i = first;
            while (i <= second)
            {
                if (i < 0)
                {
                    ++i;
                    continue;
                }

                positiveItemsSum += i;    // sum = sum + i;
                ++i;         // i = i + 1;

                Console.Write("i = {0} ", i);
            }
            Console.WriteLine();

            Console.WriteLine("positiveItemsSum: {0}", positiveItemsSum);

            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Yellow;

            //int[] source = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

            //int[] source = new int[12];    // 12 елементів, індекси від 0 до 11
            int[] source;
            source = new int[12];    // 12 елементів, індекси від 0 до 11

            source[3] = 371;
            source[7] = -15;

            Console.WriteLine("for:");
            for (int j = 0; j < source.Length; j++)
            {
                Console.WriteLine($"source[{j}] = {source[j]}");
                //Console.Write("j = {0} ", j);
            }
            Console.WriteLine();

            Array.Resize(ref source, 15);    // збільшення розміру масиву до 15 елементів

            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("for (arter resize):");
            for (int j = 0; j < source.Length; j++)
            {
                Console.WriteLine($"source[{j}] = {source[j]}");
                //Console.Write("j = {0} ", j);
            }
            Console.WriteLine();

            Random rand = new Random();

            for (int j = 0; j < source.Length; j++)
            {
                source[j] = rand.Next(-100, 101); // випадкове число від -100 до 100 включно
            }

            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("for (random):");
            for (int j = 0; j < source.Length; j++)
            {
                Console.WriteLine($"source[{j}] = {source[j]}");
                //Console.Write("j = {0} ", j);
            }
            Console.WriteLine();

            #endregion

            #region if / else

            double a = 10.0;
            double b = 20.0;

            double x = 0.0;

            Console.Write("Enter x? : ");
            //x = Convert.ToDouble(Console.ReadLine());
            //x = double.Parse(Console.ReadLine());

            if (double.TryParse(Console.ReadLine(), out x))
            {
                // x є (a, b)
                if (a < x && x < b)    // a < x < b
                {
                    Console.WriteLine($"{x} in ({a}, {b})");
                }
                else
                {
                    Console.WriteLine($"{x} not in ({a}, {b})");
                }


                // x not є (a, b)
                if (a > x || x > b)
                {
                    Console.WriteLine($"{x} not in ({a}, {b})");
                }
                else
                {
                    Console.WriteLine($"{x} in ({a}, {b})");
                }
            }
            else
            {
                Console.WriteLine("Error!");
            }

            #endregion

           
        }
    }
}
