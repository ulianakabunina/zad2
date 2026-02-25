using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace zad2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Чтение размера массива
            int n;
            if (!int.TryParse(textBoxN.Text, out n) || n <= 0)
            {
                MessageBox.Show("Введите корректное положительное число N!");
                return;
            }

            int[] arr = new int[n];
            Random rnd = new Random();

            // Заполнение массива случайными числами 1-100
            for (int i = 0; i < n; i++)
            {
                arr[i] = rnd.Next(1, 101);
            }

            // Поиск min и max и их индексов
            int min = arr[0], max = arr[0];
            int minIndex = 0, maxIndex = 0;

            for (int i = 1; i < n; i++)
            {
                if (arr[i] < min)
                {
                    min = arr[i];
                    minIndex = i;
                }
                if (arr[i] > max)
                {
                    max = arr[i];
                    maxIndex = i;
                }
            }

            labelResult.Text =
                "Массив:\n" + string.Join(", ", arr) +
                $"\n\nМинимум: {min} (индекс {minIndex})" +
                $"\nМаксимум: {max} (индекс {maxIndex})";
        }
    }
}
