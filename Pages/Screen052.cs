using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Forms;
using System.Windows.Forms.Integration;

namespace TheHealthLab4PC.Pages
{
    public partial class Screen052 : TheHealthLab4PC.Pages.DarkScreen
    {
        private MediaElement mediaElement;
        private ElementHost elementHost;
        private int currentVideoIndex = 0;
        private string[] videoFiles = {
            "/THH_kiosk_1_Landscape.mp4"           
        };


        public Screen052()
        {
            InitializeComponent();
        }
        public Screen052(MainForm caller) : base(caller)
        {
            InitializeComponent();

            MainCaller = caller;
            ScreenNo = 52;
            PrevScreenNo = -1;

            //_ = MainCaller.quantum.InputTotal();
        }

        private void Screen052_Load(object sender, EventArgs e)
        {
            InitializeMediaElement();
            PlayVideo(0);
            //_ = MainCaller.quantum.InputTotal(); // 측정시작을 미디어 호출 이후로 옮김

            _ = Task.Run(() => MainCaller.quantum.InputTotal()); // UI 스레드 방해 안 하도록 백그라운드 실행

        }

        private void InitializeMediaElement()
        {
            elementHost = new ElementHost();
            elementHost.Dock = DockStyle.Fill;


            mediaElement = new MediaElement();
            mediaElement.LoadedBehavior = MediaState.Manual;
            mediaElement.Stretch = System.Windows.Media.Stretch.UniformToFill;
            mediaElement.UnloadedBehavior = MediaState.Manual;

            mediaElement.MediaEnded += MediaElement_MediaEnded;

            elementHost.Child = mediaElement;
            this.Controls.Add(elementHost);

            elementHost.BringToFront();
        }

        private void PlayVideo(int index)
        {
            if (index < videoFiles.Length)
            {
                currentVideoIndex = index;

                try
                {
                    string basePath = AppContext.BaseDirectory;
                    string fullPath = Path.GetFullPath(basePath + videoFiles[index]);
                    mediaElement.Source = new Uri(fullPath, UriKind.Absolute);
                    mediaElement.Play();
                    elementHost.BringToFront();
                }
                catch (Exception ex)
                {

                }
            }
        }

        private void MediaElement_MediaEnded(object sender, System.Windows.RoutedEventArgs e)
        {
            this.Invoke(new Action(() =>
            {
                int nextIndex = currentVideoIndex + 1;

                if (nextIndex < videoFiles.Length)
                {
                    PlayVideo(nextIndex);
                }
                else
                {
                    MainCaller.InvokeChangeScreen(ScreenNo, 6);
                }
            }));
        }

    }
}
