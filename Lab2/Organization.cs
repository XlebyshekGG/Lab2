using System;

namespace Lab2
{
    // Класс "Организация"
    public class Organization
    {
        public const string DefaultName = "не задана";
        public const string DefaultInn = "0000000000";

        private string _name;
        private string _inn;

        // Название организации
        public string Name
        {
            get { return _name; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _name = value;
                }
            }
        }

        // ИНН (10 цифр)
        public string Inn
        {
            get { return _inn; }
            set
            {
                if (IsInnCorrect(value))
                {
                    _inn = value;
                }
            }
        }

        // Конструктор по умолчанию
        public Organization()
        {
            _name = DefaultName;
            _inn = DefaultInn;
        }

        // Конструктор с параметрами
        public Organization(string name, string inn) : this()
        {
            Name = name;
            Inn = inn;
        }

        // Проверка ИНН: ровно 10 цифр
        private static bool IsInnCorrect(string inn)
        {
            if (inn == null || inn.Length != 10)
            {
                return false;
            }
            foreach (char c in inn)
            {
                if (!char.IsDigit(c))
                {
                    return false;
                }
            }
            return true;
        }

        // Организации равны, если совпадают название и ИНН
        public override bool Equals(object? obj)
        {
            Organization? other = obj as Organization;
            if (other == null)
            {
                return false;
            }
            return string.Equals(Name, other.Name, StringComparison.OrdinalIgnoreCase)
                && Inn == other.Inn;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Name.ToLower(), Inn);
        }

        public override string ToString()
        {
            return "Организация: " + Name + ", ИНН " + Inn;
        }
    }
}
