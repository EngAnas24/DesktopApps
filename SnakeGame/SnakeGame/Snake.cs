using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace SnakeGame
{
    public partial class Snake : Form
    {
        private List<Panel> snake;
        private Timer Timetimer = new Timer();
        private int counter = 0;
        private int Time = 0;
        private bool cantick = false;
        private int x, y; 
        private int step = 10;
        private Random rn = new Random();
        private string direction = "right";

        public event Action OnPlayClick;


        public Snake()
        {
            InitializeComponent();
            snake = new List<Panel>();
            pSnake.BackColor = Color.Blue;
            snake.Add(pSnake);
            pTop.BackColor = Color.Red;

            this.KeyPreview = true;
            this.KeyDown += Snake_KeyDown;
            lblPoints.Text = counter.ToString();
            timer1.Interval = 100;


            Timetimer.Interval = 1000;
            Timetimer.Tick += Timetimer_Tick;
            Timetimer.Start();

            OnPlayClick += () => { cantick = true; };
        }

        private void Timetimer_Tick(object sender, EventArgs e)
        {
            if (!cantick) return;

            lblTimer.Text = Time.ToString();
            Time += 1;
        }

        private void Snake_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Right && direction != "left") direction = "right";
            if (e.KeyCode == Keys.Left && direction != "right") direction = "left";
            if (e.KeyCode == Keys.Up && direction != "down") direction = "up";
            if (e.KeyCode == Keys.Down && direction != "up") direction = "down";
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            SnakeMove();
        }

        private void SnakeMove()
        {
            for (int i = snake.Count - 1; i > 0; i--)
            {
                snake[i].Location = snake[i - 1].Location;
            }

            switch (direction)
            {
                case "right": x += step; break;
                case "left": x -= step; break;
                case "up": y -= step; break;
                case "down": y += step; break;
            }

            if (x < 0) x = panel1.Width - pSnake.Width;
            if (y < 0) y = panel1.Height - pSnake.Height;
            if (x > panel1.Width - pSnake.Width) x = 0;
            if (y > panel1.Height - pSnake.Height) y = 0;

            pSnake.Location = new Point(x, y);

            if (pSnake.Bounds.IntersectsWith(pTop.Bounds))
            {
                AddSnakeBody();
                AddTopBody();
            }

            for (int i = 1; i < snake.Count; i++)
            {
                if (pSnake.Bounds.IntersectsWith(snake[i].Bounds))
                {
                    GameOver();
                    break;
                }
            }
        }

        private void AddSnakeBody()
        {
            Panel body = new Panel();
            body.Size = new Size(pSnake.Width, pSnake.Height);
            body.BackColor = Color.Green;
            body.Location = new Point(-100, -100);
            snake.Add(body);
            panel1.Controls.Add(body);
            counter += 5;
            lblPoints.Text = counter.ToString();
        }

        private void AddTopBody()
        {
            pTop.Location = new Point(
                rn.Next(0, panel1.Width / pTop.Width) * pTop.Width,
                rn.Next(0, panel1.Height / pTop.Height) * pTop.Height
            );
        }

        private void GameOver()
        {
            timer1.Stop();
            Timetimer.Stop();
            DialogResult result = MessageBox.Show(
                "Game Over! الثعبان اصطدم بنفسه.\nهل تريد إعادة اللعبة؟",
                "Snake Game",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Information
            );
            lblPlayAgain.Text = "Play Again";
            if (result == DialogResult.Yes)
            {
                ResetGame();
            }

        }

        private void ResetGame()
        {
            for (int i = snake.Count - 1; i > 0; i--)
            {
                panel1.Controls.Remove(snake[i]);
                snake.RemoveAt(i);
            }

            x = 50;
            y = 50;
            pSnake.Location = new Point(x, y);

            AddTopBody();

            direction = "right";
            timer1.Start();
        }

        private void lblExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lblPlayAgain_Click(object sender, EventArgs e)
        {
            ResetGame();
            timer1.Start();
            x = pSnake.Left;
            y = pSnake.Top;

            OnPlayClick?.Invoke();
        }

        private void Snake_Load(object sender, EventArgs e)
        {
            panel1.Focus();
        }
    }
}