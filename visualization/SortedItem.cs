using System;
using System.Drawing;
using System.Windows.Forms;

namespace Визуализация_алгоритмов_сортировки
{
    class SortedItem : IComparable
    {
        private const int BAR_HEIGHT = 350;  // Высота столбца
        private const int BAR_WIDTH = 13;    // Ширина столбца
        private const int X_STEP = 19;       // Расстояние между элементами
        private const int Y_TOP_OFFSET = 3;  // Отступ сверху
        private const int LABEL_GAP = 5;     // Расстояние от столбика до текста

        public VerticalProgressBar ProgressBar { get; private set; }
        public Label Label { get; private set; }
        public int Value { get; private set; }
        public int Number { get; private set; }
        public int StartNumber { get; private set; }

        public SortedItem(int value, int number)
        {
            Value = value;
            Number = number;
            StartNumber = number;
            ProgressBar = new VerticalProgressBar();
            Label = new Label();

            InitializeControls();
        }

        private void InitializeControls()
        {
            int x = Number * X_STEP;

            // Настройка ProgressBar
            ProgressBar.BorderStyle = BorderStyles.Classic;
            ProgressBar.Color = Color.Blue;
            ProgressBar.Location = new Point(x, Y_TOP_OFFSET);
            ProgressBar.Maximum = 100;
            ProgressBar.Minimum = 0;
            ProgressBar.Name = "ProgressBar" + Number;
            ProgressBar.Size = new Size(BAR_WIDTH, BAR_HEIGHT);
            ProgressBar.Step = 1;
            ProgressBar.Style = Styles.Solid;
            ProgressBar.TabIndex = Number;
            ProgressBar.Value = Value;

            // Настройка Label
            Label.AutoSize = true;
            Label.Font = new Font("Arial", 7);
            Label.Location = new Point(x, Y_TOP_OFFSET + BAR_HEIGHT + LABEL_GAP);
            Label.Name = "label" + Number;
            Label.Size = new Size(19, 13);
            Label.TabIndex = Number;
            Label.Text = Value.ToString();
        }

        public void SetPosition(int number)
        {
            Number = number;
            int x = Number * X_STEP;

            ProgressBar.Location = new Point(x, Y_TOP_OFFSET);
            ProgressBar.Name = "ProgressBar" + Number;

            Label.Location = new Point(x, Y_TOP_OFFSET + BAR_HEIGHT + LABEL_GAP);
            Label.Name = "label" + Number;
        }

        public void Refresh()
        {
            SetPosition(StartNumber);
        }

        public void SetColor(Color color)
        {
            ProgressBar.Color = color;
        }

        public int CompareTo(object obj)
        {
            if (obj is SortedItem item)
            {
                return Value.CompareTo(item.Value);
            }
            else
            {
                throw new ArgumentException($"obj is not {nameof(SortedItem)}", nameof(obj));
            }
        }

        public override string ToString()
        {
            return Value.ToString();
        }

        public override int GetHashCode()
        {
            return Value;
        }
    }
}