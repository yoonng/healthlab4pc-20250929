using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;
using System.Security;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using TheHealthLab4PC.Pages;

namespace TheHealthLab4PC
{
    public class Quantum
    {
        private Process quantumProcess;
        private readonly string exePath;
        private readonly IntPtr carnaWindow;

        private const int DELAY = 50;

        [DllImport("user32.dll")]
        private static extern bool SetForegroundWindow(IntPtr hWnd);

        [DllImport("user32.dll")]
        private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

        [DllImport("user32.dll")]
        private static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

        [DllImport("user32.dll")]
        public static extern IntPtr FindWindowEx(IntPtr hWnd1, IntPtr hwndChildAfter, string lpsz1, string lpsz2);

        [DllImport("user32")]
        static extern IntPtr GetWindow(IntPtr hWnd, int wCmd);

        [DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hwnd, int wMsg, int wParam, string lParam);
        [DllImport("User32.dll")]
        public extern static int SendMessage(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);
        [DllImport("User32.dll")]
        public extern static int SendMessageW(IntPtr hWnd, uint uMsg, IntPtr wParam, IntPtr lParam);
        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool MoveWindow(IntPtr hWnd, int X, int Y, int nWidth, int nHeight, bool bRepaint);
        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags );
                
        private static readonly IntPtr HWND_TOP = new IntPtr(0);
        private const uint SWP_NOZORDER = 0x0004;  // Z순서 변경 안 함
        private const uint SWP_NOACTIVATE = 0x0010; // 포커스 안 줌

        private const int SW_RESTORE = 9;

        MainForm MainCaller = null;

        Point startPT;

        List<Point> clickPointList = null;

        System.Timers.Timer measureTimer = null;

        public Quantum(MainForm caller, string processName, string exePath)
        {
            MainCaller = caller;
            try
            {
                quantumProcess = Process.GetProcessesByName(processName).First();
            }
            catch
            {
                try
                {
                    quantumProcess = new Process();
                    quantumProcess.StartInfo.FileName = exePath;
                    quantumProcess.Start();

                    quantumProcess = Process.GetProcessesByName(processName).First();

                }
                catch
                {
                    MessageBox.Show($"프로세스 {processName}을(를) 찾지 못 했습니다.");
                    Environment.Exit(0);
                }


            }
            this.exePath = exePath;
            carnaWindow = (IntPtr)Process.GetCurrentProcess().MainWindowHandle;

            startPT.X = MainCaller.jsTool.GetINIValue("QUANTUM", "POSX", 0);
            MainCaller.jsTool.SetINIValue("QUANTUM", "POSX", startPT.X);
            startPT.Y = MainCaller.jsTool.GetINIValue("QUANTUM", "POSY", 0);
            MainCaller.jsTool.SetINIValue("QUANTUM", "POSY", startPT.Y);

            //MonitorUtils.PlaceTo(carnaWindow, 0);

            clickPointList = new List<Point>();
            /*
            clickPointList.Add(new Point(98, 53));   // 0.회원 관리
            clickPointList.Add(new Point(51, 975));   // 1.회원 추가
            clickPointList.Add(new Point(1044,382));   // 2.이름
            clickPointList.Add(new Point(1003, 408));   // 3.남
            clickPointList.Add(new Point(1163, 408));   // 4.여
            clickPointList.Add(new Point(1006, 440));   // 5.생일
            clickPointList.Add(new Point(1022, 470));   // 6.키
            clickPointList.Add(new Point(1217, 470));   // 7.몸무게
            clickPointList.Add(new Point(989, 763));   // 8.저장
            clickPointList.Add(new Point(164, 56));   // 9.양자측정
            clickPointList.Add(new Point(840, 848));   // 10.측정시작
            clickPointList.Add(new Point(860, 682));   // 11.측정시작 confirm

            clickPointList.Add(new Point(1116, 613));   // 12.측정완료확인
            clickPointList.Add(new Point(1274, 847));   // 13.보존
            clickPointList.Add(new Point(381, 1007));   // 14.보고서 수령
            clickPointList.Add(new Point(608, 1025));   // 15.보고서 보존
            clickPointList.Add(new Point(841, 501));   // 16.파일명
            //파일명 입력
            clickPointList.Add(new Point(1164, 497));   // 17.저장
            clickPointList.Add(new Point(983, 614));   // 18.백업완료
            clickPointList.Add(new Point(749, 1025));   // 19.되돌아가기
            clickPointList.Add(new Point(136, 158));   // 20.첫번째번호 클릭
            clickPointList.Add(new Point(548, 1005));   // 21.기록삭제
            clickPointList.Add(new Point(157, 978));   // 22.번호삭제
            clickPointList.Add(new Point(1023, 619));   // 23.예
            clickPointList.Add(new Point(37, 52));   // 24.홈페이지
            */
            clickPointList.Add(new Point(417, 48));   // 0.Dosier
            clickPointList.Add(new Point(45, 969));   // 1.Add
            clickPointList.Add(new Point(994, 381));   // 2.이름
            clickPointList.Add(new Point(981, 411));   // 3.남
            clickPointList.Add(new Point(1036, 411));   // 4.여
            clickPointList.Add(new Point(981, 440));   // 5.생일
            clickPointList.Add(new Point(982, 474));   // 6.키
            clickPointList.Add(new Point(1152, 474));   // 7.몸무게
            clickPointList.Add(new Point(981, 763));   // 8.저장
            clickPointList.Add(new Point(501, 49));   // 9.양자측정
            clickPointList.Add(new Point(720, 846));   // 10.측정시작
            clickPointList.Add(new Point(862, 690));   // 11.측정시작 confirm

            clickPointList.Add(new Point(1111, 617));   // 12.측정완료확인
            clickPointList.Add(new Point(1070, 849));   // 13.Save
            clickPointList.Add(new Point(0, 0));   // 14.보고서 수령
            clickPointList.Add(new Point(682, 1020));   // 15.Save Report(ZIP)
            clickPointList.Add(new Point(0, 0));   // 16.파일명
            //파일명 입력
            clickPointList.Add(new Point(0, 0));   // 17.저장
            clickPointList.Add(new Point(0, 0));   // 18.백업완료
            clickPointList.Add(new Point(1036, 1026));   // 19.되돌아가기
            clickPointList.Add(new Point(134, 137));   // 20.첫번째번호 클릭
            clickPointList.Add(new Point(0, 0));   // 21.기록삭제
            clickPointList.Add(new Point(157, 961));   // 22.번호삭제
            clickPointList.Add(new Point(997, 605));   // 23.예
            clickPointList.Add(new Point(337, 38));   // 24.홈페이지
        }
        

        /// <summary>
        /// 다른 프로그램의 창 위치와 크기를 변경 (Z순서 유지)
        /// </summary>
        public bool SetWindowBounds(IntPtr hWnd, int x, int y, int width, int height)
        {
            if (hWnd == IntPtr.Zero)
                return false;

            return SetWindowPos(hWnd, HWND_TOP, x, y, width, height, SWP_NOZORDER | SWP_NOACTIVATE);
        }

        private IntPtr GetWindow() => (IntPtr?)quantumProcess?.MainWindowHandle ?? IntPtr.Zero;
        public async Task Focus(int time)
        {
            var hWnd = this.GetWindow();
            // 최소화 되어 있으면 복원01047321518
            ShowWindow(hWnd, SW_RESTORE);
            
            // 화면 맨 앞 + Focus
            SetForegroundWindow(hWnd);
            await Task.Delay(time);
        }

        public IntPtr FindControl(IntPtr hwnd, int index)
        {
            IntPtr rtn = IntPtr.Zero;
            var child = GetWindow(hwnd, 5); // GW_CHILD = 5
            if (child != IntPtr.Zero){
                int i = 0;
                for (; child != IntPtr.Zero; child = GetWindow(child, 2)) //GW_HWNDNEXT = 2
                {
                    if (i == index)
                    {
                        rtn = child;
                    }
                    i++;
                }
            }

            return rtn;

        }
        public async Task InputTotal()
        {
            string phone = MainCaller.userData.Id;
            bool bMale;
            if (MainCaller.userData.Sex == "1")
                bMale = true;else
                bMale = false;

            string year = MainCaller.userData.Birthday.Substring(0, 4);
            string month = MainCaller.userData.Birthday.Substring(5, 2);
            string day = MainCaller.userData.Birthday.Substring(8, 2);

            int height = MainCaller.userData.Height;
            int weight = MainCaller.userData.Weight;

            await InputTotal(phone, bMale, year, month, day, height, weight);

        }
        public async Task TestClick()
        {
            await Focus(DELAY);

            MouseClicker.LeftClickAt(startPT, clickPointList[0]); // 회원 정보
            MouseClicker.LeftClickAt(startPT, clickPointList[0]); // 회원 정보
            Thread.Sleep(1000);
        }
        public async Task InputTotal(string phone, bool bMale, string year, string month, string day, int height, int weight)
        {
            var resultFiless = new DirectoryInfo(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments))
                .EnumerateFiles("*.zip", SearchOption.TopDirectoryOnly);
            foreach (var resultFiles in resultFiless)
            {
                resultFiles.Delete();
            }

            await Focus(DELAY);
            MouseClicker.LeftClickAt(startPT, clickPointList[0]); // 회원 정보
            Thread.Sleep(1000);
            
            MouseClicker.LeftClickAt(startPT, clickPointList[1]); // 추가
            Thread.Sleep(1000);

            
            MouseClicker.LeftClickAt(startPT, clickPointList[2]); // 이름
            Thread.Sleep(1000);
            MouseClicker.SendKeys(phone);
            
            if (bMale)
                MouseClicker.LeftClickAt(startPT, clickPointList[3]); // 남
            else
                MouseClicker.LeftClickAt(startPT, clickPointList[4]); // 여
            Thread.Sleep(1000);
            
            MouseClicker.LeftClickAt(startPT, clickPointList[5]); // 생일
            Thread.Sleep(1000);
            
            MouseClicker.SendKeys(year + "{RIGHT}" + month + "{RIGHT}" + day);
            
            MouseClicker.LeftClickAt(startPT, clickPointList[6]); // 신장
            Thread.Sleep(1000);
            MouseClicker.SendKeys("{DEL}" + Convert.ToString(height));           

            MouseClicker.LeftClickAt(startPT, clickPointList[7]); // 몸무게
            Thread.Sleep(1000);
            MouseClicker.SendKeys("{DEL}" + Convert.ToString(weight));

            MouseClicker.LeftClickAt(startPT, clickPointList[8]); // 저장
            Thread.Sleep(1000);

            MouseClicker.LeftClickAt(startPT, clickPointList[9]); // 양자측정
            Thread.Sleep(1000);

            MouseClicker.LeftClickAt(startPT, clickPointList[10]); // 측정시작
            Thread.Sleep(1000);

            MouseClicker.LeftClickAt(startPT, clickPointList[11]); // 측정시작 confirm
            Thread.Sleep(1000);

            // 별도의 함수로 이동후 6번에서 별도 호출
            //measureTimer = new System.Timers.Timer();
            //measureTimer.Interval = 120 * 1000; // 110초
            //measureTimer.Elapsed += MeasureTimer_Elapsed;
            //measureTimer.Enabled = true;
        }

        public async Task Call_Measure()
        {
            measureTimer = new System.Timers.Timer();
            measureTimer.Interval = 2 * 1000; // 110초
            //measureTimer.Elapsed += MeasureTimer_Elapsed;
            measureTimer.Elapsed += async (s, e) => await MeasureTimer_Elapsed();
            measureTimer.Enabled = true;
        }

        public void Kill()
        {
            quantumProcess?.Kill();
        }

        public void Revive()
        {
            quantumProcess = new Process();
            quantumProcess.StartInfo.FileName = this.exePath;
            quantumProcess.Start();
        }
        public async Task ReRun()
        {
            this.Kill();
            //await this.Click(1050, 10);
            Thread.Sleep(1000);
            //await this.Click(550, 1015);
            this.Revive();
        }

        //private async void MeasureTimer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        //{
        //    measureTimer.Enabled = false;

        //    await Focus(DELAY);  // Focus도 async 메서드라면 정상적으로 await
        //    MouseClicker.LeftClickAt(startPT, clickPointList[12]); // 측정완료 확인
        //    await Task.Delay(1000);

        //    MouseClicker.LeftClickAt(startPT, clickPointList[13]); // Save
        //    await Task.Delay(30000);

        //    //MouseClicker.LeftClickAt(startPT, clickPointList[14]); // 보고서 수령
        //    //await Task.Delay(7000);

        //    MouseClicker.LeftClickAt(startPT, clickPointList[15]); // Save Report(ZIP)
        //    await Task.Delay(3000);

        //    //MouseClicker.LeftClickAt(startPT, clickPointList[16]); // 파일명
        //    //await Task.Delay(1000);
        //    MouseClicker.SendKeys("{BACK}" + MainCaller.userData.Id + "{ENTER}"); // 파일명(휴대폰번호) 입력
        //    await Task.Delay(3000);

        //    //MouseClicker.LeftClickAt(startPT, clickPointList[17]); // 저장
        //    //await Task.Delay(5000);

        //    //MouseClicker.LeftClickAt(startPT, clickPointList[18]); // 백업완료
        //    //await Task.Delay(1000);

        //    MouseClicker.LeftClickAt(startPT, clickPointList[19]); // 되돌아가기
        //    await Task.Delay(1000);

        //    //MouseClicker.LeftClickAt(startPT, clickPointList[21]); // 기록삭제
        //    //await Task.Delay(1000);

        //    MouseClicker.LeftClickAt(startPT, clickPointList[20]); // 첫번째번호 클릭
        //    await Task.Delay(1000);

        //    MouseClicker.LeftClickAt(startPT, clickPointList[22]); // 삭제
        //    await Task.Delay(1000);

        //    MouseClicker.LeftClickAt(startPT, clickPointList[23]); // 예
        //    await Task.Delay(1000);

        //    MouseClicker.LeftClickAt(startPT, clickPointList[24]); // 홈페이지

        //    MainCaller.OnCompletedMeasure(52);
        //}

        private bool isMeasureRunning = false;

        private void MeasureTimer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            //measureTimer.Enabled = false;
            if (isMeasureRunning) return; // 이미 실행 중이면 무시
            isMeasureRunning = true;

            try
            {
                _ = Focus(DELAY);
                MouseClicker.LeftClickAt(startPT, clickPointList[12]); // 측정완료 확인
                Thread.Sleep(1000);

                MouseClicker.LeftClickAt(startPT, clickPointList[13]); // Save
                Thread.Sleep(30000);

                //MouseClicker.LeftClickAt(startPT, clickPointList[14]); // 보고서 수령
                //Thread.Sleep(7000);

                MouseClicker.LeftClickAt(startPT, clickPointList[15]); // Save Report(ZIP)
                Thread.Sleep(3000);

                //MouseClicker.LeftClickAt(startPT, clickPointList[16]); // 파일명
                //Thread.Sleep(1000);
                MouseClicker.SendKeys("{BACK}" + MainCaller.userData.Id + "{ENTER}"); // 파일명(휴대폰번호) 입력
                Thread.Sleep(3000);

                //MouseClicker.LeftClickAt(startPT, clickPointList[17]); // 저장
                //Thread.Sleep(5000);

                //MouseClicker.LeftClickAt(startPT, clickPointList[18]); // 백업완료
                //Thread.Sleep(1000);

                MouseClicker.LeftClickAt(startPT, clickPointList[19]); // 되돌아가기
                Thread.Sleep(1000);

                //MouseClicker.LeftClickAt(startPT, clickPointList[21]); // 기록삭제
                //Thread.Sleep(1000);

                MouseClicker.LeftClickAt(startPT, clickPointList[20]); // 첫번째번호 클릭
                Thread.Sleep(1000);

                MouseClicker.LeftClickAt(startPT, clickPointList[22]); // 삭제
                Thread.Sleep(1000);

                MouseClicker.LeftClickAt(startPT, clickPointList[23]); // 예
                Thread.Sleep(1000);

                MouseClicker.LeftClickAt(startPT, clickPointList[24]); // 홈페이지

                MainCaller.OnCompletedMeasure(52);
            }
            catch { }
            finally
            {
                // 이벤트 완료 후 다음 호출을 위해 플래그 해제
                isMeasureRunning = false;
            }
        }

        private async Task MeasureTimer_Elapsed()
        {
            if (isMeasureRunning) return;
            isMeasureRunning = true;

            try
            {
                await Focus(DELAY); // async 지원하면 await
                MouseClicker.LeftClickAt(startPT, clickPointList[12]);
                await Task.Delay(1000);

                MouseClicker.LeftClickAt(startPT, clickPointList[13]); // Save
                await Task.Delay(30000);

                MouseClicker.LeftClickAt(startPT, clickPointList[15]); // Save Report(ZIP)
                await Task.Delay(3000);

                MouseClicker.SendKeys("{BACK}" + MainCaller.userData.Id + "{ENTER}");
                await Task.Delay(3000);

                MouseClicker.LeftClickAt(startPT, clickPointList[19]); // 되돌아가기
                await Task.Delay(1000);

                MouseClicker.LeftClickAt(startPT, clickPointList[20]); // 첫번째번호 클릭
                await Task.Delay(1000);

                MouseClicker.LeftClickAt(startPT, clickPointList[22]); // 삭제
                await Task.Delay(1000);

                MouseClicker.LeftClickAt(startPT, clickPointList[23]); // 예
                await Task.Delay(1000);

                MouseClicker.LeftClickAt(startPT, clickPointList[24]); // 홈페이지

                // UI 스레드에서 이벤트 호출
                MainCaller.OnCompletedMeasure(52);
            }
            catch (Exception ex)
            {
                // 예외 로깅
                Console.WriteLine(ex);
            }
            finally
            {
                isMeasureRunning = false;
            }
        }

    }
}
