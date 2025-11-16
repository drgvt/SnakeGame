using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Timers;

namespace SnakeGame
{
    public class GameForm : Form
    {
        private const int GridSize = 20;
        private const int CellSize = 25;
        private const int GameWidth = 30;
        private const int GameHeight = 30;
        
        private List<Point> snake = null!;
        private Point food;
        private Direction currentDirection;
        private Direction nextDirection;
        private bool gameOver;
        private int score;
        private Random random = null!;
        private System.Timers.Timer gameTimer = null!;

        private enum Direction
        {
            Up,
            Down,
            Left,
            Right
        }

        public GameForm()
        {
            InitializeComponent();
            InitializeGame();
        }

        private void InitializeComponent()
        {
            this.Text = "Snake Game";
            this.Size = new Size(GameWidth * CellSize + 20, GameHeight * CellSize + 60);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.Black;
            this.DoubleBuffered = true;
            this.KeyPreview = true;
            this.KeyDown += GameForm_KeyDown;
            this.Paint += GameForm_Paint;
        }

        private void InitializeGame()
        {
            random = new Random();
            snake = new List<Point>
            {
                new Point(GameWidth / 2, GameHeight / 2),
                new Point(GameWidth / 2 - 1, GameHeight / 2),
                new Point(GameWidth / 2 - 2, GameHeight / 2)
            };
            currentDirection = Direction.Right;
            nextDirection = Direction.Right;
            gameOver = false;
            score = 0;
            GenerateFood();

            gameTimer = new System.Timers.Timer(150);
            gameTimer.Elapsed += GameTimer_Elapsed;
            gameTimer.Start();
        }

        private void GenerateFood()
        {
            do
            {
                food = new Point(random.Next(0, GameWidth), random.Next(0, GameHeight));
            } while (snake.Contains(food));
        }

        private void GameTimer_Elapsed(object? sender, ElapsedEventArgs e)
        {
            if (!gameOver)
            {
                currentDirection = nextDirection;
                MoveSnake();
                this.Invalidate();
            }
        }

        private void MoveSnake()
        {
            Point head = snake[0];
            Point newHead = new Point(head.X, head.Y);

            switch (currentDirection)
            {
                case Direction.Up:
                    newHead.Y--;
                    break;
                case Direction.Down:
                    newHead.Y++;
                    break;
                case Direction.Left:
                    newHead.X--;
                    break;
                case Direction.Right:
                    newHead.X++;
                    break;
            }

            // Check wall collision
            if (newHead.X < 0 || newHead.X >= GameWidth || 
                newHead.Y < 0 || newHead.Y >= GameHeight)
            {
                GameOver();
                return;
            }

            // Check self collision
            if (snake.Contains(newHead))
            {
                GameOver();
                return;
            }

            snake.Insert(0, newHead);

            // Check food collision
            if (newHead.X == food.X && newHead.Y == food.Y)
            {
                score += 10;
                GenerateFood();
            }
            else
            {
                snake.RemoveAt(snake.Count - 1);
            }
        }

        private void GameOver()
        {
            gameOver = true;
            gameTimer.Stop();
            MessageBox.Show($"Game Over! Your score: {score}", "Snake Game", 
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            
            // Restart game
            InitializeGame();
        }

        private void GameForm_KeyDown(object? sender, KeyEventArgs e)
        {
            if (gameOver) return;

            switch (e.KeyCode)
            {
                case Keys.Up:
                    if (currentDirection != Direction.Down)
                        nextDirection = Direction.Up;
                    break;
                case Keys.Down:
                    if (currentDirection != Direction.Up)
                        nextDirection = Direction.Down;
                    break;
                case Keys.Left:
                    if (currentDirection != Direction.Right)
                        nextDirection = Direction.Left;
                    break;
                case Keys.Right:
                    if (currentDirection != Direction.Left)
                        nextDirection = Direction.Right;
                    break;
            }
        }

        private void GameForm_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // Draw game area background
            g.FillRectangle(new SolidBrush(Color.DarkGray), 
                10, 30, GameWidth * CellSize, GameHeight * CellSize);

            // Draw grid lines
            Pen gridPen = new Pen(Color.Gray, 1);
            for (int i = 0; i <= GameWidth; i++)
            {
                g.DrawLine(gridPen, 10 + i * CellSize, 30, 
                    10 + i * CellSize, 30 + GameHeight * CellSize);
            }
            for (int i = 0; i <= GameHeight; i++)
            {
                g.DrawLine(gridPen, 10, 30 + i * CellSize, 
                    10 + GameWidth * CellSize, 30 + i * CellSize);
            }

            // Draw snake
            Brush snakeBrush = new SolidBrush(Color.LimeGreen);
            Brush headBrush = new SolidBrush(Color.Green);
            for (int i = 0; i < snake.Count; i++)
            {
                Point segment = snake[i];
                Rectangle rect = new Rectangle(
                    10 + segment.X * CellSize + 1,
                    30 + segment.Y * CellSize + 1,
                    CellSize - 2,
                    CellSize - 2);

                if (i == 0)
                    g.FillEllipse(headBrush, rect);
                else
                    g.FillEllipse(snakeBrush, rect);
            }

            // Draw food
            Brush foodBrush = new SolidBrush(Color.Red);
            Rectangle foodRect = new Rectangle(
                10 + food.X * CellSize + 2,
                30 + food.Y * CellSize + 2,
                CellSize - 4,
                CellSize - 4);
            g.FillEllipse(foodBrush, foodRect);

            // Draw score
            Font scoreFont = new Font("Arial", 12, FontStyle.Bold);
            g.DrawString($"Score: {score}", scoreFont, Brushes.White, 10, 5);
        }
    }
}

