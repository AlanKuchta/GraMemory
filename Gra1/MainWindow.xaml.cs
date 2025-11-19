using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace MemoryGame
{
    public partial class MainWindow : Window
    {
        private List<Button> cardButtons = new List<Button>();
        private List<string> cardImages = new List<string>();
        private Button firstCard = null;
        private Button secondCard = null;
        private bool locked = false;
        private int moves = 0;

        private const int PAIRS = 8;
        private string imagesFolder;

        public MainWindow()
        {
            InitializeComponent();
            imagesFolder = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");
            NewGame();
        }

        private void NewGame_Click(object sender, RoutedEventArgs e)
        {
            NewGame();
        }

        private void NewGame()
        {
            Board.Children.Clear();
            cardButtons.Clear();
            firstCard = null;
            secondCard = null;
            locked = false;

            moves = 0;
            MovesText.Text = "0";

            LoadImages();
            CreateBoard();
        }

        private void LoadImages()
        {
            if (!Directory.Exists(imagesFolder))
            {
                MessageBox.Show("Brak folderu Images w folderze aplikacji!");
                return;
            }

            var files = Directory.GetFiles(imagesFolder)
                .Where(f => f.EndsWith(".png") || f.EndsWith(".jpg") || f.EndsWith(".jpeg"))
                .Take(PAIRS)
                .ToList();

            if (files.Count < PAIRS)
            {
                MessageBox.Show($"Potrzeba co najmniej {PAIRS} obrazków!");
                return;
            }

            cardImages = files.SelectMany(f => new[] { f, f })
                              .OrderBy(f => Guid.NewGuid())
                              .ToList();
        }

        private void CreateBoard()
        {
            for (int i = 0; i < 16; i++)
            {
                Button btn = new Button();
                btn.Tag = cardImages[i];
                btn.Background = Brushes.LightSkyBlue;
                btn.Click += Card_Click;

                Board.Children.Add(btn);
                cardButtons.Add(btn);
            }
        }

        private async void Card_Click(object sender, RoutedEventArgs e)
        {
            if (locked) return;

            Button clicked = sender as Button;

            if (clicked.Content is Image) return;

            ShowCard(clicked);

            if (firstCard == null)
            {
                firstCard = clicked;
                return;
            }

            if (secondCard == null)
            {
                secondCard = clicked;
                moves++;
                MovesText.Text = moves.ToString();
                await CheckCards();
            }
        }

        private void ShowCard(Button card)
        {
            string imgPath = card.Tag.ToString();
            BitmapImage bitmap = new BitmapImage(new Uri(imgPath));

            Image img = new Image
            {
                Source = bitmap,
                Stretch = Stretch.Uniform
            };

            card.Content = img;
            card.Background = Brushes.White;
        }

        private void HideCard(Button card)
        {
            card.Content = null;
            card.Background = Brushes.LightSkyBlue;
        }

        private async Task CheckCards()
        {
            locked = true;

            if (firstCard.Tag.ToString() == secondCard.Tag.ToString())
            {
                firstCard.Background = Brushes.LightGreen;
                secondCard.Background = Brushes.LightGreen;
            }
            else
            {
                await Task.Delay(800);
                HideCard(firstCard);
                HideCard(secondCard);
            }

            firstCard = null;
            secondCard = null;
            locked = false;
        }
    }
}
