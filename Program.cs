using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace first_lab
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Environment.Exit(0);

            //1st

            //Console.Write("Введите первое число: ");
            //int a = Convert.ToInt32(Console.ReadLine());
            //Console.Write("Введите второе число: ");
            //int b = Convert.ToInt32(Console.ReadLine());
            //Console.Write("Введите третье число: ");
            //int c = Convert.ToInt32(Console.ReadLine());
            //int check = 0;
            //if (a % 2 == 0) check++;
            //if (b % 2 == 0) check++;
            //if (c % 2 == 0) check++;
            //if (check == 1) Console.Write("Истина");



            //2nd

            //Console.Write("Введите первое число: ");
            //int a = Convert.ToInt32(Console.ReadLine());
            //Console.Write("Введите второе число: ");
            //int b = Convert.ToInt32(Console.ReadLine());
            //Console.Write("Введите третье число: ");
            //int c = Convert.ToInt32(Console.ReadLine());
            //int maxVal = 0;
            //if ((a > b) && (a > c)) maxVal = a;
            //else if ((b > a) && (b > c)) maxVal = b;
            //else if ((c > b) && (c > a)) maxVal = c;
            //if (maxVal > 0) Console.Write($"Максимальное число: {maxVal}");
            //else Console.Write($"Числа равны");



            //3rd

            //Console.Write("Введите первое число: ");
            //int a = Convert.ToInt32(Console.ReadLine());
            //Console.Write("Введите второе число: ");
            //int b = Convert.ToInt32(Console.ReadLine());
            //Console.Write("Введите третье число: ");
            //int c = Convert.ToInt32(Console.ReadLine());
            //if (a > b)
            //{
            //    int x = a; a = b; b = x;
            //}
            //if (b > c)
            //{
            //    int x = b; b = c; c = x;
            //}
            //if (a > b)
            //{
            //    int x = a; a = b; b = x;
            //}
            //Console.WriteLine($"Числа в порядке возрастания: {a}, {b}, {c}");



            //4th

            //Console.Write("Введите первую координату коня: ");
            //int h_f = Convert.ToInt32(Console.ReadLine());
            //Console.Write("Введите вторую координату коня: ");
            //int h_s = Convert.ToInt32(Console.ReadLine());
            //Console.Write("Введите первую координату фигуры: ");
            //int f_f = Convert.ToInt32(Console.ReadLine());
            //Console.Write("Введите вторую координату фигуры: ");
            //int f_s = Convert.ToInt32(Console.ReadLine());
            //int h_Diff = h_f - f_f;
            //if (h_Diff < 0) h_Diff = -h_Diff;
            //int f_Diff = h_s - f_s;
            //if (f_Diff < 0) f_Diff = -f_Diff;
            //if ((h_Diff == 1 && f_Diff == 2) || (h_Diff == 2 && f_Diff == 1)) Console.WriteLine("Конь бьёт фигуру");
            //else Console.WriteLine("Конь не бьёт фигуру");



            //5th

            //Console.Write("Введите первую координату ферзя: ");
            //int f_f = Convert.ToInt32(Console.ReadLine());
            //Console.Write("Введите вторую координату ферзя: ");
            //int f_s = Convert.ToInt32(Console.ReadLine());
            //Console.Write("Введите первую координату фигуры: ");
            //int h_f = Convert.ToInt32(Console.ReadLine());
            //Console.Write("Введите вторую координату фигуры: ");
            //int h_s = Convert.ToInt32(Console.ReadLine());
            //if (f_f == h_f || f_s == h_s || Math.Abs(f_f - h_f) == Math.Abs(f_s - h_s)) Console.WriteLine($"Ферзь бьёт фигуру");
            //Console.WriteLine($"Ферзь не бьёт фигуру");



            //6th

            //Console.Write("Введите день: ");
            //int day = Convert.ToInt32(Console.ReadLine());
            //Console.Write("Введите месяц: ");
            //int month = Convert.ToInt32(Console.ReadLine());
            //Console.Write("Введите год: ");
            //int year = Convert.ToInt32(Console.ReadLine());            

            //bool check = true;

            //if ((month < 1 || month > 12) || (day < 1 || day > 31)) check = false;
            //else
            //{
            //    if ((month == 4 || month == 6 || month == 9 || month == 11) && (day > 30)) check = false;                

            //    else if (month == 2)
            //    {
            //        if ((year % 400 == 0) || (year % 4 == 0 && year % 100 != 0))
            //        {
            //            if (day > 29) check = false;
            //        }
            //        else
            //        {
            //            if (day > 28) check = false;
            //        }
            //    }
            //}
            //if (check == true) Console.WriteLine("Дата корректна");
            //else Console.WriteLine("Дата некорректна");



            //7th

            //Console.Write("Введите день: ");
            //int day = Convert.ToInt32(Console.ReadLine());
            //Console.Write("Введите месяц: ");
            //int month = Convert.ToInt32(Console.ReadLine());
            //Console.Write("Введите год: ");
            //int year = Convert.ToInt32(Console.ReadLine());
            //int nextDay = day + 1;
            //int nextMonth = month;
            //int nextYear = year;

            //int maxDaysInMonth = 31;

            //if (month == 2)
            //{
            //    if ((year % 400 == 0) || (year % 4 == 0 && year % 100 != 0)) maxDaysInMonth = 29;
            //    else maxDaysInMonth = 28;
            //}
            //else if (month == 4 || month == 6 || month == 9 || month == 11) maxDaysInMonth = 30;

            //if (nextDay > maxDaysInMonth)
            //{
            //    nextDay = 1;
            //    nextMonth++;

            //    if (nextMonth > 12)
            //    {
            //        nextMonth = 1;
            //        nextYear++;
            //    }
            //}
            //if ((nextDay < 10) || (nextMonth < 10))
            //{
            //    if ((nextDay < 10) && (nextMonth < 10)) Console.WriteLine($"Дата следующего дня: 0{nextDay}.0{nextMonth}.{nextYear}");
            //    else if (nextDay < 10) Console.WriteLine($"Дата следующего дня: 0{nextDay}.{nextMonth}.{nextYear}");
            //    else if (nextMonth < 10) Console.WriteLine($"Дата следующего дня: {nextDay}.0{nextMonth}.{nextYear}");
            //}
            //else Console.WriteLine($"Дата следующего дня: {nextDay}.{nextMonth}.{nextYear}");



            //8th

            //Console.Write("Введите число: ");
            //int rub = Convert.ToInt32(Console.ReadLine());
            //string end = "";
            //if ((rub % 100 == 11) || (rub % 100 == 12) || (rub % 100 == 13) || (rub % 100 == 14)) end = "рублей";
            //else if (rub % 10 == 1) end = "рубль";
            //else if ((rub % 10 == 2) || (rub % 10 == 3) || (rub % 10 == 4)) end = "рубля";
            //else end = "рублей";
            //Console.WriteLine($"{rub} {end}");
        }
    }
}
