using System;

namespace Lab2
{
    // Класс "Чек"
    public sealed class Check : Document
    {
        public const string DefaultCashier = "не задан";
        public const decimal DefaultAmount = 1;

        private string _cashier;
        private decimal _amount;
        private decimal _paid;

        // Кассир
        public string Cashier
        {
            get { return _cashier; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _cashier = value;
                }
            }
        }

        // Сумма покупки
        public decimal Amount
        {
            get { return _amount; }
            set
            {
                if (value > 0)
                {
                    _amount = value;
                }
            }
        }

        // Внесённая покупателем сумма
        public decimal Paid
        {
            get { return _paid; }
            set
            {
                if (value >= _amount)
                {
                    _paid = value;
                }
            }
        }

        // Конструктор по умолчанию
        public Check() : base()
        {
            _cashier = DefaultCashier;
            _amount = DefaultAmount;
            _paid = DefaultAmount;
        }

        // Конструктор с параметрами
        public Check(string number, Date date, Organization organization,
            string cashier, decimal amount, decimal paid)
            : base(number, date, organization)
        {
            _cashier = DefaultCashier;
            _amount = DefaultAmount;
            _paid = DefaultAmount;

            Cashier = cashier;
            Amount = amount;
            Paid = paid;
        }

        // Сдача
        public decimal GetChange()
        {
            return Paid - Amount;
        }

        public override decimal GetTotal()
        {
            return Amount;
        }

        public override string GetTitle()
        {
            return "Кассовый чек";
        }

        // Переопределённая печать: дополнительно выводит сдачу
        public override void Print()
        {
            base.Print();
            Console.WriteLine("Кассир: " + Cashier);
            Console.WriteLine("Внесено: " + Paid.ToString("F2") + " руб., сдача: " + GetChange().ToString("F2") + " руб.");
        }

        public override string ToString()
        {
            return "Чек: " + GetCommonInfo() + ", кассир " + Cashier + ", сумма " + Amount.ToString("F2") + " руб., внесено " + Paid.ToString("F2") + " руб.";
        }
    }
}
