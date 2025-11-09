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

namespace WpfdzSuda
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        private Thread thread1, thread2, thread3;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void StartProgressBarBtn_Click(object sender, RoutedEventArgs e)
        {
            Thread thread = new Thread(() =>
            {
                for (int i = 0; i <= 100; i++)
                {
                    Thread.Sleep(50);
                    Dispatcher.Invoke(() => ProgressBar.Value = i);
                }
            });
            thread.IsBackground = true;
            thread.Start();
        }

        private void StartHighPriorityBtn_Click(object sender, RoutedEventArgs e)
        {
            Thread thread = new Thread(() =>
            {
                Thread.CurrentThread.Priority = ThreadPriority.Normal;

                for (int i = 0; i <= 100; i++)
                {
                    Thread.Sleep(100);
                    Dispatcher.Invoke(() => ProgressBar.Value = i);
                }

                Thread.CurrentThread.Priority = ThreadPriority.Highest;
            });
            thread.IsBackground = true;
            thread.Start();
        }

        private void UpdateUIWithoutDispatcherBtn_Click(object sender, RoutedEventArgs e)
        {
            Thread thread = new Thread(() =>
            {
                ProgressBar.Value = 50;
            });
            thread.IsBackground = true;
            thread.Start();
        }

        private void StartThreadsBtn_Click(object sender, RoutedEventArgs e)
        {
            thread1 = new Thread(() => CountAndUpdate(TextBlock1, "поток 1"))
            {
                Priority = ThreadPriority.Lowest
            };

            thread2 = new Thread(() => CountAndUpdate(TextBlock2, "поток 2"))
            {
                Priority = ThreadPriority.Normal
            };

            thread3 = new Thread(() => CountAndUpdate(TextBlock3, "поток 3"))
            {
                Priority = ThreadPriority.Highest
            };

            thread1.Start();
            thread2.Start();
            thread3.Start();

            thread1.Join();
            thread2.Join();
            thread3.Join();

            MessageBox.Show("Все потоки завершены");
        }

        private void CountAndUpdate(TextBlock textBlock, string name)
        {
            for (int i = 1; i <= 100; i++)
            {
                Thread.Sleep(100);
                int current = i;
                Dispatcher.Invoke(() =>
                {
                    textBlock.Text = $"{name}: {current}";
                });
            }
        }
    }
}