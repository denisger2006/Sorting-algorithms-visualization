namespace Визуализация_алгоритмов_сортировки
{
    public partial class Form1 : Form
    {
        private List<SortedItem> items = new List<SortedItem>();
        private const int sleep = 50;

        public Form1()
        {
            InitializeComponent();

            SortingAlgs.OnSwapEvent = HandleSwap;
            SortingAlgs.OnCompareEvent = HandleCompare;
            SortingAlgs.OnSetEvent = HandleSet;
        }

        private void FillButton_Click(object sender, EventArgs e)
        {
            if (int.TryParse(FillTextBox.Text, out int value))
            {
                if (value <= 100 && value > 0)
                {
                    var rnd = new Random();
                    for (int i = 0; i < value; i++)
                    {
                        var item = new SortedItem(rnd.Next(101), items.Count);
                        items.Add(item);
                    }
                }

                else
                {
                    MessageBox.Show("Размер сортируемого массива должен быть меньше или равен 100!",
                    "ПРЕДУПРЕЖДЕНИЕ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                    return;
                }

            }

            RefreshItems();

            FillTextBox.Text = "";
        }

        private void DrawItems(List<SortedItem> items)
        {
            panel3.Controls.Clear();
            panel3.Refresh();

            foreach (var item in items)
            {
                panel3.Controls.Add(item.ProgressBar);
                panel3.Controls.Add(item.Label);
            }

            panel3.Refresh();
        }

        private void RefreshItems()
        {
            foreach (var item in items)
            {
                item.Refresh();
            }

            DrawItems(items);
        }

        // Блокируем или разблокируем кнопки во время работы алгоритма
        private void ToggleButtons(bool enabled)
        {
            FillButton.Enabled = enabled;

            foreach (Control control in this.Controls)
            {
                if (control is Button btn && btn.Name.Contains("Sort"))
                {
                    btn.Enabled = enabled;
                }
            }
        }

        // Метод для анимации сравнения (красный/зеленый)
        private void HandleCompare(int index1, int index2)
        {
            // Безопасный вызов из фонового потока
            if (this.InvokeRequired)
            {
                this.Invoke(new Action(() => HandleCompare(index1, index2)));
                return;
            }

            items[index1].SetColor(Color.Red);
            items[index2].SetColor(Color.Green);
            panel3.Refresh();

            Thread.Sleep(sleep);

            items[index1].SetColor(Color.Blue);
            items[index2].SetColor(Color.Blue);
            panel3.Refresh();
        }

        // Метод для анимации обмена (голубой/коричневый и смена позиций)
        private void HandleSwap(int index1, int index2)
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action(() => HandleSwap(index1, index2)));
                return;
            }

            var item1 = items[index1];
            var item2 = items[index2];

            item1.SetColor(Color.Aqua);
            item2.SetColor(Color.Brown);
            panel3.Refresh();

            Thread.Sleep(sleep);

            var tempNum = item1.Number;
            item1.SetPosition(item2.Number);
            item2.SetPosition(tempNum);

            items[index1] = item2;
            items[index2] = item1;

            panel3.Refresh();

            Thread.Sleep(sleep);

            item1.SetColor(Color.Blue);
            item2.SetColor(Color.Blue);
            panel3.Refresh();
        }

        private void HandleSet(int index, int newValue)
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action(() => HandleSet(index, newValue)));
                return;
            }

            // Подсвечиваем элемент, который меняется
            items[index].SetColor(Color.OrangeRed);
            panel3.Refresh();
            Thread.Sleep(sleep);

            var oldItem = items[index];
            var newItem = new SortedItem(newValue, index);

            panel3.Controls.Remove(oldItem.ProgressBar);
            panel3.Controls.Remove(oldItem.Label);
            panel3.Controls.Add(newItem.ProgressBar);
            panel3.Controls.Add(newItem.Label);

            items[index] = newItem;

            panel3.Refresh();
            Thread.Sleep(sleep);

            newItem.SetColor(Color.Blue);
            panel3.Refresh();
        }

        private async void RunSortVisualizer(Action<int[]> sortingAlgorithm)
        {
            int[] arrayToSort = items.Select(x => x.Value).ToArray();

            ToggleButtons(false);

            await Task.Run(() =>
            {
                sortingAlgorithm(arrayToSort);
            });

            foreach (var item in items) item.SetColor(Color.Blue);
            panel3.Refresh();
            ToggleButtons(true);
        }

        private void BubbleSortBtn_Click(object sender, EventArgs e) => RunSortVisualizer(SortingAlgs.BubbleSort);

        private void CocktailSortBtn_Click(object sender, EventArgs e) => RunSortVisualizer(SortingAlgs.CocktailSort);

        private void InsertSortBtn_Click(object sender, EventArgs e) => RunSortVisualizer(SortingAlgs.InsertionSort);

        private void ShellSortBtn_Click(object sender, EventArgs e) => RunSortVisualizer(SortingAlgs.ShellSort);

        private void SelectionSortBtn_Click(object sender, EventArgs e) => RunSortVisualizer(SortingAlgs.SelectionSort);

        private void HeapSortBtn_Click(object sender, EventArgs e) => RunSortVisualizer(SortingAlgs.HeapSort);

        private void GnomeSortBtn_Click(object sender, EventArgs e) => RunSortVisualizer(SortingAlgs.GnomeSort);

        private void TreeSortBtn_Click(object sender, EventArgs e) => RunSortVisualizer(SortingAlgs.TreeSort);

        private void RadixSortBtn_Click(object sender, EventArgs e) => RunSortVisualizer(SortingAlgs.RadixSort);

        private void MergeSortBtn_Click(object sender, EventArgs e) => RunSortVisualizer(SortingAlgs.MergeSort);

        private void QuickSortBtn_Click(object sender, EventArgs e) => RunSortVisualizer(SortingAlgs.QuickSort);

        private void ClearButton_Click(object sender, EventArgs e)
        {
            if (items.Count == 0)
            {
                MessageBox.Show("Массив уже был очищен!",
                    "ПРЕДУПРЕЖДЕНИЕ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            items.Clear();
            DrawItems(items);
        }
    }
}