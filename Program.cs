using System;
using System.Diagnostics.CodeAnalysis;
using System.Net.Security;

namespace Program
{
    class Program
    {
        static void Main(string[] args)
        {
            // Шаг 2. Арифметические операции 

            /*
            double a = 10;
            double b = 3;
            double c = a / b;
            Console.WriteLine($"Переменная c = {c}");

            double x = 10 / 3;
            Console.WriteLine($"Переменная x = {x}");

            int x1 = 4;
            int y1 = ++x1;
            Console.WriteLine($"x1 = {x1}, y1 = {y1}");

            int x2 = 4;
            int y2 = ++x1;
            Console.WriteLine($"x2 = {x2}, y2 = {y2}");*/

            /*double a = 0.1;
            double b = 0.2;
            double c = a + b;
            double d = 0.3;
            Console.WriteLine(c == d);

            decimal x = 0.1m;
            decimal y = 0.2m;
            decimal z = x + y;
            decimal e = 0.3m;
            Console.WriteLine(z == e);*/

            // Шаг 3. Логические операции

            /*int a = 25;
            int b = 17;
            Console.WriteLine(a == b);*/

            /*int a = 45;
            int b = 13;
            Console.WriteLine(a != b);
            Console.WriteLine(a != 45);*/

            /*int a = 45;
            int b = 13;
            Console.WriteLine(a < b);

            int a = 45;
            int b = 13; 
            Console.WriteLine(a > b);

            int a = 45;
            int b = 13;
            Console.WriteLine(a <= b);

            int a = 45;
            int b = 13;
            Console.WriteLine(a >= b);*/

            /*bool x1 = (5 > 6) | (4 < 6);
            bool x2 = (5 > 6) | (4 > 6);
            Console.WriteLine(x1);
            Console.WriteLine(x2);*/

            /*bool x1 = (5 > 6) & (4 < 6);
            bool x2 = (5 > 6) & (4 > 6);
            Console.WriteLine(x1);
            Console.WriteLine(x2);

            bool x1 = (5 > 6) || (4 < 6);
            bool x2 = (5 > 6) || (4 > 6);
            Console.WriteLine(x1);
            Console.WriteLine(x2);

            bool x1 = (5 > 6) && (4 < 6);
            bool x2 = (5 > 6) && (4 > 6);
            Console.WriteLine(x1);
            Console.WriteLine(x2);*/

            // Шаг 4. Преобразование базовых типов данных

            /*int a = 250;
            int b = 10;
            byte c = (byte)(a + b); // 4*/

            // Шаг 5.Форматированный вывод строк

            /*double number = 1234.56789;
            Console.WriteLine("{0:F2}", number);
            Console.WriteLine("{0:C}", number);
            Console.WriteLine("{0:P}", number);*/

            // Шаг 9. Условные конструкции if/else

            /*Console.WriteLine("Введите целое число: ");
            string? input = Console.ReadLine();
            int number = Convert.ToInt32(input);

            if (number > 0)
            {
                Console.WriteLine("Число положительное.");
            }
            else if (number < 0)
            {
                Console.WriteLine("Число отрицательное.");
            }
            else
            {
                Console.WriteLine("Это ноль.");
            }*/

            // Шаг 10. Тернарный оператор 

            /*int x = 3;
            int y = 2;

            int z = x < y ? (x + y) : (x - y);
            Console.WriteLine(z);*/

            // Шаг 11. Конструкция switch/case 

            /*string game = "Dota 2";

            switch (game)
            {
                case "Dota 2":
                    Console.WriteLine("Baua игра - Dota 2");
                    break;
                case "CS":
                    Console.WriteLine("Baua игра - Counter-Strike");
                    break;
                case "Minecraft":
                    Console.WriteLine("Baua игра - Minecraft");
                    break;
            }*/

            /*string game = "Minecraft";

            switch (game)
            {
                case "Dota 2":
                    Console.WriteLine("Baua игра - Dota 2");
                    break;
                case "CS":
                    Console.WriteLine("Baua игра - Counter-Strike");
                    break;
                case "Minecraft":
                    Console.WriteLine("Baua игра - Minecraft");
                    goto case "Dota 2";
                default:
                    Console.WriteLine("Игра не найдена");
                    break;
            }*/

            /*string game = Console.ReadLine().ToLower();

            switch (game)
            {
                case "dota 2":
                    Console.WriteLine("Baua игра - Dota 2");
                    break;
                case "cs":
                    Console.WriteLine("Baua игра - Counter-Strike");
                    break;
                case "minecraft":
                    Console.WriteLine("Baua игра - Minecraft");
                    goto case "dota 2";
                default:
                    Console.WriteLine("Игра не найдена");
                    break;
            }*/

            //1 zadanie

            Console.Write("Введите число: ");
            int a = int.Parse(Console.ReadLine());
            if (a % 2 == 0)
            {
                Console.WriteLine("Ваше число четное");
            }
            else
            {
                Console.WriteLine("Ваше число NE четное");
            }

            // 2 задание

            Console.Write("Введите пароль: ");
            string pas1 = Console.ReadLine();

            Console.Write("Подтвердите пароль: ");
            string pas2 = Console.ReadLine();

            if (pas1 == pas2)
            {
                Console.WriteLine("Пароль принят");
            }
            else
            {
                Console.WriteLine("Пароль не принят");
            }

            //3 zadanie

            Console.Write("Введите целое положительное четырёхзначное число.");
            int y = int.Parse(Console.ReadLine());

            Console.WriteLine(y / 1000); // 1 
            Console.WriteLine(y % 10); // 4
            Console.WriteLine(y / 100 % 10); // 2
            Console.WriteLine(y / 10 % 10);
            if ((y / 1000) + (y % 10) == (y / 100 % 10) - (y / 10 % 10))
            {
                Console.WriteLine("YES");
            }
            else
            {
                Console.WriteLine("NO");

            }

            // 4 zadanie

            Console.Write("Введите ваш возраст: ");
            int age = int.Parse(Console.ReadLine());
            if (age >= 18)
            {
                Console.WriteLine("Доступ разрешен");
            }
            else
            {
                Console.WriteLine("Доступ запрещен");
            }

            //5 zadanie

            Console.Write("Введите 1-ое число: ");
            int num11 = int.Parse(Console.ReadLine());
            Console.Write("Введите 2-ое число: ");
            int num22 = int.Parse(Console.ReadLine());
            if (num11 > num22)
            {
                Console.WriteLine($"{num11} больше чем {num22}");
            }
            else
            {
                Console.WriteLine($"{num22} больше чем {num11}");
            }

            //6 zadanie

            Console.Write("Введите первое число: ");
            int num111 = int.Parse(Console.ReadLine());
            Console.Write("Введите второе число: ");
            int num222 = int.Parse(Console.ReadLine());
            Console.Write("Введите операцию: ");
            string sim = Console.ReadLine();

            if (sim == "+")
            {
                Console.WriteLine($"{num111} + {num111} = {num111 + num222}");
            }
            else if (sim == "-")
            {
                Console.WriteLine($"{num111} - {num111} = {num111 - num222}");
            }
            else if (sim == "*")
            {
                Console.WriteLine($"{num111} * {num111} = {num111 * num222}");
            }
            else if (sim == "/")
            {
                Console.WriteLine($"{num111} / {num111} = {num111 / num222}");
            }

            // 7 zadanie

            for (int i = 1; i < 8; i++)
            {
                switch (i)
                {
                    case 1:
                        Console.WriteLine("Понедельник");
                        break;
                    case 2:
                        Console.WriteLine("Вторник");
                        break;
                    case 3:
                        Console.WriteLine("Среда");
                        break;
                    case 4:
                        Console.WriteLine("Четверг");
                        break;
                    case 5:
                        Console.WriteLine("Пятница");
                        break;
                    case 6:
                        Console.WriteLine("Суббота");
                        break;
                    case 7:
                        Console.WriteLine("Воскресенье");
                        break;

                }
            }

            //8 zadanie

            Console.Write("Введите первое число: ");
            int num3 = int.Parse(Console.ReadLine());
            Console.Write("Введите второе число: ");
            int num4 = int.Parse(Console.ReadLine());
            Console.Write("Введите операцию: ");
            string sim1 = Console.ReadLine();

            switch (sim1)
            {
                case "+":
                    Console.WriteLine($"{num3} + {num4} = {num3 + num4}");
                    break;
                case "-":
                    Console.WriteLine($"{num3} - {num4} = {num3 - num4}");
                    break;
                case "*":
                    Console.WriteLine($"{num3} * {num4} = {num3 * num4}");
                    break;
                case "/":
                    Console.WriteLine($"{num3} / {num4} = {num3 / num4}");
                    break;
            }

            // 9 zadanie

            Console.Write("Выберите урвоень сложности: 1, 2, 3: ");
            int level = int.Parse(Console.ReadLine());

            switch (level)
            {
                case 1:
                    Console.WriteLine("Уровень сложности - легкий");
                    break;
                case 2:
                    Console.WriteLine("Уровень сложности - нормальный");
                    break;
                case 3:
                    Console.WriteLine("Уровень сложности - сложный");
                    break;
            }

            // 11 zadanie

            Console.WriteLine("~~~ World of Warcraft ~~~");
            Console.Write("\nВыберите класс: \n1 - воин \n2 - маг \n3 - разбойник  \n4 - паладин  \n5 - варвар \n6 - охотник \n7 - друид \n8 - жрец \n \n==> ");
            int class1 = int.Parse(Console.ReadLine());

            switch (class1)
            {
                case 1 or 3 or 4 or 5 or 6:
                    Console.WriteLine("\nВы выбрали персонажа ближнего боя");
                    break;
                case 2 or 7 or 8:
                    Console.WriteLine("\nВы выбрали персонажа дальнего боя");
                    break;
            }

            // 12 zadanie

            Console.Write("Введите первое число: ");
            int x1 = int.Parse(Console.ReadLine());

            Console.Write("Введите первое число: ");
            int x2 = int.Parse(Console.ReadLine());

            Console.Write("Введите первое число: ");
            int x3 = int.Parse(Console.ReadLine());

            int sum = 0;

            if (x1 > 0) sum += x1;
            if (x2 > 0) sum += x2;
            if (x3 > 0) sum += x3;

            Console.WriteLine($"{sum}");

            // 13 zadanie

            Console.Write("Выберите дверь: \n1 - Путь A \n2 - Путь B \n \n==> ");
            int path = int.Parse(Console.ReadLine());

            switch (path)
            {
                case 1:
                    Console.WriteLine("Вам нужно будет ответить на загадку дракона: ");
                    Console.Write("\nДракон говорит: \"Кто не дышит, но живет; хоть не нужно — много пьет; и в \r\nжизни, и в смерти тело как лед.\" \n \n==> ");

                    string answer = Console.ReadLine();

                    if (answer == "рыба")
                    {
                        Console.Write("\nВыберите дверь: \nДверь - 1 \nДверь - 2 \n \n==> ");
                        if (int.Parse(Console.ReadLine()) == 1)
                        {
                            Console.WriteLine("\nВы нашли сокровища Dungeon Master’а");
                        }
                        else
                        {
                            Console.WriteLine("\nВы попали в ловушку с ядовитыми шипами");
                        }
                    }

                    break;

                case 2:
                    {
                        Console.Write("\nВыберите дверь: \nДверь - 1 \nДверь - 2 \n \n==> ");
                        if (int.Parse(Console.ReadLine()) == 1)
                        {
                            Console.WriteLine("\nВы нашли сокровища Dungeon Master’а");
                        }
                        else
                        {
                            Console.WriteLine("\nВы попали в ловушку с ядовитыми шипами");
                        }
                    }
                    break;
            }

        }
    }
}


// 10 zadanie
/*namespace Program
{
    internal class Program1 // Объявление класса Program1
    {
        static int health = 100; // Объявление статической переменной health с значением 100
        static void Main(string[] args) // Главный метод программы, который выполняется при запуске
        {
            Console.WriteLine($"Здоровье персонажа: {health}"); // Вывод здоровья  в консоль

            TakeDamage(30); // Вызов  TakeDamage для уменьшения здоровья на 30 единиц
        }
        static void TakeDamage(int damage) // Метод для нанесения урона персонажу
        {
            health -= damage; // Уменьшение здоровья на величину полученного урона

            Console.WriteLine($"Персонаж получил {damage} урона. Текущее здоровье: {health}."); // Вывод информации о полученном уроне и текущем уровне здоровья
        }
    }
}*/