using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System;
using System.Windows.Forms;

namespace AgeCalculatorApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // Метод для вычисления возраста (обычная форма)
        private void CalculateAge(int birthYear, int currentYear)
        {
            int age = currentYear - birthYear;
            string result = $"Возраст: {age} лет";

            // Добавляем результат в список
            listBoxResults.Items.Add($"Родился в {birthYear}, текущий {currentYear} -> {result}");
        }

        // Метод для вычисления возраста (сокращенная форма с использованием =>)
        private void CalculateAgeShort(int birthYear, int currentYear) =>
            listBoxResults.Items.Add($"Родился в {birthYear}, текущий {currentYear} -> Возраст: {currentYear - birthYear} лет");

        // Обработчик кнопки для расчета с фиксированными значениями
        private void btnCalculate_Click(object sender, EventArgs e)
        {
            // Очищаем предыдущие результаты
            listBoxResults.Items.Clear();

            // Добавляем заголовок
            listBoxResults.Items.Add("=== РЕЗУЛЬТАТЫ РАСЧЕТА ===");
            listBoxResults.Items.Add("");

            // Вызов метода обычным способом
            listBoxResults.Items.Add("--- Обычный вызов метода ---");
            CalculateAge(1990, 2024);
            CalculateAge(2005, 2024);

            listBoxResults.Items.Add(""); // Пустая строка для разделения

            // Вызов метода в сокращенной форме
            listBoxResults.Items.Add("--- Вызов в сокращенной форме (=>) ---");
            CalculateAgeShort(1990, 2024);
            CalculateAgeShort(2005, 2024);

            listBoxResults.Items.Add(""); // Пустая строка
            listBoxResults.Items.Add("=== РАСЧЕТ ЗАВЕРШЕН ===");
        }

        // Обработчик для расчета с пользовательскими значениями
        private void btnCustomCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                // Проверяем, что поля не пустые
                if (string.IsNullOrWhiteSpace(txtBirthYear.Text) ||
                    string.IsNullOrWhiteSpace(txtCurrentYear.Text))
                {
                    MessageBox.Show("Пожалуйста, заполните оба поля!",
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Парсим введенные значения
                int birthYear = int.Parse(txtBirthYear.Text);
                int currentYear = int.Parse(txtCurrentYear.Text);

                // Проверяем корректность данных
                if (birthYear > currentYear)
                {
                    MessageBox.Show("Год рождения не может быть больше текущего года!",
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (birthYear < 1900 || birthYear > 2024)
                {
                    MessageBox.Show("Пожалуйста, введите корректный год рождения (1900-2024)",
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Вычисляем возраст и выводим результат
                int age = currentYear - birthYear;
                lblResult.Text = $"Возраст: {age} лет";

                // Добавляем в историю
                listBoxResults.Items.Add($"Родился в {birthYear}, текущий {currentYear} -> Возраст: {age} лет");
            }
            catch (FormatException)
            {
                MessageBox.Show("Пожалуйста, введите корректные числовые значения!",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Произошла ошибка: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Обработчик для очистки полей
        private void btnClear_Click(object sender, EventArgs e)
        {
            txtBirthYear.Clear();
            txtCurrentYear.Clear();
            lblResult.Text = "Возраст: --";
            // Не очищаем историю, только если пользователь хочет
        }

        // Обработчик для очистки истории
        private void btnClearHistory_Click(object sender, EventArgs e)
        {
            listBoxResults.Items.Clear();
        }
    }
}