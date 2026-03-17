using ref___Array_daxilində_elementləri_dəyiş.Models;

namespace ref___Array_daxilində_elementləri_dəyiş
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Book book = new Book();
            book.Name = "Hotdog";
            book.Price = 0.80M;
            book.Author = "Coca-Cola";
            book.ShowInfo();

            int[] numbers = { 1, 2, 3, 4, 5 };
            int value = 10;
            Console.WriteLine("Before:");
            PrintArray(numbers);
            IncreaseAll(ref numbers, value);
            Console.WriteLine("After:");
            PrintArray(numbers);


            static void IncreaseAll(ref int[] arrays, int value)
            {
                for (int i = 0; i < arrays.Length; i++)
                {
                    arrays[i] += value;
                }

            }

            static void PrintArray(int[] arrays)
            {
                foreach (var item in arrays)
                {
                    Console.Write(item + " ");
                }
                Console.WriteLine();

            }

            //2 ci task




            double balance = 5000;

            Console.WriteLine("Current balance: " + balance);

            Withdraw(ref balance, 2000);

            Console.WriteLine("Balance after withdraw: " + balance);




            static void Withdraw(ref double balance, double amount)
            {
                if (balance >= amount)
                {
                    balance -= amount;
                    Console.WriteLine("Withdraw successful.");
                }
                else
                {
                    Console.WriteLine("Not enough balance");
                }
            }



            //3 cu task


            int[] numberss   = { 5, 2, 9, 1, 7, 99, 932, -200};

            int min;
            int max;

            GetMinMax(numberss, out min, out max);

            Console.WriteLine("Minimum: " + min);
            Console.WriteLine("Maximum: " + max);

            static void GetMinMax(int[] arr, out int min, out int max)
            {
                min = arr[0];
                max = arr[0];

                for (int i = 1; i < arr.Length; i++)
                {
                    if (arr[i] < min)
                    {
                        min = arr[i];
                    }

                    if (arr[i] > max)
                    {
                        max = arr[i];




                    }
                }
            }

            //4 cu task

            int num = 8;
            bool even;

            bool result = ProcessNumber(ref num, out even);

            Console.WriteLine("New number: " + num);
            Console.WriteLine("Is Even: " + even);

            static bool ProcessNumber(ref int number, out bool isEven)
            {
                number += 2;

                if (number % 2 == 0)
                {
                    isEven = true;
                }
                else
                {
                    isEven = false;
                }

                return isEven;
            }





        }



    }
} 
