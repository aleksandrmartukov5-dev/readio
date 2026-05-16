using System;
using System.Windows;
using NAudio.Wave;

namespace RadioFinal
{
    public partial class MainWindow : Window
    {
        private WaveOutEvent output = null;
        private MediaFoundationReader reader = null;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void playBtn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Останавливаем если уже играет
                if (output != null)
                {
                    output.Stop();
                    output.Dispose();
                }
                if (reader != null)
                {
                    reader.Dispose();
                }

                string url = urlBox.Text;
                reader = new MediaFoundationReader(url);
                output = new WaveOutEvent();
                output.Init(reader);
                output.Play();
                statusText.Text = "Играет";
            }
            catch (Exception ex)
            {
                statusText.Text = "Ошибка: " + ex.Message;
            }
        }

        private void stopBtn_Click(object sender, RoutedEventArgs e)
        {
            if (output != null)
            {
                output.Stop();
                output.Dispose();
                output = null;
            }
            if (reader != null)
            {
                reader.Dispose();
                reader = null;
            }
            statusText.Text = "Остановлено";
        }
    }
}