using System;
using System.IO;
using System.Media;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace CybersecurityChatbot
{
    public partial class MainWindow : Window
    {
        private readonly ChatBot _chatBot;

        // Bot bubble — teal, left aligned
        private readonly SolidColorBrush _botBrush  = new SolidColorBrush(Color.FromRgb(0, 180, 120));
        // User bubble — darker green, right aligned
        private readonly SolidColorBrush _userBrush = new SolidColorBrush(Color.FromRgb(0, 110, 75));
        private readonly SolidColorBrush _white      = new SolidColorBrush(Colors.White);

        public MainWindow()
        {
            InitializeComponent();
            _chatBot = new ChatBot();
            DisplayAsciiArt();
            PlayVoiceGreeting();
            AddBotBubble(_chatBot.GetGreeting());
            UserInput.Focus();
        }

        private void DisplayAsciiArt()
        {
            AsciiArt.Text =
                "  ██████╗██╗   ██╗██████╗ ███████╗██████╗ \n" +
                " ██╔════╝╚██╗ ██╔╝██╔══██╗██╔════╝██╔══██╗\n" +
                " ██║      ╚████╔╝ ██████╔╝█████╗  ██████╔╝\n" +
                " ██║       ╚██╔╝  ██╔══██╗██╔══╝  ██╔══██╗\n" +
                " ╚██████╗   ██║   ██████╔╝███████╗██║  ██║\n" +
                "  ╚═════╝   ╚═╝   ╚═════╝ ╚══════╝╚═╝  ╚═╝\n" +
                "        S E C U R I T Y   B O T            ";
        }

        private void PlayVoiceGreeting()
        {
            try
            {
                string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "greeting.wav");
                if (File.Exists(filePath))
                {
                    using SoundPlayer player = new SoundPlayer(filePath);
                    player.Play();
                }
            }
            catch (Exception) { }
        }

        private void SendButton_Click(object sender, RoutedEventArgs e) => SendMessage();
        private void UserInput_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter) SendMessage();
        }

        private void SendMessage()
        {
            string input = UserInput.Text.Trim();
            if (string.IsNullOrWhiteSpace(input)) return;

            // User input → RIGHT
            AddUserBubble(input);
            UserInput.Clear();

            // Bot response → LEFT
            string response = _chatBot.ProcessInput(input);
            AddBotBubble(response);

            ChatScroller.UpdateLayout();
            ChatScroller.ScrollToBottom();
        }

        /// <summary>Bot messages — LEFT side, teal</summary>
        private void AddBotBubble(string message)
        {
            var border = new Border
            {
                Background          = _botBrush,
                CornerRadius        = new CornerRadius(4, 18, 18, 18),
                Padding             = new Thickness(14, 10, 14, 10),
                Margin              = new Thickness(8, 4, 80, 4),
                HorizontalAlignment = HorizontalAlignment.Left,
                MaxWidth            = 520
            };

            border.Child = new TextBlock
            {
                Text         = message,
                Foreground   = _white,
                FontFamily   = new FontFamily("Segoe UI"),
                FontSize     = 13,
                TextWrapping = TextWrapping.Wrap
            };

            MessageList.Items.Add(border);
        }

        /// <summary>User messages — RIGHT side, darker green</summary>
        private void AddUserBubble(string message)
        {
            var border = new Border
            {
                Background          = _userBrush,
                CornerRadius        = new CornerRadius(18, 4, 18, 18),
                Padding             = new Thickness(14, 10, 14, 10),
                Margin              = new Thickness(80, 4, 8, 4),
                HorizontalAlignment = HorizontalAlignment.Right,
                MaxWidth            = 520
            };

            border.Child = new TextBlock
            {
                Text         = message,
                Foreground   = _white,
                FontFamily   = new FontFamily("Segoe UI"),
                FontSize     = 13,
                TextWrapping = TextWrapping.Wrap
            };

            MessageList.Items.Add(border);
        }
    }
}
