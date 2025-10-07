using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DEBTS1_Introduce_in_prog
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //--------------------------------------
            //Первое Второе
            Console.Write("Ваш возраст (N): ");
            int n = Convert.ToInt32(Console.ReadLine()); //возраст например

            Console.Write("Ваш вec: ");
            double x = Convert.ToDouble(Console.ReadLine()); //рост вес

            Console.Write("Ваше Имя: ");
            string s = Convert.ToString(Console.ReadLine()); //полное имя
            char c = s.ElementAt(0); //первая буква имени

            Console.Write("For N: ");
            if (n == 0)
            {
                Console.WriteLine("Это ноль.");
            }
            else if (n > 0)
            {
                Console.WriteLine("Число положительное.");
            }
            else if (n < 0)
            {
                Console.WriteLine("Число отрицательное.");
            }

            Console.Write("For C: ");
            if (char.IsDigit(c))
            {
                Console.WriteLine("Это не букв...");
            }
            else
            {
                Console.WriteLine("Это букв!");
            }
            //Первое Второе
            //--------------------------------------

            //--------------------------------------
            //Массивыы
            Console.WriteLine();
            Console.WriteLine("Массив из 5 чисел.");
            int[] mass = new int[5];
            for (int i = 0; i < 5; i++)
            {
                Console.Write("[" + i + "]: ");
                int numm = Convert.ToInt32(Console.ReadLine());
                mass[i] = numm;
            }

            Console.Write("Сумма: ");
            int sum = 0;
            for (int i = 0;i < 5; i++)
            {
                sum += mass[i];
            }
            Console.WriteLine(sum);
            
            Console.Write("Среднее: ");
            double avg = 0;
            for (int i = 0; i < 5; i++)
            {
                avg += mass[i];
            }
            avg = avg / mass.Length;
            Console.WriteLine(avg);

            Console.Write("Наименьшее число: ");
            int min = mass.Min();
            Console.WriteLine(min);

            Console.Write("Наибольшее число: ");
            int max = mass.Max();
            Console.WriteLine(max);
            //Массивыы
            //--------------------------------------

            //--------------------------------------
            //Циклы
            Console.WriteLine();
            if (n > 0)
            {
                Console.WriteLine("Список Чисел от 1 до вашего возраста: "); 
                for (int i = 1; i < n; i++)
                {
                    Console.Write(i + ", ");
                }
                Console.WriteLine(n + ".");
            }
            else if (n < 0)
            {
                Console.WriteLine("Список Чисел от 'вашего возраста' до 1: ");
                for (int i = n; i < 1; i++)
                {
                    Console.Write(i + ", ");
                }
                Console.WriteLine("1.");
            }

            Console.Write("Введите число A: ");
            int a = Convert.ToInt32(Console.ReadLine());

            Console.Write("Введите число B: ");
            int b = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Все числа от " + a + " до " + b + " которые делятся на 3: ");
            int step = 0;
            for (int i = a; i <= b; i++)
            {
                if (i % 3  == 0)
                {
                    Console.Write(i + ", ");
                    step++;
                }
            }
            if (step == 0)
            {
                Console.WriteLine("Чисел которые делятся на 3 нет...");
            }
            //Циклы
            //--------------------------------------
        }
        public static void GetMyUserInput()
        {
            Console.WriteLine("Введите ваше имя");
        }
    }
}
