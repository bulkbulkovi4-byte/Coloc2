using System.Diagnostics;

namespace Film_Catalogue
{
    [DebuggerDisplay($"{{{nameof(GetDebuggerDisplay)}(),nq}}")]
    public partial class FormMain : Form
    {
        string[] titles = new string[100];
        int[] years = new int[100];
        string[] genres = new string[100];
        double[] ratings = new double[100];

        int count = 0;
        string currentFilter = "Все";

        public FormMain()
        {
            InitializeComponent();
            buttonSort.Click += buttonSort_Click;
            if (comboBoxGenre.Items.Count > 0)
            {
                comboBoxGenre.SelectedIndex = 0;
            }
            ShowMovies();
        }

 
        bool CheckInput(out string title, out int year, out double rating)
        {
            title = textBoxTitle.Text.Trim();
            year = 0;
            rating = 0;

            if (title.Length < 1 || title.Length > 60)
            {
                MessageBox.Show("Название должно содержать от 1 до 60 символов.", "Ошибка");
                return false;
            }

            int currentYear = DateTime.Now.Year;
            if (!int.TryParse(textBoxYear.Text, out year) || year < 1895 || year > currentYear)
            {
                MessageBox.Show("Год должен быть целым числом от 1895 до " + currentYear + ".", "Ошибка");
                return false;
            }

            string ratingText = textBoxRate.Text.Trim().Replace('.', ',');
            if (!double.TryParse(ratingText, out rating) || rating < 0 || rating > 10)
            {
                MessageBox.Show("Рейтинг должен быть числом от 0 до 10.", "Ошибка");
                return false;
            }

            int commaIndex = ratingText.IndexOf(',');
            if (commaIndex != -1 && ratingText.Length - commaIndex - 1 > 1)
            {
                MessageBox.Show("В рейтинге допускается не больше одного знака после запятой.", "Ошибка");
                return false;
            }

            return true;
        }

        void AddMovie()
        {
            if (count >= 100)
            {
                MessageBox.Show("Каталог заполнен!");
                return;
            }

            if (!CheckInput(out string title, out int year, out double rating))
            {
                return;
            }

            titles[count] = title;
            years[count] = year;
            genres[count] = comboBoxGenre.Text;
            ratings[count] = rating;
            count++;

            textBoxTitle.Clear();
            textBoxYear.Clear();
            textBoxRate.Clear();

            ShowMovies();
        }

        void ShowMovies()
        {
            listBoxMovies.Items.Clear();

            int shownCount = 0;
            double sumRating = 0;

            for (int i = 0; i < count; i++)
            {
                if (currentFilter == "Все" || genres[i] == currentFilter)
                {
                    string line = $"{titles[i]} ({years[i]}), {genres[i].ToLower()} — {ratings[i]:0.0}";
                    listBoxMovies.Items.Add(line);

                    shownCount++;
                    sumRating += ratings[i];
                }
            }

            if (shownCount == 0)
            {
                labelStats.Text = "Фильмов: 0   Средний рейтинг: —";
            }
            else
            {
                double average = sumRating / shownCount;
                labelStats.Text = $"Фильмов: {shownCount}   Средний рейтинг: {average:0.0}";
            }
        }

        void SortMovies()
        {
            for (int i = 0; i < count - 1; i++)
            {
                for (int j = 0; j < count - 1 - i; j++)
                {
                    if (ratings[j] < ratings[j + 1])
                    {
                        string tempTitle = titles[j];
                        titles[j] = titles[j + 1];
                        titles[j + 1] = tempTitle;

                        int tempYear = years[j];
                        years[j] = years[j + 1];
                        years[j + 1] = tempYear;

                        string tempGenre = genres[j];
                        genres[j] = genres[j + 1];
                        genres[j + 1] = tempGenre;

                        double tempRating = ratings[j];
                        ratings[j] = ratings[j + 1];
                        ratings[j + 1] = tempRating;
                    }
                }
            }

            ShowMovies();
        }

        void DeleteMovie()
        {
            if (listBoxMovies.SelectedIndex == -1)
            {
                MessageBox.Show("Выберите фильм из списка для удаления.", "Внимание");
                return;
            }

            string selectedLine = listBoxMovies.SelectedItem.ToString();

            DialogResult answer = MessageBox.Show(
                "Удалить выбранный фильм?\n" + selectedLine,
                "Подтверждение",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (answer == DialogResult.Yes)
            {
                for (int i = 0; i < count; i++)
                {
                    string line = $"{titles[i]} ({years[i]}), {genres[i].ToLower()} — {ratings[i]:0.0}";
                    if (line == selectedLine)
                    {
                        for (int j = i; j < count - 1; j++)
                        {
                            titles[j] = titles[j + 1];
                            years[j] = years[j + 1];
                            genres[j] = genres[j + 1];
                            ratings[j] = ratings[j + 1];
                        }
                        count--;
                        break;
                    }
                }

                ShowMovies();
            }
        }

        void ChangeFilter(string genre)
        {
            currentFilter = genre;

            if (genre == "Все") radioButtonAll.Checked = true;
            if (genre == "Боевик") radioButtonAction.Checked = true;
            if (genre == "Комедия") radioButtonComedy.Checked = true;
            if (genre == "Драма") radioButtonDrama.Checked = true;
            if (genre == "Фантастика") radioButtonSciFi.Checked = true;

            ShowMovies();
        }

        private void buttonAdd_Click(object sender, EventArgs e) { AddMovie(); }
        private void buttonSort_Click(object sender, EventArgs e) { SortMovies(); }
        private void buttonDelete_Click(object sender, EventArgs e) { DeleteMovie(); }

        private void radioButtonAll_CheckedChanged(object sender, EventArgs e) { if (radioButtonAll.Checked) ChangeFilter("Все"); }
        private void radioButtonAction_CheckedChanged(object sender, EventArgs e) { if (radioButtonAction.Checked) ChangeFilter("Боевик"); }
        private void radioButtonComedy_CheckedChanged(object sender, EventArgs e) { if (radioButtonComedy.Checked) ChangeFilter("Комедия"); }
        private void radioButtonDrama_CheckedChanged(object sender, EventArgs e) { if (radioButtonDrama.Checked) ChangeFilter("Драма"); }
        private void radioButtonSciFi_CheckedChanged(object sender, EventArgs e) { if (radioButtonSciFi.Checked) ChangeFilter("Фантастика"); }

        private void всеToolStripMenuItem_Click(object sender, EventArgs e) { ChangeFilter("Все"); }
        private void боевикToolStripMenuItem_Click(object sender, EventArgs e) { ChangeFilter("Боевик"); }
        private void комедияToolStripMenuItem_Click(object sender, EventArgs e) { ChangeFilter("Комедия"); }
        private void драмаToolStripMenuItem_Click(object sender, EventArgs e) { ChangeFilter("Драма"); }
        private void фантастикаToolStripMenuItem_Click(object sender, EventArgs e) { ChangeFilter("Фантастика"); }

        private void оПрограммеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Каталог фильмов\nПрограмма для ведения домашнего каталога фильмов.", "О программе");
        }
    

        private string GetDebuggerDisplay()
        {
            return ToString();
        }
    }
}
