using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace Jatek1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private DispatcherTimer timer = new DispatcherTimer();
        private Random random = new Random();
        private int score = 0;
        private int life = 3;
        public bool goLeft;
        public bool goRight;



        public MainWindow()
        {
            InitializeComponent();
            timer.Interval = TimeSpan.FromMilliseconds(16);
            timer.Tick += GameLoop;
            timer.Start();
        }

        public void KeyIsDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Left)
            {
                goLeft = true;
            }
            if (e.Key == Key.Right)
            {
                goRight = true;
            }
        }

        public void KeyIsUp(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Left)
            {
                goLeft = false;
            }
            if (e.Key == Key.Right)
            {
                goRight = false;
            }
        }

        public void GameLoop(object sender, EventArgs e)
        {
            if(goLeft && Canvas.GetLeft(player) > 10)
            {
                Canvas.SetLeft(player, Canvas.GetLeft(player) - 8);
            }

            if (goRight && Canvas.GetLeft(player) + (player.Width + 10) < Application.Current.MainWindow.Width)
            {
                Canvas.SetLeft(player, Canvas.GetLeft(player) + 8);
            }

            if (random.NextDouble() < 0.04)
            {
                SpawnMoney();
            }

            for (int i = GameArea.Children.Count - 1; i >= 0; i--)
            {
                var money = GameArea.Children[i] as Image;
                if (money == null) continue;

                double y = Canvas.GetTop(money);
                Canvas.SetTop(money, y + 3);

                if (Playertouching(player, money))
                {
                    GameArea.Children.Remove(money);
                    continue;
                }

                if (y > 600)
                {
                    GameArea.Children.Remove(money);

                }
            }

        }

        private void CanvasLoaded(object sender, RoutedEventArgs e)
        {
            (sender as Canvas).Focus();
        }



        private void SpawnMoney()
        {
            bool isBad = random.NextDouble() < 0.2; 

            var money = new Image
            {
                Width = 40,
                Height = 40,
                Stretch = Stretch.Fill,
                Source = new BitmapImage(new Uri($"{(isBad ? "bomba" : "penz")}.png", UriKind.Relative)),
                Tag = isBad ? "rossz" : "jo"
            };

            
            Canvas.SetLeft(money, random.Next(0, (int)this.Width - 100));

            Canvas.SetTop(money, -40);

            GameArea.Children.Add(money);
        }


        private bool Playertouching(FrameworkElement player, Image money)
        {
           
            Rect playerHitBox = new Rect(Canvas.GetLeft(player), Canvas.GetTop(player), player.Width, player.Height);
            Rect moneyHitBox = new Rect(Canvas.GetLeft(money), Canvas.GetTop(money), money.Width, money.Height);

            if (playerHitBox.IntersectsWith(moneyHitBox))
            {
                
                if ((string)money.Tag == "jo")
                {
                    score++;
                    Scoreupdate();
                }
                else 
                {
                    life--;
                    Scoreupdate();

                    if (life <= 0)
                    {
                        
                        Application.Current.Shutdown();
                    }
                }

                return true;
            }

            return false;
        }


        private void Scoreupdate()
        {
            scoreText.Text = "Score: " + score;
            if (life == 2)
            {
                life3.Visibility = Visibility.Hidden;
            }
            else if (life == 1)
            {
                life2.Visibility = Visibility.Hidden;
            }
            else if (life == 0)
            {
                life1.Visibility = Visibility.Hidden;
            }
        }  

    }
}