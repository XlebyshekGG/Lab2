namespace Lab2
{
    // Позиция накладной (товар)
    public class InvoiceItem
    {
        public const string DefaultName = "не задан";
        public const int DefaultQuantity = 1;
        public const decimal DefaultPrice = 1;

        private string _name;
        private int _quantity;
        private decimal _price;

        // Наименование товара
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

        // Количество
        public int Quantity
        {
            get { return _quantity; }
            set
            {
                if (value > 0)
                {
                    _quantity = value;
                }
            }
        }

        // Цена за единицу
        public decimal Price
        {
            get { return _price; }
            set
            {
                if (value > 0)
                {
                    _price = value;
                }
            }
        }

        // Конструктор по умолчанию
        public InvoiceItem()
        {
            _name = DefaultName;
            _quantity = DefaultQuantity;
            _price = DefaultPrice;
        }

        // Конструктор с параметрами
        public InvoiceItem(string name, int quantity, decimal price) : this()
        {
            Name = name;
            Quantity = quantity;
            Price = price;
        }

        // Стоимость позиции
        public decimal GetCost()
        {
            return Quantity * Price;
        }

        public override string ToString()
        {
            return "Позиция: " + Name + ", " + Quantity + " шт. по " + Price.ToString("F2") + " руб., стоимость " + GetCost().ToString("F2") + " руб.";
        }
    }
}
