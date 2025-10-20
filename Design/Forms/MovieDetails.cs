using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Design.Api;
using Design.Models;

namespace Design.Forms
{
    public partial class MovieDetails : Form
    {
        private int movieId;

        public MovieDetails(int id)
        {
            InitializeComponent();
            movieId = id;
            this.Text = "Информация о фильме";
            this.BackColor = Color.FromArgb(46, 51, 73);
            this.Dock = DockStyle.Fill;
            this.Load += MovieDetails_Load;
        }

        private async void MovieDetails_Load(object sender, EventArgs e)
        {
            var m = await MovieApi.GetMovieById(movieId);

            var poster = new PictureBox
            {
                ImageLocation = "https://image.tmdb.org/t/p/w500" + m.poster_path,
                SizeMode = PictureBoxSizeMode.StretchImage,
                Size = new Size(200, 300),
                Location = new Point(20, 20)
            };

            var title = new Label
            {
                Text = m.title,
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(250, 20)
            };

            var year = new Label
            {
                Text = "Год: " + (m.release_date?.Split('-')[0] ?? "неизвестен"),
                ForeColor = Color.LightGray,
                Location = new Point(250, 60)
            };

            var genres = new Label
            {
                Text = "Жанры: " + string.Join(", ", m.genres.Select(g => g.name)),
                ForeColor = Color.LightGray,
                Location = new Point(250, 90)
            };

            var rating = new Label
            {
                Text = $"Рейтинг: {m.vote_average}/10 (Голоса: {m.vote_count})",
                ForeColor = Color.LightGray,
                Location = new Point(250, 120)
            };

            var overview = new TextBox
            {
                Text = m.overview,
                Location = new Point(250, 150),
                Size = new Size(500, 200),
                Multiline = true,
                ReadOnly = true,
                BackColor = Color.FromArgb(33, 33, 48),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.None
            };

            var details = new Label
            {
                Text = $"ID: {m.id}\nЯзык: {m.original_language}\nСтатус: {m.status}\nПродолжительность: {m.runtime} мин\nБюджет: {m.budget}$\nДоход: {m.revenue}$",
                ForeColor = Color.LightGray,
                Location = new Point(250, 360),
                AutoSize = true
            };

            Controls.Add(poster);
            Controls.Add(title);
            Controls.Add(year);
            Controls.Add(genres);
            Controls.Add(rating);
            Controls.Add(overview);
            Controls.Add(details);
        }
    }
}
