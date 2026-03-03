using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using System.Globalization;
using Avalonia.Platform;
using Avalonia.VisualTree;

namespace Snake
{
    public class SnakeGame : Control
    {
        private const int CellSize = 20;
        private const int GridSize = 20;
        private List<Point> _snake;
        private Point _direction;
        private Point _standardFood;
        private Point _doubleFood;
        private Point _trapFood;
        private Random _random;
        private DispatcherTimer _timer;
        private int _score;
        private List<Point> _traps;
        private List<Point> _mobs;
        private int _locationLevel;
        private double _gameTime;

        private Bitmap _snakeBodyTexture;
        private Bitmap _snakeHeadTexture;
        private Bitmap _standardFoodTexture;
        private Bitmap _doubleFoodTexture;
        private Bitmap _trapFoodTexture;
        private Bitmap _mobTexture;
        private Bitmap _trapTexture;
        //dsdsd
        public SnakeGame()
        {
            _snake = new List<Point> { new Point(5, 5) };
            _direction = new Point(1, 0);
            _random = new Random();
            _traps = new List<Point>();
            _mobs = new List<Point>();
            _standardFood = GenerateFood();
            _doubleFood = GenerateFood();
            _trapFood = GenerateFood();
            _timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(150) };
            _timer.Tick += GameLoop;
            _score = 0;
            _locationLevel = 0;
            _gameTime = 0;

            LoadTextures();
            UpdateLevelMechanics();
            Focusable = true;
        }

        public void StartGame()
        {
            _timer.Start();
            UpdateUI();
        }

        private void LoadTextures()
        {
            try
            {
                _snakeBodyTexture = LoadTexture("avares://Snake/Assets/snake_body.png");
                _snakeHeadTexture = LoadTexture("avares://Snake/Assets/snake_head.png");
                _standardFoodTexture = LoadTexture("avares://Snake/Assets/standard_food.png");
                _doubleFoodTexture = LoadTexture("avares://Snake/Assets/double_food.png");
                _trapFoodTexture = LoadTexture("avares://Snake/Assets/trap_food.png");
                _mobTexture = LoadTexture("avares://Snake/Assets/mob.png");
                _trapTexture = LoadTexture("avares://Snake/Assets/trap.png");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error loading textures: " + ex.Message);
            }
        }

        private Bitmap LoadTexture(string uri)
        {
            try
            {
                var asset = AssetLoader.Open(new Uri(uri));
                return new Bitmap(asset);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to load texture {uri}: {ex.Message}");
                return null;
            }
        }

        private void GameLoop(object sender, EventArgs e)
        {
            _gameTime += _timer.Interval.TotalSeconds;
            Point newHead = new Point(_snake[0].X + _direction.X, _snake[0].Y + _direction.Y);

            if (newHead.X < 0 || newHead.X >= GridSize || newHead.Y < 0 || newHead.Y >= GridSize || _snake.Contains(newHead) || _traps.Contains(newHead))
            {
                ResetGame();
                return;
            }

            _snake.Insert(0, newHead);

            if (newHead == _standardFood)
            {
                _score++;
                _standardFood = GenerateFood();
            }
            else if (newHead == _doubleFood)
            {
                _score += 2;
                _snake.Insert(0, newHead);
                _doubleFood = GenerateFood();
            }
            else if (newHead == _trapFood)
            {
                if (_snake.Count > 1) _snake.RemoveAt(_snake.Count - 1);
                _trapFood = GenerateFood();
            }
            else
            {
                _snake.RemoveAt(_snake.Count - 1);
            }

            UpdateMobs();
            if (_mobs.Contains(newHead))
            {
                int halfLength = _snake.Count / 2;
                _snake.RemoveRange(_snake.Count - halfLength, halfLength);
                if (_snake.Count == 0)
                {
                    ResetGame();
                    return;
                }
            }

            if (_score >= 5 && _gameTime > 10 && _locationLevel < 2)
            {
                _locationLevel++;
                UpdateLevelMechanics();
            }

            UpdateUI();
            InvalidateVisual();
        }

        private Point GenerateFood()
        {
            Point food;
            do
            {
                food = new Point(_random.Next(GridSize), _random.Next(GridSize));
            } while (_snake.Contains(food) || _traps.Contains(food) || _mobs.Contains(food) || food == _standardFood || food == _doubleFood || food == _trapFood);
            return food;
        }

        private void UpdateLevelMechanics()
        {
            _traps.Clear();
            _mobs.Clear();
            switch (_locationLevel)
            {
                case 0:
                    break;
                case 1:
                    for (int i = 0; i < 3; i++) _traps.Add(new Point(_random.Next(GridSize), _random.Next(GridSize)));
                    for (int i = 0; i < 2; i++) _mobs.Add(new Point(_random.Next(GridSize), _random.Next(GridSize)));
                    break;
                case 2:
                    for (int i = 0; i < 8; i++) _traps.Add(new Point(_random.Next(GridSize), _random.Next(GridSize)));
                    for (int i = 0; i < 5; i++) _mobs.Add(new Point(_random.Next(GridSize), _random.Next(GridSize)));
                    break;
            }
        }

        private void UpdateMobs()
        {
            for (int i = 0; i < _mobs.Count; i++)
            {
                _mobs[i] = new Point((_mobs[i].X + _random.Next(-1, 2)) % GridSize, (_mobs[i].Y + _random.Next(-1, 2)) % GridSize);
            }
        }

        public void ResetGame()
        {
            _timer.Stop();
            _snake = new List<Point> { new Point(5, 5) };
            _direction = new Point(1, 0);
            _score = 0;
            _locationLevel = 0;
            _gameTime = 0;
            _standardFood = GenerateFood();
            _doubleFood = GenerateFood();
            _trapFood = GenerateFood();
            UpdateLevelMechanics();
            _timer.Start();
            UpdateUI();
            InvalidateVisual();
        }

        private void UpdateUI()
        {
            if (this.FindAncestorOfType<MainWindow>() is MainWindow window)
            {
                window.FindControl<TextBlock>("ScoreText").Text = $"Score: {_score}";
                window.FindControl<TextBlock>("LevelText").Text = $"Level: {_locationLevel + 1}";
            }
        }

        public override void Render(DrawingContext context)
        {
            LinearGradientBrush backgroundBrush;
            switch (_locationLevel)
            {
                case 0:
                    backgroundBrush = new LinearGradientBrush
                    {
                        StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
                        EndPoint = new RelativePoint(1, 1, RelativeUnit.Relative),
                        GradientStops = new GradientStops { new GradientStop(Colors.LightGreen, 0), new GradientStop(Colors.DarkOliveGreen, 1) }
                    };
                    break;
                case 1:
                    backgroundBrush = new LinearGradientBrush
                    {
                        StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
                        EndPoint = new RelativePoint(1, 1, RelativeUnit.Relative),
                        GradientStops = new GradientStops { new GradientStop(Colors.Gray, 0), new GradientStop(Colors.DarkSlateGray, 1) }
                    };
                    break;
                case 2:
                    backgroundBrush = new LinearGradientBrush
                    {
                        StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
                        EndPoint = new RelativePoint(1, 1, RelativeUnit.Relative),
                        GradientStops = new GradientStops { new GradientStop(Colors.OrangeRed, 0), new GradientStop(Colors.DarkRed, 1) }
                    };
                    break;
                default:
                    backgroundBrush = new LinearGradientBrush { GradientStops = new GradientStops { new GradientStop(Colors.Gray, 0), new GradientStop(Colors.Black, 1) } };
                    break;
            }
            context.FillRectangle(backgroundBrush, new Rect(0, 0, GridSize * CellSize, GridSize * CellSize));

            if (_standardFoodTexture != null)
                context.DrawImage(_standardFoodTexture, new Rect(_standardFood.X * CellSize, _standardFood.Y * CellSize, CellSize, CellSize));
            else
            {
                var standardBrush = new RadialGradientBrush
                {
                    GradientOrigin = new RelativePoint(0.5, 0.5, RelativeUnit.Relative),
                    Center = new RelativePoint(0.5, 0.5, RelativeUnit.Relative),
                    Radius = 0.5,
                    GradientStops = new GradientStops { new GradientStop(Colors.LimeGreen, 0), new GradientStop(Colors.DarkGreen, 1) }
                };
                context.FillRectangle(standardBrush, new Rect(_standardFood.X * CellSize, _standardFood.Y * CellSize, CellSize, CellSize));
            }

            if (_doubleFoodTexture != null)
                context.DrawImage(_doubleFoodTexture, new Rect(_doubleFood.X * CellSize, _doubleFood.Y * CellSize, CellSize, CellSize));
            else
            {
                double pulse = Math.Sin(DateTime.Now.Millisecond / 100.0) * 0.2 + 0.8;
                var doubleBrush = new RadialGradientBrush
                {
                    GradientOrigin = new RelativePoint(0.5, 0.5, RelativeUnit.Relative),
                    Center = new RelativePoint(0.5, 0.5, RelativeUnit.Relative),
                    Radius = 0.5,
                    GradientStops = new GradientStops { new GradientStop(Colors.Gold, 0), new GradientStop(Colors.DarkGoldenrod, 1) }
                };
                context.FillRectangle(doubleBrush, new Rect(_doubleFood.X * CellSize, _doubleFood.Y * CellSize, CellSize * pulse, CellSize * pulse));
            }

            if (_trapFoodTexture != null)
                context.DrawImage(_trapFoodTexture, new Rect(_trapFood.X * CellSize, _trapFood.Y * CellSize, CellSize, CellSize));
            else
            {
                var trapBrush = new RadialGradientBrush
                {
                    GradientOrigin = new RelativePoint(0.5, 0.5, RelativeUnit.Relative),
                    Center = new RelativePoint(0.5, 0.5, RelativeUnit.Relative),
                    Radius = 0.5,
                    GradientStops = new GradientStops { new GradientStop(Colors.Purple, 0), new GradientStop(Colors.DarkMagenta, 1) }
                };
                context.FillRectangle(trapBrush, new Rect(_trapFood.X * CellSize, _trapFood.Y * CellSize, CellSize, CellSize));
                context.DrawLine(new Pen(Brushes.DarkViolet, 2),
                    new Point(_trapFood.X * CellSize, _trapFood.Y * CellSize),
                    new Point(_trapFood.X * CellSize + CellSize, _trapFood.Y * CellSize + CellSize));
            }

            for (int i = 0; i < _snake.Count; i++)
            {
                var segment = _snake[i];
                if (i == 0)
                {
                    if (_snakeHeadTexture != null)
                        context.DrawImage(_snakeHeadTexture, new Rect(segment.X * CellSize, segment.Y * CellSize, CellSize, CellSize));
                    else
                    {
                        var headBrush = new LinearGradientBrush
                        {
                            StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
                            EndPoint = new RelativePoint(1, 1, RelativeUnit.Relative),
                            GradientStops = new GradientStops { new GradientStop(Colors.LightCyan, 0), new GradientStop(Colors.DarkCyan, 1) }
                        };
                        context.FillRectangle(headBrush, new Rect(segment.X * CellSize, segment.Y * CellSize, CellSize, CellSize));
                        context.FillRectangle(Brushes.Black, new Rect(segment.X * CellSize + CellSize / 4, segment.Y * CellSize + CellSize / 4, CellSize / 4, CellSize / 4));
                        context.FillRectangle(Brushes.Black, new Rect(segment.X * CellSize + CellSize / 2, segment.Y * CellSize + CellSize / 4, CellSize / 4, CellSize / 4));
                    }
                }
                else
                {
                    if (_snakeBodyTexture != null)
                        context.DrawImage(_snakeBodyTexture, new Rect(segment.X * CellSize, segment.Y * CellSize, CellSize, CellSize));
                    else
                        context.FillRectangle(Brushes.Cyan, new Rect(segment.X * CellSize, segment.Y * CellSize, CellSize, CellSize));
                }
            }

            foreach (var trap in _traps)
            {
                if (_trapTexture != null)
                    context.DrawImage(_trapTexture, new Rect(trap.X * CellSize, trap.Y * CellSize, CellSize, CellSize));
                else
                    context.FillRectangle(Brushes.Red, new Rect(trap.X * CellSize, trap.Y * CellSize, CellSize, CellSize));
            }

            foreach (var mob in _mobs)
            {
                if (_mobTexture != null)
                    context.DrawImage(_mobTexture, new Rect(mob.X * CellSize, mob.Y * CellSize, CellSize, CellSize));
                else
                    context.FillRectangle(Brushes.Crimson, new Rect(mob.X * CellSize, mob.Y * CellSize, CellSize, CellSize));
            }
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.Key == Key.W && _direction.Y == 0) _direction = new Point(0, -1);
            else if (e.Key == Key.S && _direction.Y == 0) _direction = new Point(0, 1);
            else if (e.Key == Key.A && _direction.X == 0) _direction = new Point(-1, 0);
            else if (e.Key == Key.D && _direction.X == 0) _direction = new Point(1, 0);
        }
    }
}