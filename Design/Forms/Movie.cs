using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Design.Api;
using Design.Models;

namespace Design.Forms
{
    public partial class Movies : Form
    {
        FlowLayoutPanel flowPanel;
        TextBox searchBox;
        Button searchButton;
        Button prevButton;
        Button nextButton;
        Label pageLabel;

        int currentPage = 1;
        int totalPages = 1;
        string currentQuery = null; // null → показываем популярные

        public Movies()
        {
            InitializeComponent();
            this.Text = "Movies";
            this.BackColor = Color.FromArgb(46, 51, 73);
            this.Dock = DockStyle.Fill;

            CreateLayout();
            LoadPopularMovies(); // сразу популярные фильмы
        }

        void CreateLayout()
        {
            searchBox = new TextBox
            {
                PlaceholderText = "Enter movie title...",
                Width = 250,
                Location = new Point(20, 20)
            };

            searchButton = new Button
            {
                Text = "Search",
                Location = new Point(280, 20),
                BackColor = Color.FromArgb(0, 150, 136),
                ForeColor = Color.White,
                Height = 30
            };

            searchButton.Click += async (s, e) =>
            {
                currentPage = 1;
                currentQuery = string.IsNullOrWhiteSpace(searchBox.Text) ? null : searchBox.Text;
                await LoadMovies();
            };

            prevButton = new Button
            {
                Text = "< Назад",
                Width = 80,
                Height = 30,
                Location = new Point(20, 60),
                BackColor = Color.Gray,
                ForeColor = Color.White
            };
            nextButton = new Button
            {
                Text = "Вперёд >",
                Width = 80,
                Height = 30,
                Location = new Point(120, 60),
                BackColor = Color.Gray,
                ForeColor = Color.White
            };
            pageLabel = new Label
            {
                Text = "Страница 1/1",
                ForeColor = Color.White,
                Location = new Point(220, 65),
                AutoSize = true
            };

            prevButton.Click += async (s, e) =>
            {
                if (currentPage > 1)
                {
                    currentPage--;
                    await LoadMovies();
                }
            };

            nextButton.Click += async (s, e) =>
            {
                if (currentPage < totalPages)
                {
                    currentPage++;
                    await LoadMovies();
                }
            };

            flowPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = this.Height + 50,
                AutoScroll = true,
                WrapContents = true
            };

            this.Controls.Add(flowPanel);
            this.Controls.Add(searchBox);
            this.Controls.Add(searchButton);
            this.Controls.Add(prevButton);
            this.Controls.Add(nextButton);
            this.Controls.Add(pageLabel);
        }

        private async System.Threading.Tasks.Task LoadPopularMovies()
        {
            try
            {
                Design.Models.Movies movies = await MovieApi.GetPopularMovies(currentPage);
                totalPages = movies.Total_Pages;
                DisplayMovies(movies);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private async System.Threading.Tasks.Task LoadMoviesByName(string name)
        {
            try
            {
                Design.Models.Movies movies = await MovieApi.SearchMovies(name, currentPage);
                totalPages = movies.Total_Pages;
                DisplayMovies(movies);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private async System.Threading.Tasks.Task LoadMovies()
        {
            if (string.IsNullOrWhiteSpace(currentQuery))
                await LoadPopularMovies();
            else
                await LoadMoviesByName(currentQuery);
        }

        private void DisplayMovies(Design.Models.Movies movies)
        {
            flowPanel.Controls.Clear();
            pageLabel.Text = $"Страница {currentPage}/{totalPages}";

            foreach (var m in movies.Results.Where(m => m.poster_path != null))
            {
                var card = new Panel
                {
                    Width = 180,
                    Height = 320,
                    BackColor = Color.FromArgb(33, 33, 48),
                    Margin = new Padding(10),
                    Cursor = Cursors.Hand
                };

                var pic = new PictureBox
                {
                    Width = 180,
                    Height = 220,
                    SizeMode = PictureBoxSizeMode.StretchImage,
                    ImageLocation = "https://image.tmdb.org/t/p/w500" + m.poster_path,
                    Location = new Point(0, 0)
                };

                var title = new Label
                {
                    Text = m.title,
                    ForeColor = Color.White,
                    AutoSize = false,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Width = 180,
                    Height = 25,
                    Location = new Point(0, 225)
                };

                var year = new Label
                {
                    Text = "Год: " + (m.release_date?.Split('-')[0] ?? "неизвестен"),
                    ForeColor = Color.LightGray,
                    AutoSize = false,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Width = 180,
                    Height = 20,
                    Location = new Point(0, 250)
                };

                var rating = new Label
                {
                    Text = $"Рейтинг: {m.vote_average}/10",
                    ForeColor = Color.LightGray,
                    AutoSize = false,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Width = 180,
                    Height = 20,
                    Location = new Point(0, 270)
                };

                card.Controls.Add(pic);
                card.Controls.Add(title);
                card.Controls.Add(year);
                card.Controls.Add(rating);

                card.Click += (s2, e2) =>
                {
                    var form = new MovieDetails(m.id);
                    form.TopLevel = false;
                    form.FormBorderStyle = FormBorderStyle.None;
                    form.Dock = DockStyle.Fill;

                    this.Controls.Clear();
                    this.Controls.Add(form);
                    form.Show();
                };

                flowPanel.Controls.Add(card);
            }
        }
    }
}
