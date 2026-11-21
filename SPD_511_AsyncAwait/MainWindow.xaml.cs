using System.IO;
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

namespace SPD_511_AsyncAwait
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        static Random random = new Random();
        public MainWindow()
        {
            InitializeComponent();
        }

        private async void Button_Click(object sender, RoutedEventArgs e)
        {
            //Freeze
            //int value = RandomValue();
            // list.Items.Add(value);

            //Task<int> task = Task.Run(RandomValue);
            //task.Wait();//freeze
            //list.Items.Add(task.Result);//freeze
            //.........
            //async - allow method use await keyword
            //await - wait task without freeze
            //.......
            //.....
            //int value =  await  task;
            //list.Items.Add(value);
            //MessageBox.Show("Completed!");

            //int value = await RandomValueAsync();
            //list.Items.Add(value);
            list.Items.Add(await RandomValueAsync());

           // FileStream fs = new FileStream();
            

        }

        int RandomValue()
        {
            Thread.Sleep(random.Next(5000));
            //
            return random.Next(1000);
        }
        Task<int> RandomValueAsync()
        {
            return Task.Run(() =>
            {
                Thread.Sleep(random.Next(5000));
                //
                return random.Next(1000);
            });
           
        }
    }
}