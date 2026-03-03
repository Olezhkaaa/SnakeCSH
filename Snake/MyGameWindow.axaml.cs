using Avalonia.Controls;
using Avalonia.Interactivity;

namespace Snake
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            this.FindControl<SnakeGame>("SnakeGameControl").Focus();
        }

        private void StartButton_Click(object sender, RoutedEventArgs e)
        {
            this.FindControl<StackPanel>("StartPanel").IsVisible = false;
            this.FindControl<Grid>("GamePanel").IsVisible = true;
            var snakeGame = this.FindControl<SnakeGame>("SnakeGameControl");
            snakeGame.Focus();
            snakeGame.StartGame();
        }

        private void RestartButton_Click(object sender, RoutedEventArgs e)
        {
            var snakeGame = this.FindControl<SnakeGame>("SnakeGameControl");
            snakeGame.ResetGame();
            snakeGame.Focus();
        }
    }
}