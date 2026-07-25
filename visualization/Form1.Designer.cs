namespace Визуализация_алгоритмов_сортировки
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            panel2 = new Panel();
            ClearButton = new Button();
            label3 = new Label();
            FillButton = new Button();
            FillTextBox = new TextBox();
            panel3 = new Panel();
            BubbleSortBtn = new Button();
            CocktailSortBtn = new Button();
            InsertSortBtn = new Button();
            ShellSortBtn = new Button();
            SelectionSortBtn = new Button();
            HeapSortBtn = new Button();
            GnomeSortBtn = new Button();
            TreeSortBtn = new Button();
            RadixSortBtn = new Button();
            MergeSortBtn = new Button();
            QuickSortBtn = new Button();
            groupBox1 = new GroupBox();
            groupBox2 = new GroupBox();
            panel2.SuspendLayout();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // panel2
            // 
            panel2.Controls.Add(ClearButton);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(FillButton);
            panel2.Controls.Add(FillTextBox);
            panel2.Location = new Point(37, 19);
            panel2.Margin = new Padding(4, 5, 4, 5);
            panel2.Name = "panel2";
            panel2.Size = new Size(286, 159);
            panel2.TabIndex = 3;
            // 
            // ClearButton
            // 
            ClearButton.Location = new Point(16, 111);
            ClearButton.Name = "ClearButton";
            ClearButton.Size = new Size(247, 35);
            ClearButton.TabIndex = 20;
            ClearButton.Text = "Очистить";
            ClearButton.UseVisualStyleBackColor = true;
            ClearButton.Click += ClearButton_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(16, 30);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(122, 20);
            label3.TabIndex = 2;
            label3.Text = "Размер массива";
            // 
            // FillButton
            // 
            FillButton.Location = new Point(152, 55);
            FillButton.Margin = new Padding(4, 5, 4, 5);
            FillButton.Name = "FillButton";
            FillButton.Size = new Size(111, 35);
            FillButton.TabIndex = 1;
            FillButton.Text = "Заполнить";
            FillButton.UseVisualStyleBackColor = true;
            FillButton.Click += FillButton_Click;
            // 
            // FillTextBox
            // 
            FillTextBox.Location = new Point(16, 55);
            FillTextBox.Margin = new Padding(4, 5, 4, 5);
            FillTextBox.Multiline = true;
            FillTextBox.Name = "FillTextBox";
            FillTextBox.Size = new Size(117, 35);
            FillTextBox.TabIndex = 0;
            // 
            // panel3
            // 
            panel3.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel3.BorderStyle = BorderStyle.FixedSingle;
            panel3.Location = new Point(-1, 0);
            panel3.Margin = new Padding(4, 5, 4, 5);
            panel3.Name = "panel3";
            panel3.Size = new Size(1608, 392);
            panel3.TabIndex = 4;
            // 
            // BubbleSortBtn
            // 
            BubbleSortBtn.Location = new Point(67, 74);
            BubbleSortBtn.Margin = new Padding(4, 5, 4, 5);
            BubbleSortBtn.Name = "BubbleSortBtn";
            BubbleSortBtn.Size = new Size(195, 35);
            BubbleSortBtn.TabIndex = 5;
            BubbleSortBtn.Text = "BubbleSort";
            BubbleSortBtn.UseVisualStyleBackColor = true;
            BubbleSortBtn.Click += BubbleSortBtn_Click;
            // 
            // CocktailSortBtn
            // 
            CocktailSortBtn.Location = new Point(283, 73);
            CocktailSortBtn.Margin = new Padding(4, 5, 4, 5);
            CocktailSortBtn.Name = "CocktailSortBtn";
            CocktailSortBtn.Size = new Size(195, 35);
            CocktailSortBtn.TabIndex = 9;
            CocktailSortBtn.Text = "CocktailSort";
            CocktailSortBtn.UseVisualStyleBackColor = true;
            CocktailSortBtn.Click += CocktailSortBtn_Click;
            // 
            // InsertSortBtn
            // 
            InsertSortBtn.Location = new Point(498, 73);
            InsertSortBtn.Margin = new Padding(4, 5, 4, 5);
            InsertSortBtn.Name = "InsertSortBtn";
            InsertSortBtn.Size = new Size(195, 35);
            InsertSortBtn.TabIndex = 10;
            InsertSortBtn.Text = "InsertionSort";
            InsertSortBtn.UseVisualStyleBackColor = true;
            InsertSortBtn.Click += InsertSortBtn_Click;
            // 
            // ShellSortBtn
            // 
            ShellSortBtn.Location = new Point(717, 74);
            ShellSortBtn.Margin = new Padding(4, 5, 4, 5);
            ShellSortBtn.Name = "ShellSortBtn";
            ShellSortBtn.Size = new Size(195, 35);
            ShellSortBtn.TabIndex = 11;
            ShellSortBtn.Text = "ShellSort";
            ShellSortBtn.UseVisualStyleBackColor = true;
            ShellSortBtn.Click += ShellSortBtn_Click;
            // 
            // SelectionSortBtn
            // 
            SelectionSortBtn.Location = new Point(932, 74);
            SelectionSortBtn.Margin = new Padding(4, 5, 4, 5);
            SelectionSortBtn.Name = "SelectionSortBtn";
            SelectionSortBtn.Size = new Size(195, 35);
            SelectionSortBtn.TabIndex = 12;
            SelectionSortBtn.Text = "SelectionSort";
            SelectionSortBtn.UseVisualStyleBackColor = true;
            SelectionSortBtn.Click += SelectionSortBtn_Click;
            // 
            // HeapSortBtn
            // 
            HeapSortBtn.Location = new Point(67, 129);
            HeapSortBtn.Margin = new Padding(4, 5, 4, 5);
            HeapSortBtn.Name = "HeapSortBtn";
            HeapSortBtn.Size = new Size(195, 35);
            HeapSortBtn.TabIndex = 13;
            HeapSortBtn.Text = "HeapSort";
            HeapSortBtn.UseVisualStyleBackColor = true;
            HeapSortBtn.Click += HeapSortBtn_Click;
            // 
            // GnomeSortBtn
            // 
            GnomeSortBtn.Location = new Point(283, 129);
            GnomeSortBtn.Margin = new Padding(4, 5, 4, 5);
            GnomeSortBtn.Name = "GnomeSortBtn";
            GnomeSortBtn.Size = new Size(195, 35);
            GnomeSortBtn.TabIndex = 14;
            GnomeSortBtn.Text = "GnomeSort";
            GnomeSortBtn.UseVisualStyleBackColor = true;
            GnomeSortBtn.Click += GnomeSortBtn_Click;
            // 
            // TreeSortBtn
            // 
            TreeSortBtn.Location = new Point(498, 129);
            TreeSortBtn.Margin = new Padding(4, 5, 4, 5);
            TreeSortBtn.Name = "TreeSortBtn";
            TreeSortBtn.Size = new Size(195, 35);
            TreeSortBtn.TabIndex = 15;
            TreeSortBtn.Text = "TreeSort";
            TreeSortBtn.UseVisualStyleBackColor = true;
            TreeSortBtn.Click += TreeSortBtn_Click;
            // 
            // RadixSortBtn
            // 
            RadixSortBtn.Location = new Point(717, 129);
            RadixSortBtn.Margin = new Padding(4, 5, 4, 5);
            RadixSortBtn.Name = "RadixSortBtn";
            RadixSortBtn.Size = new Size(195, 35);
            RadixSortBtn.TabIndex = 16;
            RadixSortBtn.Text = "RadixSort";
            RadixSortBtn.UseVisualStyleBackColor = true;
            RadixSortBtn.Click += RadixSortBtn_Click;
            // 
            // MergeSortBtn
            // 
            MergeSortBtn.Location = new Point(932, 129);
            MergeSortBtn.Margin = new Padding(4, 5, 4, 5);
            MergeSortBtn.Name = "MergeSortBtn";
            MergeSortBtn.Size = new Size(195, 35);
            MergeSortBtn.TabIndex = 18;
            MergeSortBtn.Text = "MergeSort";
            MergeSortBtn.UseVisualStyleBackColor = true;
            MergeSortBtn.Click += MergeSortBtn_Click;
            // 
            // QuickSortBtn
            // 
            QuickSortBtn.Location = new Point(67, 185);
            QuickSortBtn.Margin = new Padding(4, 5, 4, 5);
            QuickSortBtn.Name = "QuickSortBtn";
            QuickSortBtn.Size = new Size(195, 35);
            QuickSortBtn.TabIndex = 19;
            QuickSortBtn.Text = "QuickSort";
            QuickSortBtn.UseVisualStyleBackColor = true;
            QuickSortBtn.Click += QuickSortBtn_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(panel2);
            groupBox1.Location = new Point(22, 422);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(375, 239);
            groupBox1.TabIndex = 20;
            groupBox1.TabStop = false;
            groupBox1.Text = "Ввод размер для генерации массива";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(BubbleSortBtn);
            groupBox2.Controls.Add(QuickSortBtn);
            groupBox2.Controls.Add(CocktailSortBtn);
            groupBox2.Controls.Add(MergeSortBtn);
            groupBox2.Controls.Add(InsertSortBtn);
            groupBox2.Controls.Add(RadixSortBtn);
            groupBox2.Controls.Add(ShellSortBtn);
            groupBox2.Controls.Add(TreeSortBtn);
            groupBox2.Controls.Add(SelectionSortBtn);
            groupBox2.Controls.Add(GnomeSortBtn);
            groupBox2.Controls.Add(HeapSortBtn);
            groupBox2.Location = new Point(403, 422);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(1166, 239);
            groupBox2.TabIndex = 21;
            groupBox2.TabStop = false;
            groupBox2.Text = "Кнопки для вызова сортировок";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1607, 674);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(panel3);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            Margin = new Padding(4, 5, 4, 5);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Визуализация работы алгоримтов сортировки";
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button FillButton;
        private System.Windows.Forms.TextBox FillTextBox;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Button BubbleSortBtn;
        private System.Windows.Forms.Button CocktailSortBtn;
        private System.Windows.Forms.Button InsertSortBtn;
        private System.Windows.Forms.Button ShellSortBtn;
        private System.Windows.Forms.Button SelectionSortBtn;
        private System.Windows.Forms.Button HeapSortBtn;
        private System.Windows.Forms.Button GnomeSortBtn;
        private System.Windows.Forms.Button TreeSortBtn;
        private System.Windows.Forms.Button RadixSortBtn;
        private System.Windows.Forms.Button MergeSortBtn;
        private System.Windows.Forms.Button QuickSortBtn;
        private Button ClearButton;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
    }
}