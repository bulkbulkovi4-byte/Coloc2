namespace Film_Catalogue
{
    partial class FormMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            фильтрыToolStripMenuItem = new ToolStripMenuItem();
            всеToolStripMenuItem = new ToolStripMenuItem();
            боевикToolStripMenuItem = new ToolStripMenuItem();
            комедияToolStripMenuItem = new ToolStripMenuItem();
            драмаToolStripMenuItem = new ToolStripMenuItem();
            фантастикаToolStripMenuItem = new ToolStripMenuItem();
            справкаToolStripMenuItem = new ToolStripMenuItem();
            labelTitle = new Label();
            textBoxTitle = new TextBox();
            labelYear = new Label();
            textBoxYear = new TextBox();
            textBoxRate = new TextBox();
            labelRate = new Label();
            buttonAdd = new Button();
            labelGenre = new Label();
            comboBoxGenre = new ComboBox();
            groupBoxFiltr = new GroupBox();
            radioButtonSciFi = new RadioButton();
            radioButtonDrama = new RadioButton();
            radioButtonComedy = new RadioButton();
            radioButtonAction = new RadioButton();
            radioButtonAll = new RadioButton();
            buttonSort = new Button();
            listBoxMovies = new ListBox();
            buttonDelete = new Button();
            labelStats = new Label();
            menuStrip1.SuspendLayout();
            groupBoxFiltr.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { фильтрыToolStripMenuItem, справкаToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(644, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // фильтрыToolStripMenuItem
            // 
            фильтрыToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { всеToolStripMenuItem, боевикToolStripMenuItem, комедияToolStripMenuItem, драмаToolStripMenuItem, фантастикаToolStripMenuItem });
            фильтрыToolStripMenuItem.Name = "фильтрыToolStripMenuItem";
            фильтрыToolStripMenuItem.Size = new Size(69, 20);
            фильтрыToolStripMenuItem.Text = "Фильтры";
            // 
            // всеToolStripMenuItem
            // 
            всеToolStripMenuItem.Name = "всеToolStripMenuItem";
            всеToolStripMenuItem.Size = new Size(137, 22);
            всеToolStripMenuItem.Text = "Все";
            // 
            // боевикToolStripMenuItem
            // 
            боевикToolStripMenuItem.Name = "боевикToolStripMenuItem";
            боевикToolStripMenuItem.Size = new Size(137, 22);
            боевикToolStripMenuItem.Text = "Боевик";
            // 
            // комедияToolStripMenuItem
            // 
            комедияToolStripMenuItem.Name = "комедияToolStripMenuItem";
            комедияToolStripMenuItem.Size = new Size(137, 22);
            комедияToolStripMenuItem.Text = "Комедия";
            // 
            // драмаToolStripMenuItem
            // 
            драмаToolStripMenuItem.Name = "драмаToolStripMenuItem";
            драмаToolStripMenuItem.Size = new Size(137, 22);
            драмаToolStripMenuItem.Text = "Драма";
            // 
            // фантастикаToolStripMenuItem
            // 
            фантастикаToolStripMenuItem.Name = "фантастикаToolStripMenuItem";
            фантастикаToolStripMenuItem.Size = new Size(137, 22);
            фантастикаToolStripMenuItem.Text = "Фантастика";
            // 
            // справкаToolStripMenuItem
            // 
            справкаToolStripMenuItem.Name = "справкаToolStripMenuItem";
            справкаToolStripMenuItem.Size = new Size(65, 20);
            справкаToolStripMenuItem.Text = "Справка";
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Location = new Point(13, 36);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(106, 15);
            labelTitle.TabIndex = 1;
            labelTitle.Text = "Название фильма";
            // 
            // textBoxTitle
            // 
            textBoxTitle.Location = new Point(13, 54);
            textBoxTitle.Name = "textBoxTitle";
            textBoxTitle.Size = new Size(131, 23);
            textBoxTitle.TabIndex = 2;
            // 
            // labelYear
            // 
            labelYear.AutoSize = true;
            labelYear.Location = new Point(204, 36);
            labelYear.Name = "labelYear";
            labelYear.Size = new Size(26, 15);
            labelYear.TabIndex = 3;
            labelYear.Text = "Год";
            // 
            // textBoxYear
            // 
            textBoxYear.Location = new Point(204, 54);
            textBoxYear.Name = "textBoxYear";
            textBoxYear.Size = new Size(100, 23);
            textBoxYear.TabIndex = 4;
            // 
            // textBoxRate
            // 
            textBoxRate.Location = new Point(365, 54);
            textBoxRate.Name = "textBoxRate";
            textBoxRate.Size = new Size(100, 23);
            textBoxRate.TabIndex = 5;
            // 
            // labelRate
            // 
            labelRate.AutoSize = true;
            labelRate.Location = new Point(365, 36);
            labelRate.Name = "labelRate";
            labelRate.Size = new Size(51, 15);
            labelRate.TabIndex = 6;
            labelRate.Text = "Рейтинг";
            // 
            // buttonAdd
            // 
            buttonAdd.Location = new Point(517, 54);
            buttonAdd.Name = "buttonAdd";
            buttonAdd.Size = new Size(75, 23);
            buttonAdd.TabIndex = 7;
            buttonAdd.Text = "Добавить";
            buttonAdd.UseVisualStyleBackColor = true;
            buttonAdd.Click += buttonAdd_Click;
            // 
            // labelGenre
            // 
            labelGenre.AutoSize = true;
            labelGenre.Location = new Point(31, 90);
            labelGenre.Name = "labelGenre";
            labelGenre.Size = new Size(38, 15);
            labelGenre.TabIndex = 8;
            labelGenre.Text = "Жанр";
            // 
            // comboBoxGenre
            // 
            comboBoxGenre.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxGenre.FormattingEnabled = true;
            comboBoxGenre.Items.AddRange(new object[] { "Боевик", "Комедия", "Драма", "Фантастика" });
            comboBoxGenre.Location = new Point(23, 108);
            comboBoxGenre.Name = "comboBoxGenre";
            comboBoxGenre.Size = new Size(121, 23);
            comboBoxGenre.TabIndex = 9;
            // 
            // groupBoxFiltr
            // 
            groupBoxFiltr.Controls.Add(radioButtonSciFi);
            groupBoxFiltr.Controls.Add(radioButtonDrama);
            groupBoxFiltr.Controls.Add(radioButtonComedy);
            groupBoxFiltr.Controls.Add(radioButtonAction);
            groupBoxFiltr.Controls.Add(radioButtonAll);
            groupBoxFiltr.Location = new Point(242, 90);
            groupBoxFiltr.Name = "groupBoxFiltr";
            groupBoxFiltr.Size = new Size(350, 56);
            groupBoxFiltr.TabIndex = 10;
            groupBoxFiltr.TabStop = false;
            groupBoxFiltr.Text = "Фильтр";
            // 
            // radioButtonSciFi
            // 
            radioButtonSciFi.AutoSize = true;
            radioButtonSciFi.Location = new Point(250, 22);
            radioButtonSciFi.Name = "radioButtonSciFi";
            radioButtonSciFi.Size = new Size(88, 19);
            radioButtonSciFi.TabIndex = 4;
            radioButtonSciFi.TabStop = true;
            radioButtonSciFi.Text = "Фантастика";
            radioButtonSciFi.UseVisualStyleBackColor = true;
            // 
            // radioButtonDrama
            // 
            radioButtonDrama.AutoSize = true;
            radioButtonDrama.Location = new Point(193, 22);
            radioButtonDrama.Name = "radioButtonDrama";
            radioButtonDrama.Size = new Size(61, 19);
            radioButtonDrama.TabIndex = 3;
            radioButtonDrama.TabStop = true;
            radioButtonDrama.Text = "Драма";
            radioButtonDrama.UseVisualStyleBackColor = true;
            // 
            // radioButtonComedy
            // 
            radioButtonComedy.AutoSize = true;
            radioButtonComedy.Location = new Point(123, 22);
            radioButtonComedy.Name = "radioButtonComedy";
            radioButtonComedy.Size = new Size(73, 19);
            radioButtonComedy.TabIndex = 2;
            radioButtonComedy.TabStop = true;
            radioButtonComedy.Text = "Комедия";
            radioButtonComedy.UseVisualStyleBackColor = true;
            // 
            // radioButtonAction
            // 
            radioButtonAction.AutoSize = true;
            radioButtonAction.Location = new Point(56, 22);
            radioButtonAction.Name = "radioButtonAction";
            radioButtonAction.Size = new Size(64, 19);
            radioButtonAction.TabIndex = 1;
            radioButtonAction.TabStop = true;
            radioButtonAction.Text = "Боевик";
            radioButtonAction.UseVisualStyleBackColor = true;
            // 
            // radioButtonAll
            // 
            radioButtonAll.AutoSize = true;
            radioButtonAll.Location = new Point(6, 22);
            radioButtonAll.Name = "radioButtonAll";
            radioButtonAll.Size = new Size(44, 19);
            radioButtonAll.TabIndex = 0;
            radioButtonAll.TabStop = true;
            radioButtonAll.Text = "Все";
            radioButtonAll.UseVisualStyleBackColor = true;
            // 
            // buttonSort
            // 
            buttonSort.Location = new Point(23, 161);
            buttonSort.Name = "buttonSort";
            buttonSort.Size = new Size(256, 23);
            buttonSort.TabIndex = 11;
            buttonSort.Text = "Соритровать по рейтингу";
            buttonSort.UseVisualStyleBackColor = true;
            buttonSort.Click += buttonSort_Click;
            // 
            // listBoxMovies
            // 
            listBoxMovies.FormattingEnabled = true;
            listBoxMovies.Location = new Point(31, 217);
            listBoxMovies.Name = "listBoxMovies";
            listBoxMovies.Size = new Size(364, 169);
            listBoxMovies.TabIndex = 12;
            // 
            // buttonDelete
            // 
            buttonDelete.Location = new Point(421, 217);
            buttonDelete.Name = "buttonDelete";
            buttonDelete.Size = new Size(75, 23);
            buttonDelete.TabIndex = 13;
            buttonDelete.Text = "Удалить";
            buttonDelete.UseVisualStyleBackColor = true;
            // 
            // labelStats
            // 
            labelStats.AutoSize = true;
            labelStats.Location = new Point(31, 407);
            labelStats.Name = "labelStats";
            labelStats.Size = new Size(192, 15);
            labelStats.TabIndex = 14;
            labelStats.Text = "Фильмов: 0   Средний рейтинг: —";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(644, 431);
            Controls.Add(labelStats);
            Controls.Add(buttonDelete);
            Controls.Add(listBoxMovies);
            Controls.Add(buttonSort);
            Controls.Add(groupBoxFiltr);
            Controls.Add(comboBoxGenre);
            Controls.Add(labelGenre);
            Controls.Add(buttonAdd);
            Controls.Add(labelRate);
            Controls.Add(textBoxRate);
            Controls.Add(textBoxYear);
            Controls.Add(labelYear);
            Controls.Add(textBoxTitle);
            Controls.Add(labelTitle);
            Controls.Add(menuStrip1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MainMenuStrip = menuStrip1;
            MaximizeBox = false;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Film Catalogue";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            groupBoxFiltr.ResumeLayout(false);
            groupBoxFiltr.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem фильтрыToolStripMenuItem;
        private ToolStripMenuItem всеToolStripMenuItem;
        private ToolStripMenuItem боевикToolStripMenuItem;
        private ToolStripMenuItem комедияToolStripMenuItem;
        private ToolStripMenuItem драмаToolStripMenuItem;
        private ToolStripMenuItem фантастикаToolStripMenuItem;
        private ToolStripMenuItem справкаToolStripMenuItem;
        private Label labelTitle;
        private TextBox textBoxTitle;
        private Label labelYear;
        private TextBox textBoxYear;
        private TextBox textBoxRate;
        private Label labelRate;
        private Button buttonAdd;
        private Label labelGenre;
        private ComboBox comboBoxGenre;
        private GroupBox groupBoxFiltr;
        private RadioButton radioButtonAll;
        private RadioButton radioButtonSciFi;
        private RadioButton radioButtonDrama;
        private RadioButton radioButtonComedy;
        private RadioButton radioButtonAction;
        private Button buttonSort;
        private ListBox listBoxMovies;
        private Button buttonDelete;
        private Label labelStats;
    }
}
