using System;

namespace Lab2
{
    // Класс "Вектор"
    public class Vector
    {
        private double[] _elements;

        // Размер вектора
        public int Length
        {
            get { return _elements.Length; }
        }

        // Конструктор по умолчанию
        public Vector()
        {
            _elements = new double[0];
        }

        // Конструктор: вектор заданного размера, заполненный нулями
        public Vector(int size)
        {
            if (size < 0)
            {
                throw new ArgumentException("Размер вектора не может быть отрицательным");
            }
            _elements = new double[size];
        }

        // Конструктор: вектор из массива чисел
        public Vector(double[] elements)
        {
            if (elements == null)
            {
                throw new ArgumentNullException(nameof(elements));
            }
            _elements = (double[])elements.Clone();
        }

        // Индексатор
        public double this[int index]
        {
            get
            {
                if (index < 0 || index >= _elements.Length)
                {
                    throw new IndexOutOfRangeException("Индекс вне границ вектора");
                }
                return _elements[index];
            }
            set
            {
                if (index < 0 || index >= _elements.Length)
                {
                    throw new IndexOutOfRangeException("Индекс вне границ вектора");
                }
                _elements[index] = value;
            }
        }

        // Длина (модуль) вектора
        public double GetNorm()
        {
            double sum = 0;
            for (int i = 0; i < _elements.Length; i++)
            {
                sum += _elements[i] * _elements[i];
            }
            return Math.Sqrt(sum);
        }

        // Сложение векторов
        public static Vector operator +(Vector a, Vector b)
        {
            if (a.Length != b.Length)
            {
                throw new ArgumentException("Складывать можно только векторы одинакового размера");
            }

            Vector result = new Vector(a.Length);
            for (int i = 0; i < a.Length; i++)
            {
                result[i] = a[i] + b[i];
            }
            return result;
        }

        // Сравнение векторов по длине (модулю)
        public static bool operator >(Vector a, Vector b)
        {
            return a.GetNorm() > b.GetNorm();
        }

        // Парная операция для >
        public static bool operator <(Vector a, Vector b)
        {
            return a.GetNorm() < b.GetNorm();
        }

        // Копирует элементы исходного вектора в текущий вектор
        public Vector CopyFrom(Vector source)
        {
            if (source is null)
            {
                throw new ArgumentNullException(nameof(source));
            }
            _elements = (double[])source._elements.Clone();
            return this;
        }

        // Сравнение векторов по содержимому
        public static bool operator ==(Vector? a, Vector? b)
        {
            return object.Equals(a, b);
        }

        public static bool operator !=(Vector? a, Vector? b)
        {
            return !(a == b);
        }

        // Проверка, пустой ли вектор: true, если в векторе нет элементов
        public static bool operator true(Vector v)
        {
            return v.Length == 0;
        }

        // Парная операция для true
        public static bool operator false(Vector v)
        {
            return v.Length != 0;
        }

        // Сравнение содержимого векторов
        public override bool Equals(object? obj)
        {
            Vector? other = obj as Vector;
            if (other is null)
            {
                return false;
            }
            if (Length != other.Length)
            {
                return false;
            }
            for (int i = 0; i < Length; i++)
            {
                if (!_elements[i].Equals(other._elements[i]))
                {
                    return false;
                }
            }
            return true;
        }

        public override int GetHashCode()
        {
            HashCode hash = new HashCode();
            for (int i = 0; i < _elements.Length; i++)
            {
                hash.Add(_elements[i]);
            }
            return hash.ToHashCode();
        }

        public override string ToString()
        {
            if (Length == 0)
            {
                return "Вектор: ( )";
            }

            string result = "Вектор: (";
            for (int i = 0; i < Length; i++)
            {
                result += _elements[i];
                if (i < Length - 1)
                {
                    result += "; ";
                }
            }
            return result + ")";
        }
    }
}
