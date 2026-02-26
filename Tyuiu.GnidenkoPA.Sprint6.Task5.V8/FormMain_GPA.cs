using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using Tyuiu.GnidenkoPA.Sprint6.Task5.V8.Lib;

namespace Tyuiu.GnidenkoPA.Sprint6.Task5.V8
{
    public partial class FormMain_GPA : Form
    {
        private DataService ds = new DataService();
        private double[] allNumbers;
        private double[] negativeNumbers;

        public FormMain_GPA()
        {
            InitializeComponent();
        }

        // Загрузка файла
        private void toolStripButtonLoad_GPA_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Title = "Выберите файл с данными",
                Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*",
                FileName = "InPutFileTask5V8.txt"
            };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string filePath = openFileDialog.FileName;
                    allNumbers = ds.LoadFromDataFile(filePath);
                    ShowNumbersInGrid(allNumbers, dataGridViewAll_GPA);

                    // Автоматически отбираем отрицательные и показываем во втором гриде
                    UpdateNegativeGrid();

                    chart_GPA.Series.Clear();
                    statusLabel_GPA.Text = $"Загружено чисел: {allNumbers.Length}";
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Обновление второго грида отрицательными числами
        private void UpdateNegativeGrid()
        {
            if (allNumbers == null || allNumbers.Length == 0)
            {
                dataGridViewNegative_GPA.DataSource = null;
                negativeNumbers = null;
                return;
            }

            var negList = new List<double>();
            foreach (var num in allNumbers)
                if (num < 0) negList.Add(num);
            negativeNumbers = negList.ToArray();

            ShowNumbersInGrid(negativeNumbers, dataGridViewNegative_GPA);
        }

        // Отображение чисел в DataGridView с округлением до 3 знаков
        private void ShowNumbersInGrid(double[] numbers, DataGridView grid)
        {
            var table = new System.Data.DataTable();
            table.Columns.Add("Индекс", typeof(int));
            table.Columns.Add("Значение", typeof(string));
            for (int i = 0; i < numbers.Length; i++)
            {
                table.Rows.Add(i, numbers[i].ToString("F3"));
            }
            grid.DataSource = table;
            grid.Columns[0].Width = 60;
            grid.Columns[1].Width = 100;
            foreach (DataGridViewColumn col in grid.Columns)
                col.SortMode = DataGridViewColumnSortMode.NotSortable;
        }

        // Кнопка "Отрицательные" (теперь просто обновляет, если нужно)
        private void toolStripButtonNegative_GPA_Click(object sender, EventArgs e)
        {
            UpdateNegativeGrid();
            statusLabel_GPA.Text = $"Отрицательных чисел: {negativeNumbers?.Length ?? 0}";
        }

        // Построение диаграммы по отрицательным числам
        private void toolStripButtonChart_GPA_Click(object sender, EventArgs e)
        {
            if (negativeNumbers == null || negativeNumbers.Length == 0)
            {
                MessageBox.Show("Нет отрицательных чисел для построения графика.", "Предупреждение",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            chart_GPA.Series.Clear();
            var series = new Series("Отрицательные числа")
            {
                ChartType = SeriesChartType.Column,
                IsValueShownAsLabel = true,
                LabelFormat = "F3"
            };
            chart_GPA.Series.Add(series);

            for (int i = 0; i < negativeNumbers.Length; i++)
                series.Points.AddXY(i, negativeNumbers[i]);

            chart_GPA.ChartAreas[0].AxisX.Title = "Индекс";
            chart_GPA.ChartAreas[0].AxisY.Title = "Значение";
            chart_GPA.ChartAreas[0].RecalculateAxesScale();
        }

        // Выход
        private void exitToolStripMenuItem_GPA_Click(object sender, EventArgs e) => Close();

        // О программе
        private void aboutToolStripMenuItem_GPA_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Разработчик: Гниденко П.А.\nВариант 8", "О программе",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}