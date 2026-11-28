using Microsoft.WindowsAPICodePack.Dialogs;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Markup;


namespace CopyFileManager
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public string Source { get; set; }
        public string Destination { get; set; }
        public MainWindow()
        {
            InitializeComponent();
            src.Text = Source = @"C:\Users\helen\Desktop\asP_NET\01_ASP.NET Core-20240115_181348-Meeting Recording.mp4";
            dest.Text = Destination = @"C:\Users\helen\Desktop\New folder";
        }

        private void SourceButton_Click(object sender, RoutedEventArgs e)
        {
            CommonOpenFileDialog dialog = new CommonOpenFileDialog();
            if( dialog.ShowDialog() == CommonFileDialogResult.Ok)
            {
                Source = dialog.FileName;
                //MessageBox.Show(Source);  
                src.Text =Source;
            }
        }

        private void DestButton_Click_1(object sender, RoutedEventArgs e)
        {
            CommonOpenFileDialog dialog = new CommonOpenFileDialog();
            dialog.IsFolderPicker = true;   
            if (dialog.ShowDialog() == CommonFileDialogResult.Ok)
            {
                Destination = dialog.FileName;
                //MessageBox.Show(Source);
                dest.Text = Destination;
            }

        }

        private async void CopyButton_Click(object sender, RoutedEventArgs e)
        {
            string filename = Path.GetFileName(Source);
            string destinationPath = Path.Combine(Destination, filename);
            await CopyFileAsync(Source, destinationPath);
            MessageBox.Show("Complete!");
        }

        private Task CopyFileAsync(string src, string dest)
        {
            return Task.Run(() =>
            {
                File.Copy(src, dest, true);
                MessageBox.Show(File.ReadAllText(Source));
                string message = $"File path : {Source}\n" +
                $"Name file : {Path.GetFileName(Source)}\n" +
                $"Count word : {"menu"} - 5 ";
                MessageBox.Show(message);   
                Thread.Sleep(10000);
               
            });

        }
    }
}