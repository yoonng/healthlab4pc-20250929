using JasonLib;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace TheHealthLab4PC
{
    public class AllpleAPI
    {
        private MainForm MianCaller = null;
        public string TestHostURL = "http://weecaretest.wingsnet.co.kr";
        public string RealHostURL = "";

        public string hostURL;
        private string macAddress = "";

        private bool _TestMode = false;
        public bool TestMode
        {
            get
            {
                return _TestMode;
            }
            set
            {
                _TestMode = value;
                if (_TestMode)
                    hostURL = TestHostURL;
                else
                    hostURL = RealHostURL;

                MianCaller.jsTool.SetINIValue("SERVER", "TESTMODE", _TestMode);
            }
        }

        public AllpleAPI(MainForm caller)
        {
            MianCaller = caller;

            RealHostURL = MianCaller.jsTool.GetINIValue("SERVER", "API_HOST", "https://weecare747.com");
            MianCaller.jsTool.SetINIValue("SERVER", "API_HOST", RealHostURL);
            
            _TestMode = MianCaller.jsTool.GetINIValue("SERVER", "TESTMODE", false);
            MianCaller.jsTool.SetINIValue("SERVER", "TESTMODE", _TestMode);

            if (_TestMode)
                hostURL = TestHostURL;
            else
                hostURL = RealHostURL;

            ServicePointManager.ServerCertificateValidationCallback = new System.Net.Security.RemoteCertificateValidationCallback(AcceptAllCertifications);
            ServicePointManager.Expect100Continue = true;
            ServicePointManager.DefaultConnectionLimit = 9999;
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

            macAddress = GetMacAddress();
        }
        public bool AcceptAllCertifications(object sender, System.Security.Cryptography.X509Certificates.X509Certificate certification, System.Security.Cryptography.X509Certificates.X509Chain chain, System.Net.Security.SslPolicyErrors sslPolicyErrors)
        {
            return true;
        }

        public string GetMacAddress()
        {
            string retMac = "";
            Dictionary<string, long> macAddress = new Dictionary<string, long>();
            foreach (NetworkInterface nic in NetworkInterface.GetAllNetworkInterfaces())
            {
                if (nic.OperationalStatus == OperationalStatus.Up)
                    macAddress[nic.GetPhysicalAddress().ToString()] = nic.GetIPStatistics().BytesSent + nic.GetIPStatistics().BytesReceived;
            }

            long maxValue = 0;
            foreach (KeyValuePair<string, long> pair in macAddress)
            {
                if (pair.Value > maxValue)
                {
                    retMac = pair.Key;
                    maxValue = pair.Value;
                }
            }

            return retMac;
        }

        /// <summary>
        /// 키오스크 검사결과 최종버전 체크
        /// </summary>
        /// <param name="phoneNo"></param>
        /// <returns></returns>
        public CheckDataDetail GetKIOSKResult(string phoneNo)
        {
            MianCaller.logger.dprintf(LOGLEVEL.LEVEL_INFO, "[API]GetKIOSKResult, PhoneNo={0}", phoneNo);
            String allpleAPIURL = String.Format("{0}/api/subspill.php", hostURL);

            HttpClient client = new HttpClient();
            HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, allpleAPIURL);

            Req_CheckResult reqData = new Req_CheckResult(phoneNo);
            string json = JsonConvert.SerializeObject(reqData);
            request.Content = new StringContent(json, Encoding.UTF8, "application/json");

            HttpResponseMessage response = null;

            try
            {
                // PostAsync 사용 (Send는 .NET 5.0 이상에서 사용 가능)
                response = client.PostAsync(allpleAPIURL, request.Content).Result;

                // 결과 읽기
                string result = response.Content.ReadAsStringAsync().Result;

                Res_CheckResult responseData = null;

                try
                {
                    responseData = JsonConvert.DeserializeObject<Res_CheckResult>(result);
                }
                catch (Exception ex)
                {
                    MianCaller.logger.dprintf(LOGLEVEL.LEVEL_ERROR, "[API]GetKIOSKResult, ErrorMsg = {0}", ex.Message);
                    responseData = null;
                }

                if (responseData != null)
                {
                    return responseData.data;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                MianCaller.logger.dprintf(LOGLEVEL.LEVEL_ERROR, "[API]GetKIOSKResult, HTTP Error = {0}", ex.Message);
                return null;
            }
            finally
            {
                if (response != null)
                    response.Dispose();
            }
        }

        public Matching_Data GetMatchingList(string phoneNo, string centerID)
        {
            MianCaller.logger.dprintf(LOGLEVEL.LEVEL_INFO, "[API]GetMatchingList, PhoneNo={0}, CenterID", phoneNo, centerID);

            String allpleAPIURL = String.Format("{0}/api/subspill.php", hostURL);

            HttpClient client = new HttpClient();
            HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, allpleAPIURL);

            Req_Matching reqData = new Req_Matching(phoneNo);
            reqData.cid = centerID; // 센터 ID 설정
            string json = JsonConvert.SerializeObject(reqData);
            request.Content = new StringContent(json, Encoding.UTF8, "application/json");

            HttpResponseMessage response = null;

            try
            {
                // PostAsync 사용 (Send는 .NET 5.0 이상에서 사용 가능)
                response = client.PostAsync(allpleAPIURL, request.Content).Result;

                // 결과 읽기
                string result = response.Content.ReadAsStringAsync().Result;

                Res_Matching responseData = null;

                try
                {
                    responseData = JsonConvert.DeserializeObject<Res_Matching>(result);
                }
                catch (Exception ex)
                {
                    MianCaller.logger.dprintf(LOGLEVEL.LEVEL_ERROR, "[API]GetMatchingList, ErrorMsg = {0}", ex.Message);
                    responseData = null;
                }

                if (responseData != null)
                {
                    return responseData.data;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                MianCaller.logger.dprintf(LOGLEVEL.LEVEL_ERROR, "[API]GetMatchingList, HTTP Error = {0}", ex.Message);
                return null;
            }
            finally
            {
                if (response != null)
                    response.Dispose();
            }
        }

        public List<SupplementInfo> GetAllSupplement()
        {
            MianCaller.logger.dprintf(LOGLEVEL.LEVEL_INFO, "[API]GetAllSupplement");
            String allpleAPIURL = String.Format("{0}/api/subspill.php", hostURL);

            HttpClient client = new HttpClient();
            HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, allpleAPIURL);

            Req_AllSupplement reqData = new Req_AllSupplement();
            string json = JsonConvert.SerializeObject(reqData);
            request.Content = new StringContent(json, Encoding.UTF8, "application/json");

            HttpResponseMessage response = null;

            try
            {
                // PostAsync 사용 (Send는 .NET 5.0 이상에서 사용 가능)
                response = client.PostAsync(allpleAPIURL, request.Content).Result;

                // 결과 읽기
                string result = response.Content.ReadAsStringAsync().Result;

                Res_AllSupplement responseData = null;

                try
                {
                    responseData = JsonConvert.DeserializeObject<Res_AllSupplement>(result);
                }
                catch (Exception ex)
                {
                    MianCaller.logger.dprintf(LOGLEVEL.LEVEL_ERROR, "[API]GetAllSupplement, ErrorMsg = {0}", ex.Message);
                    responseData = null;
                }

                if (responseData != null)
                {
                    return responseData.data;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                MianCaller.logger.dprintf(LOGLEVEL.LEVEL_ERROR, "[API]GetAllSupplement, HTTP Error = {0}", ex.Message);
                return null;
            }
            finally
            {
                if (response != null)
                    response.Dispose();
            }

            /*
            HttpResponseMessage response = client.Send(request);

            string result = response.Content.ReadAsStringAsync().Result;

            Res_AllSupplement responseData = null;

            try
            {
                responseData = JsonConvert.DeserializeObject<Res_AllSupplement>(result);
            }
            catch (Exception ex)
            {
                tools.dprintf(LOGLEVEL.LEVEL_ERROR, "[API]GetAllSupplement, ErrorMsg = {0}", ex.Message);
                responseData = null;
            }

            if (responseData != null)
            {
                return responseData.data;
            }
            else
                return null;
            */
        }

        /// <summary>
        /// 결제 결과 전송 및 영양제 구독 신청
        /// </summary>
        /// <param name="phoneNo"></param>
        /// <param name="centerID"></param>
        /// <param name="suplIDs"></param>
        /// <param name="price"></param>
        /// <returns></returns>
        public SubResult SendPaymentResult(string phoneNo, string centerID, string suplIDs, int price)
        {
            MianCaller.logger.dprintf(LOGLEVEL.LEVEL_INFO, "[API]SendPaymentResult, PhoneNo={0}, CenterID={1}, SuplIDs={2}, Price={3}", phoneNo, centerID, suplIDs, price);
            String allpleAPIURL = String.Format("{0}/api/subspill.php", hostURL);
            HttpClient client = new HttpClient();
            HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, allpleAPIURL);
            Req_PaymentResult reqData = new Req_PaymentResult(phoneNo, centerID, suplIDs, price);
            string json = JsonConvert.SerializeObject(reqData);
            request.Content = new StringContent(json, Encoding.UTF8, "application/json");

            HttpResponseMessage response = null;
            try
            {
                // PostAsync 사용 (Send는 .NET 5.0 이상에서 사용 가능)
                response = client.PostAsync(allpleAPIURL, request.Content).Result;

                // 결과 읽기
                string result = response.Content.ReadAsStringAsync().Result;

                Res_PaymentResult responseData = null;

                try
                {
                    responseData = JsonConvert.DeserializeObject<Res_PaymentResult>(result);
                }
                catch (Exception ex)
                {
                    MianCaller.logger.dprintf(LOGLEVEL.LEVEL_ERROR, "[API]SendPaymentResult, ErrorMsg = {0}", ex.Message);
                    responseData = null;
                }

                if (responseData != null)
                {
                    return responseData.data;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                MianCaller.logger.dprintf(LOGLEVEL.LEVEL_ERROR, "[API]SendPaymentResult, HTTP Error = {0}", ex.Message);
                return null;
            }
            finally
            {
                if (response != null)
                    response.Dispose();
            }
            /*
            HttpResponseMessage response = client.Send(request);
            string result = response.Content.ReadAsStringAsync().Result;
            Res_PaymentResult responseData = null;
            try
            {
                responseData = JsonConvert.DeserializeObject<Res_PaymentResult>(result);
            }
            catch (Exception ex)
            {
                tools.dprintf(LOGLEVEL.LEVEL_ERROR, "[API]SendPaymentResult, ErrorMsg = {0}", ex.Message);
                responseData = null;
            }
            if (responseData != null && responseData.data != null)
            {
                responseData.data.result = responseData.result; // 응답 결과를 data에 넣어줌
                return responseData.data;
            }
            else
                return null;
            */
        }

        /// <summary>
        /// 센터목록 조회
        /// </summary>
        /// <returns></returns>
        public List<CenterInfo> GetCenterList()
        {
            MianCaller.logger.dprintf(LOGLEVEL.LEVEL_INFO, "[API]GetCenterList");
            String allpleAPIURL = String.Format("{0}/api/pt_center.php", hostURL);
            HttpClient client = new HttpClient();
            HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, allpleAPIURL);
            Req_CenterList reqData = new Req_CenterList();
            string json = JsonConvert.SerializeObject(reqData);
            request.Content = new StringContent(json, Encoding.UTF8, "application/json");

            HttpResponseMessage response = null;
            try
            {
                // PostAsync 사용 (Send는 .NET 5.0 이상에서 사용 가능)
                response = client.PostAsync(allpleAPIURL, request.Content).Result;

                // 결과 읽기
                string result = response.Content.ReadAsStringAsync().Result;

                Res_CenterList responseData = null;

                try
                {
                    responseData = JsonConvert.DeserializeObject<Res_CenterList>(result);
                }
                catch (Exception ex)
                {
                    MianCaller.logger.dprintf(LOGLEVEL.LEVEL_ERROR, "[API]GetCenterList, ErrorMsg = {0}", ex.Message);
                    responseData = null;
                }

                if (responseData != null)
                {
                    return responseData.data;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                MianCaller.logger.dprintf(LOGLEVEL.LEVEL_ERROR, "[API]GetCenterList, HTTP Error = {0}", ex.Message);
                return null;
            }
            finally
            {
                if (response != null)
                    response.Dispose();
            }
            /*
            HttpResponseMessage response = client.Send(request);
            string result = response.Content.ReadAsStringAsync().Result;
            Res_CenterList responseData = null;
            try
            {
                responseData = JsonConvert.DeserializeObject<Res_CenterList>(result);
            }
            catch (Exception ex)
            {
                tools.dprintf(LOGLEVEL.LEVEL_ERROR, "[API]GetCenterList, ErrorMsg = {0}", ex.Message);
                responseData = null;
            }
            if (responseData != null)
            {
                return responseData.data;
            }
            else
                return null;
            */
        }

        /// <summary>
        /// 키오스크 업데이트 정보 확인
        /// </summary>
        /// <param name="currentVersion"></param>
        /// <param name="centerID"></param>
        /// <returns></returns>
        public KioskVersionInfo GetUpdateVersionInfo(string currentVersion, string centerID)
        {
            MianCaller.logger.dprintf(LOGLEVEL.LEVEL_INFO, "[API]GetUpdateVersionInfo, CurrentVersion={0}, CenterID={1}", currentVersion, centerID);
            String allpleAPIURL = String.Format("{0}/api/version.php", hostURL);
            HttpClient client = new HttpClient();
            HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, allpleAPIURL);
            Req_KioskVersionCheck reqData = new Req_KioskVersionCheck(currentVersion, centerID);
            string json = JsonConvert.SerializeObject(reqData);
            request.Content = new StringContent(json, Encoding.UTF8, "application/json");

            HttpResponseMessage response = null;
            try
            {
                // PostAsync 사용 (Send는 .NET 5.0 이상에서 사용 가능)
                response = client.PostAsync(allpleAPIURL, request.Content).Result;

                // 결과 읽기
                string result = response.Content.ReadAsStringAsync().Result;

                Res_KioskVersionCheck responseData = null;

                try
                {
                    responseData = JsonConvert.DeserializeObject<Res_KioskVersionCheck>(result);
                }
                catch (Exception ex)
                {
                    MianCaller.logger.dprintf(LOGLEVEL.LEVEL_ERROR, "[API]GetUpdateVersionInfo, ErrorMsg = {0}", ex.Message);
                    responseData = null;
                }

                if (responseData != null)
                {
                    return responseData.data;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                MianCaller.logger.dprintf(LOGLEVEL.LEVEL_ERROR, "[API]GetUpdateVersionInfo, HTTP Error = {0}", ex.Message);
                return null;
            }
            finally
            {
                if (response != null)
                    response.Dispose();
            }
            /*
            HttpResponseMessage response = client.Send(request);
            string result = response.Content.ReadAsStringAsync().Result;
            Res_KioskVersionCheck responseData = null;
            try
            {
                responseData = JsonConvert.DeserializeObject<Res_KioskVersionCheck>(result);
            }
            catch (Exception ex)
            {
                tools.dprintf(LOGLEVEL.LEVEL_ERROR, "[API]GetUpdateVersionInfo, ErrorMsg = {0}", ex.Message);
                responseData = null;
            }
            if (responseData != null && responseData.data != null)
            {
                return responseData.data;
            }
            else
                return null;
            */
        }

        /// <summary>
        /// 스트레스(맥파측정기) 검사결과 전송
        /// </summary>
        /// <param name="phoneNo"></param>
        /// <param name="jsonText"></param>
        /// <returns></returns>
        public bool SendStressResult(string phoneNo, string jsonText)
        {
            MianCaller.logger.dprintf(LOGLEVEL.LEVEL_INFO, "[API]SendStressResult, PhoneNo={0}", phoneNo);
            String allpleAPIURL = String.Format("{0}/kiosk/stress_result.php", hostURL);
            HttpClient client = new HttpClient();
            HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, allpleAPIURL);
            request.Content = new StringContent(jsonText, Encoding.UTF8, "application/json");
            HttpResponseMessage response = null;
            try
            {
                // PostAsync 사용 (Send는 .NET 5.0 이상에서 사용 가능)
                response = client.PostAsync(allpleAPIURL, request.Content).Result;

                // 결과 읽기
                string result = response.Content.ReadAsStringAsync().Result;

                Res_APICCommon responseData = null;

                try
                {
                    responseData = JsonConvert.DeserializeObject<Res_APICCommon>(result);
                }
                catch (Exception ex)
                {
                    MianCaller.logger.dprintf(LOGLEVEL.LEVEL_ERROR, "[API]SendStressResult, ErrorMsg = {0}", ex.Message);
                    responseData = null;
                }

                if (responseData != null)
                {
                    return responseData.result;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                MianCaller.logger.dprintf(LOGLEVEL.LEVEL_ERROR, "[API]SendStressResult, HTTP Error = {0}", ex.Message);
                return false;
            }
            finally
            {
                if (response != null)
                    response.Dispose();
            }
            /*
            HttpResponseMessage response = client.Send(request);
            string result = response.Content.ReadAsStringAsync().Result;
            Res_APICCommon responseData = null;
            try
            {
                responseData = JsonConvert.DeserializeObject<Res_APICCommon>(result);
            }
            catch (Exception ex)
            {
                tools.dprintf(LOGLEVEL.LEVEL_ERROR, "[API]SendStressResult, ErrorMsg = {0}", ex.Message);
                responseData = null;
            }
            if (responseData != null)
                return responseData.result;
            else
                return false;
            */
        }
        
        /// <summary>
        /// 사용자등록
        /// </summary>
        /// <param name="phoneNo"></param>
        /// <param name="birthday"></param>
        /// <param name="height"></param>
        /// <param name="weight"></param>
        /// <param name="sex"></param>
        /// <returns></returns>
        public bool RegUser(string phoneNo, string birthday, int height, int weight, string sex)
        {
            MianCaller.logger.dprintf(LOGLEVEL.LEVEL_INFO, "[API]RegUser, PhoneNo={0}", phoneNo);
            String allpleAPIURL = String.Format("{0}/kiosk/user.php", hostURL);
            HttpClient client = new HttpClient();
            HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, allpleAPIURL);

            RegUserData reqData = new RegUserData();
            reqData.id = phoneNo;
            reqData.birthday = birthday;
            reqData.height = Convert.ToString(height);
            reqData.weight = Convert.ToString(weight);
            reqData.sex = sex;

            string json = JsonConvert.SerializeObject(reqData);
            request.Content = new StringContent(json, Encoding.UTF8, "application/json");

            HttpResponseMessage response = null;
            try
            {
                // PostAsync 사용 (Send는 .NET 5.0 이상에서 사용 가능)
                response = client.PostAsync(allpleAPIURL, request.Content).Result;

                // 결과 읽기
                string result = response.Content.ReadAsStringAsync().Result;

                Res_APICCommon responseData = null;

                try
                {
                    responseData = JsonConvert.DeserializeObject<Res_APICCommon>(result);
                }
                catch (Exception ex)
                {
                    MianCaller.logger.dprintf(LOGLEVEL.LEVEL_ERROR, "[API]RegUser, ErrorMsg = {0}", ex.Message);
                    responseData = null;
                }

                if (responseData != null)
                {
                    return responseData.result;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                MianCaller.logger.dprintf(LOGLEVEL.LEVEL_ERROR, "[API]RegUser, HTTP Error = {0}", ex.Message);
                return false;
            }
            finally
            {
                if (response != null)
                    response.Dispose();
            }
            /*
            HttpResponseMessage response = client.Send(request);
            string result = response.Content.ReadAsStringAsync().Result;
            Res_APICCommon responseData = null;
            try
            {
                responseData = JsonConvert.DeserializeObject<Res_APICCommon>(result);
            }
            catch (Exception ex)
            {
                tools.dprintf(LOGLEVEL.LEVEL_ERROR, "[API]SendStressResult, ErrorMsg = {0}", ex.Message);
                responseData = null;
            }
            if (responseData != null)
                return responseData.result;
            else
                return false;
            */
        }

        /// <summary>
        /// 검사결과 등록
        /// </summary>        
        /// <returns></returns>
        public void SendMeasureResult(string jsonData)
        {
            MianCaller.logger.dprintf(LOGLEVEL.LEVEL_INFO, "[API]SendMeasureResult");
            String allpleAPIURL = String.Format("{0}/kiosk/result.php", hostURL);
            HttpClient client = new HttpClient();
            HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, allpleAPIURL);

            request.Content = new StringContent(jsonData, Encoding.UTF8, "application/json");

            HttpResponseMessage response = null;
            try
            {
                // PostAsync 사용 (Send는 .NET 5.0 이상에서 사용 가능)
                response = client.PostAsync(allpleAPIURL, request.Content).Result;

                // 결과 읽기
                string result = response.Content.ReadAsStringAsync().Result;

                Res_APICCommon responseData = null;

                try
                {
                    responseData = JsonConvert.DeserializeObject<Res_APICCommon>(result);
                }
                catch (Exception ex)
                {
                    MianCaller.logger.dprintf(LOGLEVEL.LEVEL_ERROR, "[API]SendMeasureResult, ErrorMsg = {0}", ex.Message);
                    responseData = null;
                }

                if (responseData != null)
                {
                    return;
                }
                else
                {
                    return;
                }
            }
            catch (Exception ex)
            {
                MianCaller.logger.dprintf(LOGLEVEL.LEVEL_ERROR, "[API]SendMeasureResult, HTTP Error = {0}", ex.Message);
                return;
            }
            finally
            {
                if (response != null)
                    response.Dispose();
            }
        }

        /// <summary>
        /// 결제 전 주문 생성 요청
        /// </summary>
        /// <param name="phoneNo"></param>
        /// <param name="centerID"></param>
        /// <param name="suplIDs"></param>
        /// <param name="price"></param>
        /// <returns></returns>
        public SubResult SendPreOrder(string phoneNo, string centerID, string suplIDs, int price)
        {
            MianCaller.logger.dprintf(LOGLEVEL.LEVEL_INFO, "[API]SendPreOrder, PhoneNo={0}, CenterID={1}, SuplIDs={2}, Price={3}", phoneNo, centerID, suplIDs, price);
            String allpleAPIURL = String.Format("{0}/api/subspill.php", hostURL);
            HttpClient client = new HttpClient();
            HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, allpleAPIURL);
            Req_PreOrder reqData = new Req_PreOrder(phoneNo, centerID, suplIDs, price);
            string json = JsonConvert.SerializeObject(reqData);
            request.Content = new StringContent(json, Encoding.UTF8, "application/json");

            HttpResponseMessage response = null;
            try
            {
                // PostAsync 사용 (Send는 .NET 5.0 이상에서 사용 가능)
                response = client.PostAsync(allpleAPIURL, request.Content).Result;

                // 결과 읽기
                string result = response.Content.ReadAsStringAsync().Result;

                Res_PreOrder responseData = null;

                try
                {
                    responseData = JsonConvert.DeserializeObject<Res_PreOrder>(result);
                }
                catch (Exception ex)
                {
                    MianCaller.logger.dprintf(LOGLEVEL.LEVEL_ERROR, "[API]SendPreOrder, ErrorMsg = {0}", ex.Message);
                    responseData = null;
                }

                if (responseData != null)
                {
                    return responseData.data;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                MianCaller.logger.dprintf(LOGLEVEL.LEVEL_ERROR, "[API]SendPreOrder, HTTP Error = {0}", ex.Message);
                return null;
            }
            finally
            {
                if (response != null)
                    response.Dispose();
            }
        }

    }

    #region 키오스크 검사결과 요청/응답
    /// <summary>
    /// 키오스크 검사결과 요청
    /// </summary>
    public class Req_CheckResult
    {
        public string command { get; set; }
        public string phone { get; set; }

        public Req_CheckResult()
        {
            command = "check_kiosk_result";
            phone = "";
        }
        public Req_CheckResult(string phoneNo)
        {
            command = "check_kiosk_result";
            phone = phoneNo;
        }
    }
    /// <summary>
    /// KIOSK 검사 결과 응답
    /// </summary>
    public class Res_CheckResult
    {
        /// <summary>
        /// 성공여부, yes | no
        /// </summary>
        public string success { get; set; }
        /// <summary>
        /// 결과 데이터 유무(yes, no)
        /// </summary>
        public string result { get; set; }
        /// <summary>
        /// 결과가 없는 경우에 대한 이유
        /// </summary>
        public string reason { get; set; }
        /// <summary>
        /// 검사결과 버전
        /// </summary>
        public CheckDataDetail data { get; set; }
    }

    public class CheckDataDetail
    {
        /// <summary>
        /// 검사결과 버전
        /// </summary>
        public string version { get; set; }
        public string birthday { get; set; }
        public string height { get; set; }
        public string weight { get; set; }
        public string sex { get; set; }
    }
    #endregion

    #region 영양제 요청/응답
    /// <summary>
    /// 영양제 요청
    /// </summary>
    public class Req_Matching
    {
        public string command { get; set; }
        public string phone { get; set; }
        public string cid { get; set; } // 센터 ID

        public Req_Matching()
        {
            command = "matching";
            phone = "";
            cid = "";
        }
        public Req_Matching(string phoneNo)
        {
            command = "matching";
            phone = phoneNo;
            cid = "";
        }
    }

    /// <summary>
    /// 영양제 리스트
    /// </summary>
    public class Matching_Data
    {
        public List<int> pills { get; set; }
        public List<string> risk { get; set; }
        public int is_cham { get; set; }
        public string TID { get; set; }
        public string cid { get; set; } // 센터 ID

        public string GetRecommendedPills()
        {
            if (pills == null || pills.Count == 0)
                return string.Empty;
            return string.Join(",", pills.Select(p => p.ToString()).ToArray());
        }
    }

    /// <summary>
    /// 영양제 응답
    /// </summary>
    public class Res_Matching
    {
        /// <summary>
        /// 성공여부, yes | no
        /// </summary>
        public string success { get; set; }
        /// <summary>
        /// 결과 데이터 유무(yes, no)
        /// </summary>
        public string result { get; set; }
        /// <summary>
        /// 결과가 없는 경우에 대한 이유
        /// </summary>
        public string reason { get; set; }
        /// <summary>
        /// 검사결과 버전
        /// </summary>
        public Matching_Data data { get; set; }
    }
    #endregion

    #region 영양제 전체 목록
    public class Req_AllSupplement
    {
        public string command { get; set; }
        public Req_AllSupplement()
        {
            command = "subs_pills";
        }
    }
    public class SupplementInfo
    {
        public string pi_id { get; set; }
        public string pi_code { get; set; }
        public string pi_name { get; set; }
        public string pi_drugs { get; set; }
        public string pi_efficacy { get; set; }
        public string pi_materials { get; set; }
        public string pi_img { get; set; }
        public string pi_img2 { get; set; }
        public string pi_category { get; set; }
        public string pi_priorty { get; set; }
        public string pi_datetime { get; set; }
        public string pi_img_url { get; set; }
    }

    public class Res_AllSupplement
    {
        public string success { get; set; }
        public string result { get; set; }
        public string reason { get; set; }
        public List<SupplementInfo> data { get; set; }
    }
    #endregion

    #region 결제결과 전송    
    public class Req_PaymentResult
    {
        // {
        // "command":"subs_order",
        // "mb_name":"최우성",
        // "mb_hp":"01026681223",
        // "cid":"W4",
        // "pi_ids":"2,11,18,30",
        // "recomm_ids":"2,11,18,30",
        // "period":"1",
        // "paid_price":"74700"
        // }

        public string command { get; set; }
        public string mb_name { get; set; }
        public string mb_hp { get; set; }
        public string cid { get; set; }
        /// <summary>
        /// 선택한영양제(,로 연결)
        /// </summary>
        public string pi_ids { get; set; }
        /// <summary>
        /// 추천영양제(,로 연결)
        /// </summary>
        public string recomm_ids { get; set; }
        /// <summary>
        /// 구독신청 개월 수(1,3,6,12)
        /// </summary>
        public string period { get; set; }
        /// <summary>
        /// 결제금액
        /// </summary>
        public string paid_price { get; set; }
        public Req_PaymentResult()
        {
            command = "subs_order";
            mb_name = "";
            mb_hp = "";
            cid = "0";
            pi_ids = "";
            recomm_ids = "";
            period = "";
            paid_price = "0";
        }
        public Req_PaymentResult(string pNo, string centerID, string suplIDs, int price)
        {
            command = "subs_order";
            mb_name = "";
            mb_hp = pNo;
            cid = centerID;
            if (suplIDs != null)
                pi_ids = suplIDs;
            else
                pi_ids = "";
            recomm_ids = pi_ids;
            period = "1";
            paid_price = Convert.ToString(price);
        }
    }

    public class SubResult
    {
        public string result { get; set; }
        public string result_msg { get; set; }
    }

    public class Res_PaymentResult
    {
        public string success { get; set; }
        public string result { get; set; }
        public string reason { get; set; }
        public SubResult data { get; set; } // 성공시 "ok" 반환
    }
    #endregion

    #region 결제 전 사전 전송    
    public class Req_PreOrder
    {
        // {
        // "command":"subs_order",
        // "mb_name":"최우성",
        // "mb_hp":"01026681223",
        // "cid":"W4",
        // "pi_ids":"2,11,18,30",
        // "recomm_ids":"2,11,18,30",
        // "period":"1",
        // "paid_price":"74700"
        // }

        public string command { get; set; }
        public string mb_name { get; set; }
        public string mb_hp { get; set; }
        public string cid { get; set; }
        /// <summary>
        /// 선택한영양제(,로 연결)
        /// </summary>
        public string pi_ids { get; set; }
        /// <summary>
        /// 추천영양제(,로 연결)
        /// </summary>
        public string recomm_ids { get; set; }
        /// <summary>
        /// 구독신청 개월 수(1,3,6,12)
        /// </summary>
        public string period { get; set; }
        /// <summary>
        /// 주문금액
        /// </summary>
        public string order_price { get; set; }
        public string pay_type { get; set; }
        public Req_PreOrder()
        {
            command = "subs_order_request";
            mb_name = "";
            mb_hp = "";
            cid = "0";
            pi_ids = "";
            recomm_ids = "";
            period = "1";
            order_price = "0";
            pay_type = "TM";
        }
        public Req_PreOrder(string pNo, string centerID, string suplIDs, int price)
        {
            command = "subs_order_request";
            mb_name = "";
            mb_hp = pNo;
            cid = centerID;
            if (suplIDs != null)
                pi_ids = suplIDs;
            else
                pi_ids = "";
            recomm_ids = pi_ids;
            period = "1";
            order_price = Convert.ToString(price);
            pay_type = "TM";
        }
    }

    public class Res_PreOrder
    {
        public string success { get; set; }
        public string result { get; set; }
        public string reason { get; set; }
        public SubResult data { get; set; } // 성공시 "ok" 반환
    }
    #endregion

    #region 센터 목록
    public class Req_CenterList
    {
        public string command { get; set; }
        public Req_CenterList()
        {
            command = "centerlist";
        }
    }

    public class CenterInfo
    {
        public string cid { get; set; } // 센터 ID
        public string cn_name { get; set; } // 센터 이름
        public string cn_addr { get; set; } // 센터 주소
        public string cn_group { get; set; } // 센터 그룹코드
        public string cn_group_name { get; set; } // 센터 그룹 이름 (예: "서울시", "경기도" 등)
        public string cn_status { get; set; } // 센터 상태

    }
    public class Res_CenterList
    {
        public string success { get; set; }
        public string result { get; set; }
        public string reason { get; set; }
        public List<CenterInfo> data { get; set; } // 성공시 센터 목록 반환
    }
    #endregion

    #region 사용자 등록
    public class  RegUserData
    {
        public string id { get; set; }
        public string birthday { get; set; }
        public string height { get; set; }
        public string weight { get; set; }
        public string sex { get; set; }
    }
    #endregion

    #region 키오스크 버전 체크
    public class Req_KioskVersionCheck
    {
        public string command { get; set; }
        public string current_version { get; set; } // 현재 키오스크 버전
        public string cid { get; set; } // 센터 ID
        public Req_KioskVersionCheck()
        {
            command = "kioskapp_version";
            current_version = "";
            cid = "";
        }
        public Req_KioskVersionCheck(string ver, string centerID)
        {
            command = "kioskapp_version";
            current_version = ver;
            cid = centerID; // 센터 ID 설정
        }
    }

    public class KioskMovInfo
    {
        public string km_ver { get; set; } // 버전
        public string km_type { get; set; } // 타입 (apk, mov 등)
        public string km_fileurl { get; set; } // 다운로드 URL
        public string km_filesize { get; set; } // 파일 크기
    }
    public class KioskVersionInfo
    {
        public string cid { get; set; } // 센터 ID
        public string target_version { get; set; } // 대상 버전
        public string downlink { get; set; } // 다운로드 링크
        public List<KioskMovInfo> mov { get; set; } // 동영상 정보 리스트

        public string GetDownloadLink(string typeName)
        {
            if (mov != null && mov.Count > 0)
            {
                foreach (var movInfo in mov)
                {
                    if (movInfo.km_type.Equals(typeName, StringComparison.OrdinalIgnoreCase))
                    {
                        return movInfo.km_fileurl; // 해당 타입의 동영상 다운로드 링크 반환
                    }
                }
            }
            return string.Empty;
        }
    }


    public class Res_KioskVersionCheck
    {
        public string success { get; set; }
        public string result { get; set; }
        public string reason { get; set; }
        public KioskVersionInfo data { get; set; } // 성공시 버전 정보 반환

        public Res_KioskVersionCheck()
        {
            success = "";
            result = "";
            reason = "";
            data = null;
        }
    }
    #endregion

    public class Res_APICCommon
    {
        public bool result { get; set; } // 성공 여부
        public string msg { get; set; } // 메시지
    }
}
