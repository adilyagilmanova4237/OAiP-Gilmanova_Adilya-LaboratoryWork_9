using System.Collections;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Microsoft.Win32;

namespace OAiP_9Laba_Gilmanova
{
    public partial class MainWindow : Window
    {
        private Context _context;

        public MainWindow()
        {
            InitializeComponent();

            BrushSizeSlider.Maximum = 150;
        }

        private void Btn_GenerateArray(object sender, RoutedEventArgs e)
        {
            int size;
            if (!int.TryParse(txtArraySize.Text, out size) || size <= 0)
            {
                size = 20;
                txtArraySize.Text = "20";
            }

            Random rand = new Random();
            int[] array = new int[size];
            for (int i = 0; i < size; i++)
            {
                array[i] = rand.Next(0, 1000);
            }

            Context.array = array;

            DisplayArray(array, -1, -1);
        }

        private void Btn_ArrayFile(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";

            if (openFileDialog.ShowDialog() == true)
            {
                try
                {
                    string content = File.ReadAllText(openFileDialog.FileName);

                    string[] parts = content.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);

                    int[] array = new int[parts.Length];
                    for (int i = 0; i < parts.Length; i++)
                    {
                        array[i] = int.Parse(parts[i].Trim());
                    }

                    Context.array = array;
                    DisplayArray(array, -1, -1);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка чтения файла: " + ex.Message, "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
        private void Btn_StartSorting(object sender, RoutedEventArgs e)
        {
            if (Context.array == null || Context.array.Length == 0)
            {
                MessageBox.Show("Сначала сгенерируйте или загрузите массив!",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            SortingData.Reset();

            if (rbExchangeSort.IsChecked == true)
            {
                _context = new Context(new BubbleSort());
            }
            else if (rbBitwiseSort.IsChecked == true)
            {
                _context = new Context(new RadixSort());
            }

            _context.ExecuteAlgorithm();

            DisplayArray(Context.array, -1, -1);

            txtComparison.Text = $"Количество сравнений: {SortingData.comparison}";
            txtPermutation.Text = $"Количество перестановок: {SortingData.permutation}";
            txtTime.Text = $"Время сортировки: {SortingData.time} сек";
        }

        private void Btn_ClearValues(object sender, RoutedEventArgs e)
        {
            rtbArray.Document.Blocks.Clear();
            txtComparison.Text = "Количество сравнений: 0";
            txtPermutation.Text = "Количество перестановок: 0";
            txtTime.Text = "Время сортировки: 0 сек";
            Context.array = null;
            SortingData.Reset();
        }

        private void Btn_SaveFile(object sender, RoutedEventArgs e)
        {
            if (Context.array == null || Context.array.Length == 0)
            {
                MessageBox.Show("Нет данных для сохранения!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Текстовые файлы (*.txt)|*.txt";

            if (saveFileDialog.ShowDialog() == true)
            {
                try
                {
                    using (StreamWriter writer = new StreamWriter(saveFileDialog.FileName))
                    {
                        writer.WriteLine(string.Join(", ", Context.array));

                        writer.WriteLine();
                        writer.WriteLine("Статистика сортировки:");
                        writer.WriteLine($"Количество сравнений: {SortingData.comparison}");
                        writer.WriteLine($"Количество перестановок: {SortingData.permutation}");
                        writer.WriteLine($"Время сортировки: {SortingData.time}");

                        writer.WriteLine();
                        writer.WriteLine("Лог операций:");
                        writer.Write(SortingData.content);
                    }

                    MessageBox.Show("Файл успешно сохранён!", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка сохранения: " + ex.Message, "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void DisplayArray(int[] array, int compareIndex1, int compareIndex2)
        {
            rtbArray.Document.Blocks.Clear();

            string displayText = "Массив: ";
            for (int i = 0; i < array.Length; i++)
            {
                if (i == compareIndex1 || i == compareIndex2)
                {
                    displayText += $"[{array[i]}] ";
                }
                else
                {
                    displayText += $"{array[i]} ";
                }
            }

            rtbArray.AppendText(displayText);
        }
        private void SortingAnalysis_Click(object sender, RoutedEventArgs e)
        {
            Анализ_производительности analysisWindow = new Анализ_производительности();
            analysisWindow.Owner = this;
            analysisWindow.ShowDialog();
        }
    }
}