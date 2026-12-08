using System;

namespace Lab2
{
    // Класс "Дата"
    public class Date
    {
        public const int DefaultDay = 1;
        public const int DefaultMonth = 1;
        public const int DefaultYear = 2026;

        private int _day;
        private int _month;
        private int _year;

        public int Day
        {
            get { return _day; }
        }

        public int Month
        {
            get { return _month; }
        }

        public int Year
        {
            get { return _year; }
        }

        // Конструктор по умолчанию
        public Date()
        {
            _day = DefaultDay;
            _month = DefaultMonth;
            _year = DefaultYear;
        }

        // Конструктор с параметрами (если дата некорректна, остаются значения по умолчанию)
        public Date(int day, int month, int year) : this()
        {
            if (IsCorrect(day, month, year))
            {
                _day = day;
                _month = month;
                _year = year;
            }
        }

        // Проверка, что дата существует
        public static bool IsCorrect(int day, int month, int year)
        {
            if (year < 1 || month < 1 || month > 12 || day < 1)
            {
                return false;
            }
            return day <= DaysInMonth(month, year);
        }

        // Количество дней в месяце
        public static int DaysInMonth(int month, int year)
        {
            if (month == 2)
            {
                if (IsLeapYear(year))
                {
                    return 29;
                }
                return 28;
            }
            if (month == 4 || month == 6 || month == 9 || month == 11)
            {
                return 30;
            }
            return 31;
        }

        // Високосный ли год
        public static bool IsLeapYear(int year)
        {
            return (year % 4 == 0 && year % 100 != 0) || year % 400 == 0;
        }

        public override string ToString()
        {
            return _day.ToString("00") + "." + _month.ToString("00") + "." + _year;
        }
    }
}
