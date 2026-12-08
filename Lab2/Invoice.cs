using System;
using System.Collections.Generic;

namespace Lab2
{
    // Производный класс "Накладная"
    public class Invoice : Document
    {
        private Organization _recipient;
        private List<InvoiceItem> _items;

        // Получатель груза
        public Organization Recipient
        {
            get { return _recipient; }
            set
            {
                if (value != null)
                {
                    _recipient = value;
                }
            }
        }

        // Количество позиций
        public int ItemsCount
        {
            get { return _items.Count; }
        }

        // Конструктор по умолчанию
        public Invoice() : base()
        {
            _recipient = new Organization();
            _items = new List<InvoiceItem>();
        }

        // Конструктор с параметрами
        public Invoice(string number, Date date, Organization organization, Organization recipient)
            : base(number, date, organization)
        {
            _recipient = new Organization();
            _items = new List<InvoiceItem>();

            Recipient = recipient;
        }

        // Добавление позиции в накладную
        public void AddItem(InvoiceItem item)
        {
            if (item != null)
            {
                _items.Add(item);
            }
        }

        public override decimal GetTotal()
        {
            decimal total = 0;
            foreach (InvoiceItem item in _items)
            {
                total += item.GetCost();
            }
            return total;
        }

        public override string GetTitle()
        {
            return "Накладная";
        }

        // Переопределённая печать: дополнительно выводит список позиций
        public override void Print()
        {
            Console.WriteLine(GetTitle() + " № " + Number + " от " + Date);
            Console.WriteLine("Отправитель: " + Organization);
            Console.WriteLine("Получатель: " + Recipient);
            for (int i = 0; i < _items.Count; i++)
            {
                Console.WriteLine("  " + (i + 1) + ". " + _items[i]);
            }
            Console.WriteLine("Итого: " + GetTotal().ToString("F2") + " руб.");
        }

        public override string ToString()
        {
            return "Накладная: " + GetCommonInfo() + ", получатель " + Recipient.Name
                + ", позиций " + ItemsCount + ", итого " + GetTotal().ToString("F2") + " руб.";
        }
    }
}
