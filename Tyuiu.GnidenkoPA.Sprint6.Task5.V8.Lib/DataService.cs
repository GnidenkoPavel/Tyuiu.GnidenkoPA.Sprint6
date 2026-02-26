using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.GnidenkoPA.Sprint6.Task5.V8.Lib
{
    public class DataService : ISprint6Task5V8
    {
        public double[] LoadFromDataFile(string path)
        {
            if (!File.Exists(path))
                throw new FileNotFoundException($"Файл {path} не найден.");

            List<double> allNumbers = new List<double>();
            string[] lines = File.ReadAllLines(path, Encoding.UTF8);
            foreach (string line in lines)
            {
                string trimmed = line.Trim();
                if (string.IsNullOrEmpty(trimmed)) continue;

                // Заменяем запятую на точку и используем инвариантную культуру
                string normalized = trimmed.Replace(',', '.');
                if (double.TryParse(normalized,
                                    System.Globalization.NumberStyles.Any,
                                    System.Globalization.CultureInfo.InvariantCulture,
                                    out double value))
                {
                    allNumbers.Add(value);
                }
            }

            // Фильтруем только отрицательные числа
            List<double> negativeNumbers = new List<double>();
            foreach (double num in allNumbers)
            {
                if (num < 0) negativeNumbers.Add(num);
            }
            return negativeNumbers.ToArray();
        }
    }
}