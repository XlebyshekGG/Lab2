using System;

namespace Lab2
{
    // Абстрактный базовый класс "Документ"
    public abstract class Document : IPrintable
    {
        public const string DefaultNumber = "б/н";

        private string _number;
        private Date _date;
        private Organization _organization;

        // Номер документа
        public string Number
        {
            get { return _number; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _number = value;
                }
            }
        }

        // Дата составления
        public Date Date
        {
            get { return _date; }
            set
            {
                if (value != null)
                {
                    _date = value;
                }
            }
        }

        // Организация, выдавшая документ
        public Organization Organization
        {
            get { return _organization; }
            set
            {
                if (value != null)
                {
                    _organization = value;
                }
            }
        }

        // Конструктор по умолчанию
        public Document()
        {
            _number = DefaultNumber;
            _date = new Date();
            _organization = new Organization();
        }

        // Конструктор с параметрами
        public Document(string number, Date date, Organization organization) : this()
        {
            Number = number;
            Date = date;
            Organization = organization;
        }

        // Абстрактный метод: общая сумма по документу
        public abstract decimal GetTotal();

        // Виртуальный метод: название документа
        public virtual string GetTitle()
        {
            return "Документ";
        }

        // Общая часть описания для всех документов
        protected string GetCommonInfo()
        {
            return "№ " + Number + " от " + Date + ", " + Organization;
        }

        // Виртуальный метод: вывод документа на печать
        public virtual void Print()
        {
            Console.WriteLine(GetTitle() + " № " + Number + " от " + Date);
            Console.WriteLine(Organization);
            Console.WriteLine("Итого: " + GetTotal().ToString("F2") + " руб.");
        }

        public override string ToString()
        {
            return "Документ: " + GetCommonInfo();
        }
    }
}
