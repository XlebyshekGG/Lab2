using System;

namespace Lab2
{
    // Статический класс с методами расширения
    public static class Extensions
    {
        // Усечение строки с начала: убирает первые count символов
        public static string TruncateStart(this string str, int count)
        {
            if (count < 0)
            {
                throw new ArgumentException("Количество символов не может быть отрицательным");
            }
            if (count >= str.Length)
            {
                return "";
            }
            return str.Substring(count);
        }

        // Удаление положительных элементов из вектора (возвращает новый вектор)
        public static Vector RemovePositive(this Vector vector)
        {
            int count = 0;
            for (int i = 0; i < vector.Length; i++)
            {
                if (vector[i] <= 0)
                {
                    count++;
                }
            }

            Vector result = new Vector(count);
            int index = 0;
            for (int i = 0; i < vector.Length; i++)
            {
                if (vector[i] <= 0)
                {
                    result[index] = vector[i];
                    index++;
                }
            }
            return result;
        }
    }
}
