using JasonLib;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TheHealthLab4PC.Pages;
using TheHealthLab4PC.Parser;


namespace TheHealthLab4PC
{
    public partial class MainForm : Form
    {
        #region 공통 Util
        delegate void dprintfDelegate(LOGLEVEL level, string formatString, params object[] args);
        public Logger logger = null;
        public Tools jsTool = null;
        public string startupPath = "";
        #endregion

        Screen02 introForm = null;
        Screen03 screen03 = null;
        Screen041 screen041 = null;
        Screen042 screen042 = null;
        Screen043 screen043 = null;
        Screen044 screen044 = null;

        Screen051 screen051 = null;
        Screen052 screen052 = null;

        Screen06 screen06 = null;

        Screen0710 screen0710 = null;
        Screen07151 screen07151 = null;
        Screen0722 screen0722 = null;
        Screen0723 screen0723 = null;
        Screen071 screen071 = null;
        Screen072 screen072 = null;
        Screen073 screen073 = null;

        Screen08 screen08 = null;
        Screen081 screen081 = null;
        Screen082 screen082 = null;
        Screen083 screen083 = null;
        Screen084 screen084 = null;

        //public NICEPayCardReader nicePayCardReader = null;
        public string CardTerminalID = "";
        public string KIOSKID = "";
        public UserData userData = null;

        public AllpleAPI restAPI = null;
        public List<SupplementInfo> SupplementList = null;

        public Quantum quantum = null;

        public MainForm()
        {
            InitializeComponent();

            this.Load += MainForm_Load;

            this.Click += MainForm_Click;
            btnTestQuantum.Click += BtnTestQuantum_Click;
            btnTestParser.Click += BtnTestParser_Click;
        }

        

        private void BtnTestQuantum_Click(object sender, EventArgs e)
        {
            userData.Id = "01012345678";
            userData.Sex = "2"; // 남성
            userData.Birthday = "1990-10-15";
            userData.Height = 175;
            userData.Weight = 70;
            _ = quantum.TestClick();
        }

        //private void BtnTestApproval_Click(object sender, EventArgs e)
        //{
        //    ApprovalResult ar = nicePayCardReader.RequestCardApproval(CardTerminalID, 0, 1100, 0, 100);
        //}

        private void MainForm_Load(object sender, EventArgs e)
        {
            startupPath = Path.GetDirectoryName(Application.ExecutablePath);
            string logPath = Path.Combine(startupPath, "LOG");
            Directory.CreateDirectory(logPath);
            logger = new Logger(logPath);
            jsTool = new Tools(Application.ExecutablePath);

            this.Left = jsTool.GetINIValue("POSITION", "LEFT", 0);
            this.Top = jsTool.GetINIValue("POSITION", "TOP", 0);

            jsTool.SetINIValue("POSITION", "LEFT", (int)this.Left);
            jsTool.SetINIValue("POSITION", "TOP", (int)this.Top);

            // 카드단말기 ID 설정
            CardTerminalID = jsTool.GetINIValue("SYSTEM", "CATID", "8800010104");
            jsTool.SetINIValue("SYSTEM", "CATID", CardTerminalID);

            KIOSKID = jsTool.GetINIValue("SYSTEM", "KIOSKID", "W4");
            jsTool.SetINIValue("SYSTEM", "KIOSKID", KIOSKID);


            restAPI = new AllpleAPI(this);

            userData = new UserData();

            List<CenterInfo> cl = restAPI.GetCenterList(); // 센터 목록을 가져오기 위해 호출
            if (GetCenterInfo(cl, KIOSKID) == null)
            {
                logger.dprintf(LOGLEVEL.LEVEL_ERROR, "Center ID {0} is not registered in the center list.", KIOSKID);
                MessageBox.Show($"센터 ID {KIOSKID}가 센터 목록에 등록되어 있지 않습니다.\n관리자에게 문의하세요.", "오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Environment.Exit(1); // 프로그램 종료
            }

            Directory.CreateDirectory(Path.Combine(startupPath, "Supplement"));
            SupplementList = restAPI.GetAllSupplement();
            if (SupplementList != null)
            {
                BackgroundWorker bwDownload = new BackgroundWorker();
                bwDownload.DoWork += (s, ev) =>
                {
                    foreach (SupplementInfo info in SupplementList)
                    {
                        WebClient wc = new WebClient();
                        string downloadFilename = Path.Combine(startupPath, "Supplement", info.pi_img);
                        if (!File.Exists(downloadFilename))
                            wc.DownloadFile(info.pi_img_url, downloadFilename);
                    }
                };
                bwDownload.RunWorkerAsync();
            }

            //nicePayCardReader = new NICEPayCardReader();

            string qPath = jsTool.GetINIValue("SYSTEM", "QUANTUM_PATH", "C:\\Program Files (x86)\\good\\Electret.exe");
            jsTool.SetINIValue("SYSTEM", "QUANTUM_PATH", qPath);
            quantum = new Quantum(this, "Electret", qPath );
        }

        private CenterInfo GetCenterInfo(List<CenterInfo> list, string centerID)
        {
            if (list == null || list.Count == 0)
            {
                return null;}
            return list.FirstOrDefault(c => c.cid == centerID);
        }

        private void MainForm_Click(object sender, EventArgs e)
        {
            if(introForm == null)
                introForm = new Screen02(this);

            introForm.Show(this);
        }
        public void InvokeChangeScreen(int fromIndex, int toIndex)
        {
            if(this.InvokeRequired)
            {
                this.BeginInvoke(new Action(() => ChangeScreen(fromIndex, toIndex)));
            }
            else
            {
                ChangeScreen(fromIndex, toIndex);
            }
        }

        public void ChangeScreen(int fromIndex, int toIndex)
        {
            switch (fromIndex)
            {
                case 2:
                    introForm.Close();
                    introForm = null;                    
                    break;
                case 3:
                    screen03.Close();
                    screen03 = null;
                    break;
                case 41:
                    screen041.Close();
                    screen041 = null;
                    break;
                case 42:
                    screen042.Close();
                    screen042 = null;
                    break;
                case 43:
                    screen043.Close();
                    screen043 = null;
                    break;
                case 44:
                    screen044.Close();
                    screen044 = null;
                    break;
                case 51:
                    screen051.Close();
                    screen051 = null;
                    break;
                case 52:
                    if (screen052 != null)
                        screen052.Close();
                    screen052 = null;
                    break;

                case 6:
                    screen06.Close();
                    screen06 = null;
                    break;

                case 710:
                    screen0710.Close();
                    screen0710 = null;
                    break;
                case 7151:
                    screen07151.Close();
                    screen07151 = null;
                    break;
                case 722:
                    screen0722.Close();
                    screen0722 = null;
                    break;
                case 723:
                    screen0723.Close();
                    screen0723 = null;
                    break;
                case 71:
                    screen071.Close();
                    screen071 = null;
                    break;
                case 72:                    
                    screen072.Close();
                    screen072 = null;                    
                    break;
                case 73:
                    screen073.Close();
                    screen073 = null;
                    break;

                case 8:
                    screen08.Close();
                    screen08 = null;
                    break;

                case 81:
                    screen081.Close();
                    screen081 = null;
                    break;
                case 82:
                    screen082.Close();
                    screen082 = null;
                    break;
                case 83:
                    screen083.Close();
                    screen083 = null;
                    break;
                case 84:
                    screen084.Close();
                    screen084 = null;
                    break;
            }

            switch (toIndex)
            {
                case 3:
                    if (screen03 == null)
                        screen03 = new Screen03(this);
                    screen03.Show(this);
                    break;
                case 41:
                    if (screen041 == null)
                        screen041 = new Screen041(this);
                    screen041.Show(this);
                    break;
                case 42:
                    if (screen042 == null)
                        screen042 = new Screen042(this);
                    screen042.Show(this);
                    break;
                case 43:
                    if (screen043 == null)
                        screen043 = new Screen043(this);
                    screen043.Show(this);
                    break;
                case 44:
                    if (screen044 == null)
                        screen044 = new Screen044(this);
                    screen044.Show(this);
                    break;
                case 51:
                    if (screen051 == null)
                        screen051 = new Screen051(this);
                    screen051.Show(this);
                    break;
                case 52:
                    if (screen052 == null)
                        screen052 = new Screen052(this);
                    screen052.Show(this);
                    break;
                case 6:
                    if (screen06 == null)
                        screen06 = new Screen06(this);
                    screen06.Show(this);
                    break;
                case 710:
                    if (screen0710 == null)
                        screen0710 = new Screen0710(this);
                    screen0710.Show(this);
                    break;
                case 7151:
                    if (screen07151 == null)
                        screen07151 = new Screen07151(this);
                    screen07151.Show(this);
                    break;
                case 722:
                    if (screen0722 == null)
                        screen0722 = new Screen0722(this);
                    screen0722.Show(this);
                    break;
                case 723:
                    if (screen0723 == null)
                        screen0723 = new Screen0723(this);
                    screen0723.Show(this);
                    break;
                case 71:
                    if (screen071 == null)
                        screen071 = new Screen071(this);
                    screen071.Show(this);
                    break;
                case 72:
                    if (screen072 == null)
                        screen072 = new Screen072(this);
                    screen072.Show(this);
                    break;
                case 73:
                    if (screen073 == null)
                        screen073 = new Screen073(this);
                    screen073.Show(this);
                    break;

                case 8:
                    if (screen08 == null)
                        screen08 = new Screen08(this);
                    screen08.Show(this);
                    break;

                case 81:
                    if (screen081 == null)
                        screen081 = new Screen081(this);
                    screen081.Show(this);
                    break;
                case 82:
                    if (screen082 == null)
                        screen082 = new Screen082(this);
                    screen082.Show(this);
                    break;
                case 83:
                    if (screen083 == null)
                        screen083 = new Screen083(this);
                    screen083.Show(this);
                    break;
                case 84:
                    if (screen084 == null)
                        screen084 = new Screen084(this);
                    screen084.Show(this);
                    break;
            }
        }

        public void OnClosedScreen(int index)
        {
            switch(index)
            {
                case 3:
                    screen03 = null;
                    break;
                case 41:
                    screen041 = null;
                    break;
                case 42:
                    screen042 = null;
                    break;
                case 43:
                    screen043 = null;
                    break;
                case 44:
                    screen044 = null;
                    break;
                case 51:
                    screen051 = null;
                    break;
                case 52:
                    screen052 = null;
                    break;
                case 6:
                    screen06 = null;
                    break;
                case 7151:
                    screen07151 = null;
                    break;
                case 710:
                    screen0710 = null;
                    break;
                case 7222:
                    screen0722 = null;
                    break;
                case 723:
                    screen0723 = null;
                    break;
                case 71:
                    screen071 = null;
                    break;
                case 72:
                    screen072 = null;
                    break;
                case 73:
                    screen073 = null;
                    break;
            }
        }

        // 설문 결과를 모아두는 저장소
        private Dictionary<string, Doc> surveyDocs = new Dictionary<string, Doc>();

        /// <summary>
        /// 설문 결과를 메모리에 저장한다.
        /// </summary>
        /// <param name="screenCode">설문 화면 코드 (예: "100", "110")</param>
        /// <param name="title">설문 제목</param>
        /// <param name="fields">DocField 리스트</param>
        public void SaveSurveyResult(string screenCode, string title, List<DocField> fields)
        {
            if (string.IsNullOrWhiteSpace(screenCode))
                throw new ArgumentException("screenCode is required.");

            // Doc 객체 생성
            var doc = new Doc(title, fields);

            // 이미 같은 코드가 있으면 덮어쓰기 (마지막 입력 기준)
            surveyDocs[screenCode] = doc;
        }

        public void OnCompletedMeasure(int fromScreenNo)
        {
            _ = quantum.ReRun();
            //if (this.InvokeRequired)
            //{
            //    this.BeginInvoke(new Action(() => InvokeChangeScreen(fromScreenNo, 6)));
            //}
            //else
            //{
            //    InvokeChangeScreen(fromScreenNo, 6);
            //}

            var id = userData.Id;
            var dir = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            var zip = new FileInfo(Path.Combine(dir, $"{id}.zip"));
            
            if (!zip.Exists)
            {
                /*
                CheckDataDetail checkResult = restAPI.GetKIOSKResult(userData.Id);
                if (checkResult != null)
                {
                    //검사 결과 저장
                }
                */                
                return;
            }

            #region 검사결과 서버 전송
            var parser = new ResultParser(zip.FullName);
            Result result = parser.ParseSync();

            //var resultData = new ResultData
            //{
            //    id = userData.Id,
            //    cid = KIOSKID,
            //    info = result.Info,
            //    docs = result.Docs.ToDictionary(p => ((int)p.Key).ToString(), p => p.Value),
            //};

            // 기존 Docs를 수정 불가하므로 새로운 Dictionary로 복사
            var mergedDocs = result.Docs.ToDictionary(p => p.Key, p => p.Value);

            // 설문 데이터 추가 (덮어쓰기 가능)
            foreach (var kvp in surveyDocs)
            {
                if (int.TryParse(kvp.Key, out var code))
                {
                    mergedDocs[(ResultType)code] = kvp.Value;
                }
            }

            var resultData = new ResultData
            {
                id = userData.Id,
                cid = KIOSKID,
                info = result.Info,
                // 병합한 딕셔너리 사용
                docs = mergedDocs.ToDictionary(p => ((int)p.Key).ToString(), p => p.Value),
            };

            restAPI.SendMeasureResult(resultData.ToJSON());
            #endregion

            try
            {
                zip.Delete();
            }
            catch(Exception ex)
            {
                //logger.dprintf(LOGLEVEL.LEVEL_ERROR, "Failed to delete zip file {0}: {1}", zip.FullName, ex.Message);
            }
        }
        private void BtnTestParser_Click(object sender, EventArgs e)
        {
            var dir = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            var zip = new FileInfo(Path.Combine(dir, "01020146779.zip"));

            var parser = new ResultParser(zip.FullName);
            Result result = parser.ParseSync();
                        

            var resultData = new ResultData
            {
                id = "01020146779",
                cid = KIOSKID,
                info = result.Info,
                docs = result.Docs.ToDictionary(p => ((int)p.Key).ToString(), p => p.Value),
            };

            restAPI.SendMeasureResult(resultData.ToJSON());
        }
    }

    public class UserData
    {
        public string Id { get; set; }
        public string Mb_id { get; set; }
        public string Birthday { get; set; }
        public int Height { get; set; }
        public int Weight { get; set; }
        public string Recomm_ids { get; set; }
        public string Pi_ids { get; set; }
        public int Period { get; set; }
        public int Paid_price { get; set; }
        public string ZipCode { get; set; }
        public string UpperAddrName { get; set; }
        public string MiddleAddrName { get; set; }
        public string LowerAddrName { get; set; }
        public string AddressName { get; set; }
        public string Tid { get; set; }
        public string PAuthNo { get; set; }
        public string PTranDate { get; set; }
        public string PHalbu { get; set; }
        public string PCardno { get; set; }
        public string PIssueCard { get; set; }
        /// <summary>
        /// 서명 데이터. 서명 패드에서 서명한 후 Base64로 인코딩된 문자열을 저장합니다.
        /// </summary>
        public string PSignData { get; set; }
        /// <summary>
        /// 성별 정보. "1" 또는 "2"
        /// </summary>
        public string Sex { get; set; }
        public string PulseResult { get; set; } // 심박수 측정 결과 JSON

        public void Clear()
        {
            this.Id = null;
            this.Mb_id = null;
            this.Birthday = null;
            this.Height = 0;
            this.Weight = 0;
            this.Recomm_ids = null;
            this.Pi_ids = null;
            this.Period = 0;
            this.Paid_price = 0;
            this.ZipCode = null;
            this.UpperAddrName = null;
            this.MiddleAddrName = null;
            this.LowerAddrName = null;
            this.AddressName = null;
            this.Tid = null;
            this.PAuthNo = null;
            this.PTranDate = null;
            this.PHalbu = null;
            this.PCardno = null;
            this.PIssueCard = null;

            this.PSignData = ""; // 서명 데이터 초기화
            this.Sex = "1"; // 성별 초기화 (기본값: 남성)
            this.PulseResult = "";
        }

        public string GetSummary()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"ID: {Id}");
            sb.AppendLine($"생년월일: {Birthday}");
            sb.AppendLine($"성별: {Sex}");
            sb.AppendLine($"키: {Height}");
            sb.AppendLine($"몸무게: {Weight}");
            sb.AppendLine($"Mb_id: {Mb_id}");

            return sb.ToString();
        }
    }
}
