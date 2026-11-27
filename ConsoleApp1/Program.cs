using System;
using System.Globalization;
using SimpleClassLibrary;

namespace LabWorkOOP
{
    class Program
    {
        public static Entrant[] ReadEntrantsFromKeyboard()
        {
            Console.Write("Введіть кількість абітурієнтів (n): ");
            int n;
            while (!int.TryParse(Console.ReadLine(), out n) || n <= 0)
            {
                Console.Write("Будь ласка, введіть коректне додатне число: ");
            }

            Entrant[] entrants = new Entrant[n];
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"\n--- Введення даних для абітурієнта #{i + 1} ---");
                Console.Write("Прізвище та ініціали: ");
                string name = Console.ReadLine();

                Console.Write("Ідентифікаційний код: ");
                string id = Console.ReadLine();

                Console.Write("Середній бал атестата (наприклад, 4.95): ");
                double avg;
                while (!double.TryParse(Console.ReadLine(), NumberStyles.Any, CultureInfo.CurrentCulture, out avg))
                {
                    Console.Write("Помилка. Введіть числове значення для середнього бала: ");
                }

                Console.Write("Чи нагороджений медаллю? (1 - так, 0 - ні): ");
                bool awarded = Console.ReadLine() == "1";

                Console.Write("Введіть кількість предметів ЗНО для цього абітурієнта: ");
                int znoCount;
                while (!int.TryParse(Console.ReadLine(), out znoCount) || znoCount < 0)
                {
                    Console.Write("Введіть коректне число предметів: ");
                }

                ZNO[] znoArray = new ZNO[znoCount];
                for (int j = 0; j < znoCount; j++)
                {
                    Console.WriteLine($"  Предмет ЗНО #{j + 1}:");
                    Console.Write("  Назва предмета: ");
                    string subjName = Console.ReadLine();

                    Console.Write("  Кількість балів: ");
                    double pts;
                    while (!double.TryParse(Console.ReadLine(), NumberStyles.Any, CultureInfo.CurrentCulture, out pts))
                    {
                        Console.Write("  Помилка. Введіть бали числом: ");
                    }

                    znoArray[j] = new ZNO(subjName, pts);
                }

                entrants[i] = new Entrant(name, id, avg, awarded, znoArray);
                entrants[i].InputTuitionFromKeyboard();
            }

            Console.WriteLine("\nМасив абітурієнтів успішно сформовано!");
            return entrants;
        }

        public static void PrintSingleEntrant(Entrant entrant)
        {
            if (entrant == null)
            {
                Console.WriteLine("Об'єкт порожній.");
                return;
            }
            Console.WriteLine(entrant.ToString());
        }

        public static void PrintAllEntrants(Entrant[] entrants)
        {
            if (entrants == null || entrants.Length == 0)
            {
                Console.WriteLine("Масив абітурієнтів порожній або ще не створений!");
                return;
            }

            Console.WriteLine("\n================ СПИСОК АБІТУРІЄНТІВ ================");
            for (int i = 0; i < entrants.Length; i++)
            {
                Console.WriteLine($"\n[Абітурієнт #{i + 1}]");
                PrintSingleEntrant(entrants[i]);
                Console.WriteLine(new string('-', 40));
            }
        }

        public static void PrintAllTuition(Entrant[] entrants)
        {
            if (entrants == null || entrants.Length == 0)
            {
                Console.WriteLine("Масив абітурієнтів порожній або ще не створений!");
                return;
            }

            Console.WriteLine("\n================ ВАРТІСТЬ НАВЧАННЯ ================");
            for (int i = 0; i < entrants.Length; i++)
            {
                Console.WriteLine($"\n[Абітурієнт #{i + 1}]");
                entrants[i].PrintTuitionInfo();
                Console.WriteLine(new string('-', 40));
            }
        }

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            Entrant[] entrants = null;
            int choice;
            do
            {
                Console.WriteLine("\n==================== МЕНЮ ЛАБОРАТОРНОЇ №7 ====================");
                Console.WriteLine("1. Ввести дані та сформувати масив абітурієнтів (з клавіатури)");
                Console.WriteLine("2. Вивести на екран всі об'єкти з масиву");
                Console.WriteLine("3. Вивести інформацію про конкретного абітурієнта за індексом");
                Console.WriteLine("4. Вивести вартість навчання для кожного абітурієнта");
                Console.WriteLine("5. Перевірити роботу конструктора копіювання та методів класу");
                Console.WriteLine("6. Вихід");
                Console.Write("Оберіть пункт меню (1-6): ");

                if (!int.TryParse(Console.ReadLine(), out choice))
                {
                    Console.WriteLine("Невірний ввід. Будь ласка, введіть число від 1 до 6.");
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        entrants = ReadEntrantsFromKeyboard();
                        break;
                    case 2:
                        PrintAllEntrants(entrants);
                        break;
                    case 3:
                        if (entrants == null || entrants.Length == 0)
                        {
                            Console.WriteLine("Спершу сформуйте масив абітурієнтів (пункт 1)!");
                            break;
                        }
                        Console.Write($"Введіть індекс абітурієнта (від 0 до {entrants.Length - 1}): ");
                        if (int.TryParse(Console.ReadLine(), out int idx) && idx >= 0 && idx < entrants.Length)
                        {
                            Console.WriteLine($"\n--- Інформація про абітурієнта #{idx} ---");
                            PrintSingleEntrant(entrants[idx]);
                        }
                        else
                        {
                            Console.WriteLine("Неправильний індекс!");
                        }
                        break;
                    case 4:
                        PrintAllTuition(entrants);
                        break;
                    case 5:
                        ZNO sampleZno = new ZNO("Математика", 195.5);
                        ZNO copiedZno = new ZNO(sampleZno);

                        Entrant sampleEntrant = new Entrant("Шевченко Т.Г.", "1234567890", 4.92, true, new ZNO[] { copiedZno }, 4500.0);
                        Entrant copiedEntrant = new Entrant(sampleEntrant);

                        Console.WriteLine("\n--- Демонстрація конструктора копіювання та методів ---");
                        Console.WriteLine("Скопійований абітурієнт:");
                        Console.WriteLine(copiedEntrant);
                        copiedEntrant.PrintTuitionInfo();
                        Console.WriteLine($"Найкращий предмет: {copiedEntrant.GetBestSubject()}");
                        Console.WriteLine($"На вершині рейтингу? {copiedEntrant.IsOnTopOfTheRating()}");
                        break;
                    case 6:
                        Console.WriteLine("Вихід з програми. Гарного дня!");
                        break;
                    default:
                        Console.WriteLine("Невірний вибір. Спробуйте ще раз.");
                        break;
                }
            } while (choice != 6);
        }
    }
}
