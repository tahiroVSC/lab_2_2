using System;
using System.Windows;

namespace WpfExample
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Calc_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int N = Convert.ToInt32(TxtN.Text);
                int K = Convert.ToInt32(TxtK.Text);
                double x = Convert.ToDouble(TxtX.Text);

                if (N <= 0 || K <= 0)
                {
                    MessageBox.Show("N и K должны быть положительными целыми числами.",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                double Z = 0;

                // Двойная сумма: i от 1 до N, j от 1 до K
                for (int i = 1; i <= N; i++)
                {
                    for (int j = 1; j <= K; j++)
                    {
                        // (cos(x^j) + j) / (i * j)
                        double numerator = Math.Cos(Math.Pow(x, j)) + j;
                        double denominator = i * j;
                        Z += numerator / denominator;
                    }
                }

                TxtResult.Text = "Z = " + Z.ToString("F4");
                this.Title = "Ответ: " + Z.ToString("F4");
            }
            catch (FormatException)
            {
                MessageBox.Show("Проверьте ввод: N и K — целые числа, x — дробное (например 1,5).",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            catch (OverflowException)
            {
                MessageBox.Show("Слишком большое число x — переполнение.",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}