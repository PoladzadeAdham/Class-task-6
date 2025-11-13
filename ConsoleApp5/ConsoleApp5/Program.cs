namespace ConsoleApp5
{
    internal class Program
    {
        public delegate bool NumberFilter(int n);
        public delegate int Compare(int n1, int n2);
        public delegate void Logger(string text);

        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            int[] numbers = { 1, 2, 3, 4, -4, 9, 7, 88 };

            NumberFilter negativeNums = new NumberFilter(x => x < 0);
            NumberFilter evenNums = new NumberFilter(x => x % 2 == 0);
            NumberFilter oddNums = new NumberFilter(x => x % 2 == 1);
            NumberFilter positiveNums = new NumberFilter(x => x > 0);

            var negatives = ApplyFilter(numbers, negativeNums);

            foreach (int n in negatives)
            {
                Console.WriteLine(n);
            }


            var odds = ApplyFilter(numbers, oddNums);
            foreach (int n in odds)
            {
                Console.WriteLine(n);
            }

            Console.WriteLine("----------------------------------------------------------");
            //-------------------------------------------------------------------------------


            int[] arr = { -3, 7, -1, 4, 2, -6 };
            CustomSort(arr, Ascending);
            foreach (int n in arr)
            {
                Console.WriteLine(n);
            }
            Console.WriteLine("------------------------");

            CustomSort(arr, Descending);
            foreach(int n in arr)
            {
                Console.WriteLine(n);
            }
            Console.WriteLine("------------------------");

            CustomSort(arr, EvenOddFirst);

            foreach (int n in arr)
            {
                Console.WriteLine(n);
            }
            Console.WriteLine("------------------------");

            CustomSort(arr, AbsCompare);
            foreach (int n in arr)
            {
                Console.WriteLine(n);
            }

            Console.WriteLine("----------------------------------------------------------");
            //-------------------------------------------------------------------------------


            Console.WriteLine("Nese daxil edin: ");
            string text = Console.ReadLine();

            Logger simpleLogger = new Logger((text) => Console.WriteLine(text));
            Logger timeLogger = new Logger((text) => Console.WriteLine($"{DateTime.Now}: {text}"));
            Logger upperLogger = new Logger((text) => Console.WriteLine($"{text.ToUpper()}"));
            Logger fileLogger = new Logger((text) => Console.WriteLine("File a yazildi."));

            LogMessage(text, simpleLogger);
            LogMessage(text, timeLogger);
            LogMessage(text, upperLogger);
            LogMessage(text, fileLogger);

        }

        public static void LogMessage(string text, Logger logger)
        {
            logger(text);
        }


        public static int AbsCompare(int a, int b)
        {
            return Math.Abs(a) - Math.Abs(b);
        }


        public static int EvenOddFirst(int a, int b)
        {
            if (a % 2 != 0 && b % 2 == 0)
            {
                return -1;
            }
            if (a % 2 == 0 && b % 2 != 0)
            {
                return 1;
            }

            return a - b;
        }


        public static int Descending(int a, int b)
        {
            return b - a;
        }

        public static int Ascending(int a, int b)
        {
            return a - b;
        }


        public static void CustomSort(int[] numbers, Compare cmp)
        {
            for (int i = 0; i < numbers.Length - 1; i++)
            {
                for (int j = i + 1;j < numbers.Length; j++)
                {
                    if (cmp(numbers[i], numbers[j]) > 0)
                    {
                        int temp = numbers[i];
                        numbers[i] = numbers[j];
                        numbers[j] = temp;
                    }
                }
            }

        }


        public static List<int> ApplyFilter(int[] numbers, NumberFilter filter)
        {
            List<int> result = new List<int>();

            for (int i = 0; i < numbers.Length; i++)
            {
                if (filter(numbers[i]))
                {
                    result.Add(numbers[i]);
                }
            }

            return result;
        }




    }
}
