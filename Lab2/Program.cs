using System;

namespace Lab2
{
    class Program
    {
        static void Main(string[] args)
        {
            Part1();
            Part2();
        }

        // Часть 1. Перегрузка операций, методы расширения
        static void Part1()
        {
            Console.WriteLine("===== Часть 1. Класс Вектор =====");

            Vector a = new Vector(new double[] { 1, -2, 3 });
            Vector b = new Vector(new double[] { 4, 5, -6 });
            Console.WriteLine("a = " + a);
            Console.WriteLine("b = " + b);

            Console.WriteLine();
            Console.WriteLine("Индексатор: a[1] = " + a[1]);
            a[1] = 2;
            Console.WriteLine("После a[1] = 2: " + a);

            Console.WriteLine();
            Vector sum = a + b;
            Console.WriteLine("Сложение a + b: " + sum);

            Console.WriteLine();
            Console.WriteLine("|a| = " + a.GetNorm() + ", |b| = " + b.GetNorm());
            Console.WriteLine("a > b: " + (a > b));
            Console.WriteLine("a < b: " + (a < b));

            Console.WriteLine();
            Vector c = new Vector(3);
            Console.WriteLine("c до копирования: " + c);
            c.CopyFrom(b);
            Console.WriteLine("После c.CopyFrom(b): " + c);
            Console.WriteLine("Содержимое c и b совпадает (c == b): " + (c == b));
            Console.WriteLine("Содержимое c и b различается (c != b): " + (c != b));

            Console.WriteLine();
            Vector empty = new Vector();
            if (empty)
            {
                Console.WriteLine("Вектор empty пустой");
            }
            else
            {
                Console.WriteLine("Вектор empty не пустой");
            }
            if (a)
            {
                Console.WriteLine("Вектор a пустой");
            }
            else
            {
                Console.WriteLine("Вектор a не пустой");
            }

            Console.WriteLine();
            Console.WriteLine("Методы расширения:");
            string text = "Привет, мир";
            Console.WriteLine("\"" + text + "\".TruncateStart(8) = \"" + text.TruncateStart(8) + "\"");

            Vector mixed = new Vector(new double[] { 3, -1, 0, 7, -5 });
            Console.WriteLine("До удаления положительных: " + mixed);
            Console.WriteLine("После удаления положительных: " + mixed.RemovePositive());
            Console.WriteLine();
        }

        // Часть 2. Наследование, полиморфизм
        static void Part2()
        {
            Console.WriteLine("===== Часть 2. Документы =====");

            Organization shop = new Organization("ООО Ромашка", "5401234567");
            Organization warehouse = new Organization("ООО Склад", "5409876543");

            Receipt receipt = new Receipt("15", new Date(23, 11, 2026), shop,
                "Иванов И.И.", "оплата услуг", 1250.50m);

            Invoice invoice = new Invoice("7", new Date(24, 11, 2026), shop, warehouse);
            invoice.AddItem(new InvoiceItem("Бумага А4", 10, 320m));
            invoice.AddItem(new InvoiceItem("Ручка", 50, 25.5m));

            Check check = new Check("0042", new Date(25, 11, 2026), shop, "Петрова А.С.", 780m, 1000m);

            // Массив ссылок на разнотипные объекты
            object[] items = new object[]
            {
                receipt,
                invoice,
                check,
                shop,
                new Date(30, 11, 2026),
                new InvoiceItem("Скрепки", 3, 45m)
            };

            Console.WriteLine("Вызов ToString для всех объектов:");
            foreach (object item in items)
            {
                Console.WriteLine(item);
            }

            Console.WriteLine();
            Console.WriteLine("Вызов виртуальных методов GetTitle, GetTotal и Print для документов:");
            foreach (object item in items)
            {
                Document? document = item as Document;
                if (document != null)
                {
                    Console.WriteLine("--- " + document.GetTitle() + ", сумма " + document.GetTotal().ToString("F2") + " руб. ---");
                    document.Print();
                    Console.WriteLine();
                }
            }

            Console.WriteLine("Проверка методов Object, переопределённых в классе Organization:");
            Organization sameShop = new Organization("ооо ромашка", "5401234567");
            Console.WriteLine("shop.Equals(sameShop): " + shop.Equals(sameShop));
            Console.WriteLine("shop.Equals(warehouse): " + shop.Equals(warehouse));
            Console.WriteLine("HashCode совпадает: " + (shop.GetHashCode() == sameShop.GetHashCode()));
            Console.WriteLine("Тип объекта: " + shop.GetType().Name);
        }
    }
}
