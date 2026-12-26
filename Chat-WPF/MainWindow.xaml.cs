using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using Microsoft.Win32;

namespace Chat_WPF
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private const string SearchHint = "Search";
        private const string MessageHint = "Write a message...";

        // Proqram serverə qoşulmur: qarşı tərəfin əvəzinə bu cavablardan biri yazılır
        private static readonly string[] Replies =
        {
            "Hə, düz deyirsən",
            "Bir az sonra yazacam",
            "Yaxşı, oldu",
            "Nə vaxt görüşək?",
            "Bunu bilmirdim",
            "Sabah danışarıq",
        };

        private readonly Random _random = new Random();
        private readonly ChatStorage _storage = new ChatStorage(ChatStorage.DefaultPath);
        private readonly List<ChatContact> _contacts;

        public MainWindow()
        {
            InitializeComponent();

            _contacts = _storage.Load();
            ContactList.ItemsSource = _contacts;
            ContactList.SelectedIndex = 0;
        }

        private ChatContact Current => ContactList.SelectedItem as ChatContact;

        // ---------- Mesaj göndərmək ----------

        private async Task SendAsync()
        {
            var contact = Current;
            string text = TextBoxCH.Text.Trim();
            if (contact == null || text.Length == 0 || TextBoxCH.Text == MessageHint)
                return;

            TextBoxCH.Clear();
            TextBoxCH.Focus();
            AddMessage(contact, text, true);

            await Task.Delay(_random.Next(800, 2000));
            AddMessage(contact, Replies[_random.Next(Replies.Length)], false);
        }

        private void AddMessage(ChatContact contact, string text, bool isMine)
        {
            contact.Add(text, isMine);
            if (contact == Current)
                MessageScroll.ScrollToEnd();
        }

        private async void SendButton_Click(object sender, RoutedEventArgs e) => await SendAsync();

        private async void TextBoxCH_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key != Key.Enter)
                return;
            e.Handled = true;
            await SendAsync();
        }

        // ---------- Kontaktlar ----------

        private void ContactList_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
            => Dispatcher.BeginInvoke(new Action(MessageScroll.ScrollToEnd), System.Windows.Threading.DispatcherPriority.Background);

        private void usernameText_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            if (ContactList?.ItemsSource == null)
                return;

            string search = usernameText.Text == SearchHint ? "" : usernameText.Text.Trim();
            var view = CollectionViewSource.GetDefaultView(ContactList.ItemsSource);
            view.Filter = item => ((ChatContact)item).Name.IndexOf(search, StringComparison.CurrentCultureIgnoreCase) >= 0;
        }

        private void MenuButton_Click(object sender, RoutedEventArgs e)
            => ContactsColumn.Width = ContactsColumn.Width.Value == 0
                ? new GridLength(3, GridUnitType.Star)
                : new GridLength(0);

        // ---------- Yuxarıdakı düymələr ----------

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (Current == null)
                return;

            var dialog = new SaveFileDialog
            {
                FileName = string.Join("_", Current.Name.Split(Path.GetInvalidFileNameChars())) + ".txt",
                Filter = "Mətn faylı (*.txt)|*.txt"
            };
            if (dialog.ShowDialog(this) != true)
                return;

            try
            {
                File.WriteAllText(dialog.FileName, ChatStorage.ToText(Current));
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show(this, "Fayl saxlanmadı: " + ex.Message, Title, MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void CallButton_Click(object sender, RoutedEventArgs e)
        {
            // Səsli zəng üçün server lazımdır, ona görə yazışmada yalnız qeyd qalır
            if (Current != null)
                AddMessage(Current, "📞 Zəng etdin, cavab verilmədi", true);
        }

        // ---------- Boş xanalardakı yazılar ----------

        private void usernameText_GotFocus(object sender, KeyboardFocusChangedEventArgs e)
        {
            if (usernameText.Text == SearchHint)
                usernameText.Text = "";
        }

        private void usernameText_LostFocus(object sender, KeyboardFocusChangedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(usernameText.Text))
                usernameText.Text = SearchHint;
        }

        private void TextBoxCH_GotFocus(object sender, KeyboardFocusChangedEventArgs e)
        {
            if (TextBoxCH.Text == MessageHint)
                TextBoxCH.Text = "";
            TextBoxCH.Foreground = Brushes.Black;
        }

        private void TextBoxCH_LostFocus(object sender, KeyboardFocusChangedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(TextBoxCH.Text))
                return;
            TextBoxCH.Text = MessageHint;
            TextBoxCH.Foreground = Brushes.Gray;
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            try
            {
                _storage.Save(_contacts);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show(this, "Yazışmalar saxlanmadı: " + ex.Message, Title, MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}
