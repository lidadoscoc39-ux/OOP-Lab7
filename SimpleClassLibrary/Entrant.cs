using System;
using System.Globalization;

namespace SimpleClassLibrary
{
    public class Entrant
    {
        private string fullName;
        private string idNum;
        private double avgPoints;
        private bool isAwarded;
        private ZNO[] znoResults;
        private double monthlyTuition;

        public Entrant()
        {
            fullName = "Невідомо";
            idNum = "000000000";
            avgPoints = 0.0;
            isAwarded = false;
            znoResults = new ZNO[0];
            monthlyTuition = 0.0;
        }

        public Entrant(string fullName, string idNum, double avgPoints, bool isAwarded, ZNO[] znoResults, double monthlyTuition = 0.0)
        {
            this.fullName = fullName;
            this.idNum = idNum;
            this.avgPoints = avgPoints;
            this.isAwarded = isAwarded;
            this.znoResults = znoResults ?? new ZNO[0];
            this.monthlyTuition = monthlyTuition >= 0 ? monthlyTuition : 0.0;
        }

        public Entrant(string fullName, string idNum, double avgPoints, bool isAwarded)
        {
            this.fullName = fullName;
            this.idNum = idNum;
            this.avgPoints = avgPoints;
            this.isAwarded = isAwarded;
            this.znoResults = new ZNO[0];
            this.monthlyTuition = 0.0;
        }

        public Entrant(Entrant other)
        {
            this.fullName = other.fullName;
            this.idNum = other.idNum;
            this.avgPoints = other.avgPoints;
            this.isAwarded = other.isAwarded;
            this.monthlyTuition = other.monthlyTuition;

            if (other.znoResults != null)
            {
                this.znoResults = new ZNO[other.znoResults.Length];
                for (int i = 0; i < other.znoResults.Length; i++)
                {
                    this.znoResults[i] = new ZNO(other.znoResults[i]);
                }
            }
            else
            {
                this.znoResults = new ZNO[0];
            }
        }

        public string FullName
        {
            get { return fullName; }
            set { fullName = value; }
        }

        public string IdNum
        {
            get { return idNum; }
            set { idNum = value; }
        }

        public double AvgPoints
        {
            get { return avgPoints; }
            set { avgPoints = value; }
        }

        public bool IsAwarded
        {
            get { return isAwarded; }
            set { isAwarded = value; }
        }

        public ZNO[] ZnoResults
        {
            get { return znoResults; }
            set { znoResults = value; }
        }

        public double MonthlyTuition
        {
            get { return monthlyTuition; }
            set { monthlyTuition = value >= 0 ? value : 0.0; }
        }

        public double YearlyTuition
        {
            get { return monthlyTuition * 10.0; }
            set { monthlyTuition = value >= 0 ? value / 10.0 : 0.0; }
        }

        public double TotalTuition
        {
            get { return monthlyTuition * 40.0; }
            set { monthlyTuition = value >= 0 ? value / 40.0 : 0.0; }
        }
        public void InputTuitionFromKeyboard()
        {
            Console.WriteLine("Оберіть одиниці вимірювання для введення вартості навчання:");
            Console.WriteLine("  1 - за місяць");
            Console.WriteLine("  2 - за рік (10 місяців)");
            Console.WriteLine("  3 - за весь період навчання (40 місяців)");
            Console.Write("Ваш вибір (1-3): ");

            int unitChoice;
            while (!int.TryParse(Console.ReadLine(), out unitChoice) || unitChoice < 1 || unitChoice > 3)
            {
                Console.Write("Невірний вибір. Введіть 1, 2 або 3: ");
            }

            Console.Write("Введіть суму в гривнях: ");
            double amount;
            while (!double.TryParse(Console.ReadLine(), NumberStyles.Any, CultureInfo.CurrentCulture, out amount) || amount < 0)
            {
                Console.Write("Помилка. Введіть коректне невід'ємне число: ");
            }

            switch (unitChoice)
            {
                case 1:
                    MonthlyTuition = amount;
                    break;
                case 2:
                    YearlyTuition = amount;
                    break;
                case 3:
                    TotalTuition = amount;
                    break;
            }
        }

        public void PrintTuitionInfo()
        {
            Console.WriteLine($"Вартість навчання для абітурієнта {fullName}:");
            Console.WriteLine($"  - за місяць: {MonthlyTuition:F2} грн");
            Console.WriteLine($"  - за рік (10 міс.): {YearlyTuition:F2} грн");
            Console.WriteLine($"  - за весь період (40 міс.): {TotalTuition:F2} грн");
        }

        public string GetBestSubject()
        {
            if (znoResults == null || znoResults.Length == 0)
                return "Немає даних про ЗНО";

            string bestSubj = znoResults[0].Subject;
            double maxPoints = znoResults[0].Points;

            for (int i = 1; i < znoResults.Length; i++)
            {
                if (znoResults[i].Points > maxPoints)
                {
                    maxPoints = znoResults[i].Points;
                    bestSubj = znoResults[i].Subject;
                }
            }

            return bestSubj;
        }

        public bool IsOnTopOfTheRating()
        {
            return isAwarded && (avgPoints >= 4.9);
        }

        public override string ToString()
        {
            string znoStr = "";
            if (znoResults != null && znoResults.Length > 0)
            {
                foreach (var z in znoResults)
                {
                    znoStr += "\n    - " + z.ToString();
                }
            }
            else
            {
                znoStr = " Відсутні";
            }

            return $"Абітурієнт: {fullName}\n" +
                   $"Ідентифікаційний код: {idNum}\n" +
                   $"Середній бал атестата: {avgPoints}\n" +
                   $"Медаль: {(isAwarded ? "Так" : "Ні")}\n" +
                   $"Результати ЗНО:{znoStr}\n" +
                   $"Найкращий предмет: {GetBestSubject()}\n" +
                   $"Претендент на верхівку рейтингу: {(IsOnTopOfTheRating() ? "Так" : "Ні")}\n" +
                   $"Вартість навчання: {MonthlyTuition:F2} грн/міс | {YearlyTuition:F2} грн/рік | {TotalTuition:F2} грн/весь період";
        }
    }
}