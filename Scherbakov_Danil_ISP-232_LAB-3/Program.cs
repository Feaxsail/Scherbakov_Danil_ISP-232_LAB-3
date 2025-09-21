namespace Scherbakov_Danil_ISP_232_LAB_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //int sum = 0;
            //for (int i = 1; i <= 10; i++)
            //{
            //    sum += i;
            //}
            //Console.WriteLine($"Сумма: {sum}");

            //int i = 10;
            //do{
            //    Console.WriteLine(i);
            //    i--;
            //}
            //while (i > 0);

            //int j = -1;
            //while (j > 0)
            //{
            //    Console.WriteLine(j);
            //    j--;
            //}

            //foreach ( char i in "Hello world")
            //{
            //    Console.WriteLine(i);
            //}

            //for (int i = 0; i < 9; i++)
            //{
            //    if (i == 5)
            //        break;
            //    Console.WriteLine(i);
            //}

            //for (int i=1; i<10; i++) { 
            //for (int j=1; j<10; j++)
            //    {
            //        Console.WriteLine($"{i*j}\t");
            //    }
            //    Console.WriteLine();


            //string? input;
            //Console.WriteLine("Добро пожаловать в эхо-чат! напиши что нибудь( или выход для завершения): ");
            //while (true) {
            //    Console.Write("> ");
            //    input=Console.ReadLine();
            //    if (input == null)
            //        continue;
            //    if (input.ToLower() == "выход")
            //    {
            //        Console.WriteLine("До встречи!");
            //        break;
            //    }
            //    Console.WriteLine($"Вы сказали: {input}");

            //DayOfWeek today = DayOfWeek.Friday;
            //Console.WriteLine(today);

            //DayOfWeek day = DayOfWeek.Saturday;
            //switch (day)
            //{
            //    case DayOfWeek.Saturday:
            //    case DayOfWeek.Sunday:
            //        Console.WriteLine("Выходной");
            //        break;
            //    default:
            //        Console.WriteLine("Будний день");
            //        break;
            //}

            //enum DayOfWeek
            //{
            //    Monday,
            //    Tuesday,
            //    Wednesday,
            //    Thursday,
            //    Friday,
            //    Saturday,
            //    Sunday 
            //}


            //var times = Enum.GetValues(typeof(TimeOfDay));
            //var heroes = Enum.GetValues(typeof(Hero));
            //for (int i = 0; i< times.Length; i++)
            //{
            //    TimeOfDay time = (TimeOfDay)times.GetValue(i);
            //    Console.WriteLine($"\nВремя сейчас: {time} ");
            //    for (int j = 0; j < heroes.Length; j++)
            //    {
            //        Hero h = (Hero)heroes.GetValue(j);
            //        Console.WriteLine($"{h} - ");
            //        switch (time)
            //        {
            //            case TimeOfDay.Утро:
            //                Console.WriteLine(h switch
            //                {
            //                    Hero.воин => "делает зарядку с мечом",
            //                    Hero.маг => "заваривает зелья",
            //                    Hero.вор => "крадется по базару", _=>"ничего не делает"
            //                });
            //                break;
            //            case TimeOfDay.День:
            //                Console.WriteLine(h switch
            //                {
            //                    Hero.воин => "тренируется на арене",
            //                    Hero.маг => "изучает древние книги",
            //                    Hero.вор => "прячется в тенях", _=>""
            //                });
            //                break;
            //            case TimeOfDay.Вечер:
            //                Console.WriteLine(h switch
            //                {
            //                    Hero.воин => "ест мясо у костра",
            //                    Hero.маг => "создает магический щит",
            //                    Hero.вор => "планирует налет", _=> ""
            //                });
            //                break;
            //            case TimeOfDay.Ночь:
            //                Console.WriteLine(h switch
            //                {
            //                    Hero.воин => "спит в палатке",
            //                    Hero.маг => "медитирует под луной",
            //                    Hero.вор => "лезет в чужой дом",
            //                    _ => ""
            //                });
            //                break;
            //        }
            //    }
            //}

            //enum Hero { воин, маг, вор}
            //enum TimeOfDay { Утро, День, Вечер, Ночь}

            //N1:

            //Задание 1
            /*
            var light = Enum.GetValues(typeof(TrafficLight));
            for (int i = 0;i<light.Length;i++)
            {
                TrafficLight lights = (TrafficLight)light.GetValue(i);
                Console.WriteLine($"Цвет: {lights}");
                if(lights == TrafficLight.Green)
                {
                    Console.WriteLine("Цвет: Red");
                }
            }

            enum TrafficLight { Red, Yellow, Green }
            */

            //N2:
            /*
            var zakaz = Enum.GetValues(typeof(OrderStatus));
            for (int i = 0; i < zakaz.Length; i++)
            {
                OrderStatus otmena = (OrderStatus)zakaz.GetValue(i);
                if (otmena == OrderStatus.New || otmena == OrderStatus.Processing)
                {
                    Console.WriteLine("Можно отменить заказ");
                }
            }
            enum OrderStatus { New, Processing, Shipped, Delivered}
            */
            //Задание 3
            /*
            for(int i = 10; i >= 1; i--)
            {
                Console.WriteLine(i);
            }
            */

            //Задание 4
            /*
            int sum = 5;
            for(int i = 1; i <= 10; i++)
            {
                Console.WriteLine($"5 * {i} = {i*sum}");
            }
            */

            //Задание 5
            /*
            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine("Запомни: всего одна ошибка и ты ошибся.");
            }
            */

            //Задание 6
            /*
            Console.Write("Введите число n: ");
            int n = Convert.ToInt32(Console.ReadLine());
            for(int i = 0;i <= n;i++)
            {
                Console.WriteLine($"Квадрат числа {i} = {i*i}");
            }
            */

            //Задание 7
            /*
            Console.Write("Введите предложение: ");
            string? predl = Convert.ToString(Console.ReadLine());

            Console.Write("Введите кол-во повторений: ");
            int n = Convert.ToInt32(Console.ReadLine());

            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"Ваше предложение: {predl}");
            }
            */

            //Задание 8

            /*
            bool hi = true;
            for (int i = 0; i < 10; i++)
            {
                Console.Write("Введите число: ");
                int chislo = Convert.ToInt32(Console.ReadLine());
                if(chislo % 2 != 0)
                {
                    hi = false;
                }
            }
            if (hi)
            {
                Console.WriteLine("YES");
            }
            else
            {
                Console.WriteLine("NO");
            }
            */

            //Задание 9

            /**/
            Console.WriteLine("Добро пожаловать на стрельбище!\nВведите 'Стоп', чтобы завершить стрельбу.");
            int count = 0;
            while (true)
            {
                Console.Write("Нажмите Enter для выстрела: ");
                string lol = Console.ReadLine();
                if (lol == "Стоп")
                {
                    break;
                }
                else
                {
                    count++;
                    Console.WriteLine("Выстрел совершенен");
                }
            }
            Console.WriteLine($"Израсходовано боезапасов: {count}");








        }

    }
}
