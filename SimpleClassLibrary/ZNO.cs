using System;

namespace SimpleClassLibrary
{
    public class ZNO
    {
        private string subject;
        private double points;

        public ZNO()
        {
            subject = "Не визначено";
            points = 0.0;
        }

        public ZNO(string subject, double points)
        {
            this.subject = subject;
            this.points = points;
        }

        public ZNO(string subject)
        {
            this.subject = subject;
            this.points = 100.0;
        }

        public ZNO(ZNO other)
        {
            this.subject = other.subject;
            this.points = other.points;
        }

        public string Subject
        {
            get { return subject; }
            set { subject = value; }
        }

        public double Points
        {
            get { return points; }
            set { points = value; }
        }

        public override string ToString()
        {
            return $"Предмет: {subject}, Бали: {points}";
        }
    }
}