using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace WpfApp1
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        memoryGame currentGame;
        Button[] buttons = new Button[0];
        int[] profInputList = new int[0];
        Random rndGenerate = new Random();

        public enum matchIconProf
        {
            coupe = 1,
            fymtbybf = 2,
            imadadnow = 3,
            invisibitch = 4,
            mommy = 5,
            phenomenal = 6,
            shorthanded = 7,
            sunglasseatnightguy = 8,
            wet = 9,
            yougonnaeatthosetwinks = 10,
            beef = 11,
            bitch = 12,
            keepup = 13,
            sonartendrugi = 14,
            Busts_Shroud = 15,
            blonde = 16,
            brain = 17,
            brick = 18,
            douple = 19,
            eq = 20,
            Galen = 21,
            granny = 22,
            Lana = 23,
            lightningcuck = 24,
            mechaagain = 25,
            ponpon = 26,
            sweet = 27,
            toxic = 28,
            vander = 29,
            happy = 30,
            mandy = 31,
            mecha = 32,
        }

        private void resetGame_Click(object sender, RoutedEventArgs e)
        {
            if (currentGame != null)
            {
                currentGame.Reset();
                currentGame = null;
            }
            wrapPanel.Children.Clear();
            buttons = new Button[0];
            profInputList = new int[0];
            pairsCombo.SelectedIndex = -1;
        }

        private void startGame_Click(object sender, RoutedEventArgs e)
        {
            if (currentGame != null)
                return;

            // Domyślnie 8 par (16 pól) jeśli użytkownik nic nie wybrał
            int pairs = 8;

            var pairsSelected = (pairsCombo.SelectedItem as ComboBoxItem)?.Content as string;
            if (!string.IsNullOrEmpty(pairsSelected))
            {
                var digits = new string(pairsSelected.Where(char.IsDigit).ToArray());
                if (int.TryParse(digits, out int parsedPairs))
                {
                    pairs = parsedPairs;
                }
            }

            int total = pairs * 2;

            if (total % 2 != 0)
            {
                MessageBox.Show("Liczba pól musi być parzysta.");
                return;
            }

            // clear existing UI
            wrapPanel.Children.Clear();

            buttons = new Button[total];
            profInputList = new int[total];

            // prepare shuffled pairs (values are 1..pairCount, will be wrapped if pairCount > enum count)
            int pairCount = total / 2;
            int[] pairValues = Enumerable.Range(1, pairCount).Select(i => i).ToArray();
            // make a list with pairs duplicated
            int[] values = pairValues.Concat(pairValues).ToArray();

            // shuffle
            values = values.OrderBy(x => rndGenerate.Next()).ToArray();

            for (int i = 0; i < total; i++)
            {
                var btn = new Button
                {
                    Width = 80,
                    Height = 80,
                    Margin = new Thickness(4),
                    Name = "button" + (i + 1),
                    Content = ""
                };
                btn.Click += mtpButtonsOnclick;
                wrapPanel.Children.Add(btn);
                buttons[i] = btn;
                profInputList[i] = values[i];
            }

            currentGame = new memoryGame(buttons, profInputList);
        }

        private void mtpButtonsOnclick(object sender, RoutedEventArgs e)
        {
            if (currentGame != null)
            {
                var btn = sender as Button;
                if (btn == null || string.IsNullOrEmpty(btn.Name)) return;
                int idx;
                if (!int.TryParse(btn.Name.Substring(6), out idx)) return;
                int buttonIndex = idx - 1;
                currentGame.classOnclick(buttons, buttonIndex);
            }
        }

        public class memoryGame
        {
            int[] testarray;
            int conditionCounter = 0;
            private Button[] xBox;
            int counter = 0;
            int[] pressed;
            bool[] opened;
            int size;
            string[] iconNames;

            public memoryGame(Button[] box, int[] TArray)
            {
                xBox = box;
                size = TArray.Length;
                testarray = new int[size];
                Array.Copy(TArray, testarray, size);
                pressed = new int[2];
                opened = new bool[size];

                // collect enum names to file names
                iconNames = Enum.GetNames(typeof(matchIconProf));
                // initial clear
                for (int i = 0; i < size; i++)
                {
                    if (xBox[i] != null)
                        xBox[i].Content = "";
                }
            }

            public StackPanel setPic(int id)
            {
                int idx = (id - 1) % iconNames.Length;
                string filename = iconNames[idx];
                Image img = new Image();
                StackPanel stackPnl = new StackPanel();
                try
                {
                    img.Source = new BitmapImage(new Uri(filename + ".jpg", UriKind.Relative));
                }
                catch
                {
                    var tb = new TextBlock { Text = filename };
                    stackPnl.Children.Add(tb);
                    return stackPnl;
                }
                stackPnl.Orientation = Orientation.Horizontal;
                stackPnl.Margin = new Thickness(-2);
                stackPnl.Children.Add(img);
                return stackPnl;
            }

            public void classOnclick(Button[] box, int index)
            {
                if (index < 0 || index >= size) return;
                if (counter == 2 || opened[index] || (counter == 1 && pressed[0] == index))
                    return;

                xBox[index].Content = setPic(testarray[index]);
                pressed[counter] = index;
                counter++;
                if (counter == 2)
                {
                    buttonCompare(box, pressed[0], pressed[1]);
                }
            }

            public void buttonCompare(Button[] box, int check1, int check2)
            {
                if (check1 < 0 || check1 >= size || check2 < 0 || check2 >= size) return;

                if (testarray[check1] == testarray[check2])
                {
                    conditionCounter++;
                    opened[check1] = true;
                    opened[check2] = true;
                    if (conditionCounter == size / 2)
                    {
                        MessageBox.Show("Phenomenal!!!!!");
                    }
                    counter = 0;
                }
                else
                {
                    var timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(0.5) };
                    timer.Tick += (sender, args) =>
                    {
                        timer.Stop();
                        xBox[check1].Content = "";
                        xBox[check2].Content = "";
                        counter = 0;
                    };
                    timer.Start();
                }
            }

            public void Reset()
            {
                for (int i = 0; i < size; i++)
                {
                    if (xBox[i] != null)
                        xBox[i].Content = "";
                }
            }
        }
    }
}
