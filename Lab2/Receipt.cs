namespace Lab2
{
    // Производный класс "Квитанция"
    public class Receipt : Document
    {
        public const string DefaultPayer = "не задан";
        public const string DefaultPurpose = "не задано";
        public const decimal DefaultAmount = 1;

        private string _payer;
        private string _purpose;
        private decimal _amount;

        // Плательщик
        public string Payer
        {
            get { return _payer; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _payer = value;
                }
            }
        }

        // Назначение платежа
        public string Purpose
        {
            get { return _purpose; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _purpose = value;
                }
            }
        }

        // Сумма платежа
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

        // Конструктор по умолчанию
        public Receipt() : base()
        {
            _payer = DefaultPayer;
            _purpose = DefaultPurpose;
            _amount = DefaultAmount;
        }

        // Конструктор с параметрами
        public Receipt(string number, Date date, Organization organization,
            string payer, string purpose, decimal amount)
            : base(number, date, organization)
        {
            _payer = DefaultPayer;
            _purpose = DefaultPurpose;
            _amount = DefaultAmount;

            Payer = payer;
            Purpose = purpose;
            Amount = amount;
        }

        public override decimal GetTotal()
        {
            return Amount;
        }

        public override string GetTitle()
        {
            return "Квитанция";
        }

        public override string ToString()
        {
            return "Квитанция: " + GetCommonInfo() + ", плательщик " + Payer
                + ", назначение: " + Purpose + ", сумма " + Amount.ToString("F2") + " руб.";
        }
    }
}
