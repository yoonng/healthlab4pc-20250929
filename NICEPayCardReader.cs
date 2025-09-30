using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace TheHealthLab4PC
{
    public class NICEPayCardReader
    {
        #region Define DLL functions
        /// <summary>
        /// 기능요청 함수
        /// </summary>
        /// <param name="_pReqBuf"></param>
        /// <param name="_lReqBufLen"></param>
        /// <param name="_pResBuf"></param>
        /// <param name="_lMinTimeOut"></param>
        /// <returns>
        /// 1 : 정상 응답전문 길이(4) + 응답전문
        /// 0 : 오류응답전문 길이 4) + 오류응답전문
        /// -1 : 오류 메시지 없음
        /// </returns>
        [DllImport("JTPosSeqDmDll.dll")]
        private static extern int FN_JTDMABLITY(
            byte[] _pReqBuf,
            int _lReqBufLen,
             byte[] _pResBuf,
            //[MarshalAs(UnmanagedType.LPStr)]StringBuilder _pResBuf,
            int _lMinTimeOut
        );

        /// <summary>
        /// 승인처리 함수
        /// </summary>
        /// <param name="_pReqBuf"></param>
        /// <param name="_lReqBufLen"></param>
        /// <param name="_pResBuf"></param>
        /// <param name="_lMinTimeOut"></param>
        /// <returns>
        /// 1 : 정상 응답전문 길이(4) + 응답전문
        /// 0 : 오류응답전문 길이 4) + 오류응답전문
        /// -1 : 오류 메시지 없음
        /// </returns>
        [DllImport("JTPosSeqDmDll.dll")]
        private static extern int FN_JTDMAUTHREQ(
           byte[] _pReqBuf,
           int _lReqBufLen,
           byte[] _pResBuf,
           //[MarshalAs(UnmanagedType.LPStr)]StringBuilder _pResBuf,
           int _lMinTimeOut
       );
        #endregion

        int g_iPOSseq = 1; //POS 시퀀스 번호

        /// <summary>
        /// 생성자
        /// </summary>
        /// <param name="caller"></param>
        public NICEPayCardReader()
        {
            //CheckForIllegalCrossThreadCalls = false; //크로스 스레드 사용을 위해 FALSE
            //Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        }

        /// <summary>
        /// 단말기 인증을 한다.
        /// </summary>
        /// <param name="businessNo">사업자등록번호</param>
        /// <param name="terminalNo">단말기 번호</param>
        /// <returns></returns>
        public ApprovalResult AuthTerminal(string businessNo, string terminalNo)
        {
            return null;
        }

        /// <summary>
        /// 현금영수증 발급(식별번호 입력)
        /// </summary>
        /// <param name="terminalNo"></param>
        /// <param name="tradeType">1:소비자 2:사업자 3:자진발급</param>
        /// <param name="amount">금액</param>
        /// <param name="serviceCharge">봉사료</param>
        /// <param name="vat">부가세</param>
        /// <param name="recogNo">식별번호(소비자 : 전화번호, 사업자 : 사업자등록번호)</param>
        /// <param name="reservedData"></param>
        /// <returns></returns>
        public ApprovalResult RequestCashApproval(string terminalNo, int tradeType, int amount, int serviceCharge, int vat, string recogNo, string reservedData = "")
        {
            return new ApprovalResult();
        }

        /// <summary>
        /// 현금영수증 취소(식별번호 입력)
        /// </summary>
        /// <param name="terminalNo"></param>
        /// <param name="tradeType">1:소비자 2:사업자 3:자진발급</param>
        /// <param name="amount">금액</param>
        /// <param name="serviceCharge">봉사료</param>
        /// <param name="vat">부가세</param>
        /// <param name="approvalDate">발급일자</param>
        /// <param name="approvalNo">발급번호</param>
        /// <param name="recogNo">식별번호(소비자 : 전화번호, 사업자 : 사업자등록번호)</param>
        /// <param name="reservedData"></param>
        /// <returns></returns>
        public ApprovalResult RequestCashCancel(string terminalNo, int tradeType, int amount, int serviceCharge, int vat, DateTime approvalDate, string approvalNo, string recogNo, string reservedData = "")
        {
            return new ApprovalResult();
        }

        /// <summary>
        /// 카드 승인을 요청하고 결과를 리턴한다.
        /// </summary>
        /// <param name="terminalNo">단말기 번호</param>
        /// <param name="monthly">할부개월수</param>
        /// <param name="amount">거래금액(세금, 봉사료 제외)</param>
        /// <param name="serviceCharge">봉사료</param>
        /// <param name="vat">VAT</param>
        /// <param name="reservedData">Reserved Code</param>
        /// <returns>승인 결과</returns>
        public ApprovalResult RequestCardApproval(string terminalNo, int monthly, int amount, int serviceCharge, int vat, string reservedData = "", string signData = "")
        {
            ApprovalResult ar = ReqApprovalCard(terminalNo, amount, vat, serviceCharge);

            return ar;
        }
        /// <summary>
        /// 카드 취소를 요청하고 결과를 리턴한다.
        /// </summary>
        /// <param name="terminalNo">CatID</param>
        /// <param name="monthly"></param>
        /// <param name="amount">거래금액(세금, 봉사료 제외)</param>
        /// <param name="serviceCharge">봉사료</param>
        /// <param name="vat">세금</param>
        /// <param name="approvalDate"></param>
        /// <param name="approvalNo"></param>
        /// <param name="reservedData"></param>
        /// <returns></returns>
        public ApprovalResult RequestCancelApproval(string terminalNo, int monthly, int amount, int serviceCharge, int vat, DateTime approvalDate, string approvalNo, string reservedData = "")
        {
            ApprovalResult ar = ReqCancelCard(terminalNo, approvalDate.ToString("yyMMddHHmmss"), approvalNo, reservedData, amount, vat, serviceCharge);
            return ar;
        }

        /// <summary>
        /// 카드결제요청
        /// </summary>
        /// <param name="terminalNo">CatID</param>
        /// <param name="amount">거래금액(세금, 봉사료 제외)</param>
        /// <param name="tax">세금</param>
        /// <param name="service">봉사료</param>
        /// <returns></returns>
        private ApprovalResult ReqApprovalCard(string terminalNo, int amount, int tax, int service)
        {
            StringBuilder strReq = new StringBuilder(2048);
            strReq.Clear();

            //헤더 정보
            strReq = SetHeaderData(true, terminalNo);
            //카드리더기
            strReq.Append((char)0x20);

            strReq.Append(string.Empty.PadRight(100));

            //할부개월
            strReq.Append("00");

            //거래금액(세금, 봉사료 제외)
            strReq.Append(Convert.ToString(amount).PadLeft(9, '0'));
            //세금
            strReq.Append(Convert.ToString(tax).PadLeft(9, '0'));
            //봉사료
            strReq.Append(Convert.ToString(service).PadLeft(9, '0'));

            //통화코드
            strReq.Append("KRW");

            //카드승인
            strReq.Append(string.Empty.PadRight(6));
            strReq.Append(string.Empty.PadRight(12));
            strReq.Append(string.Empty.PadRight(12));

            //폴백 정보
            strReq.Append(string.Empty.PadRight(3));
            //결제코드
            strReq.Append(string.Empty.PadRight(2));
            //서비스코드
            strReq.Append(string.Empty.PadRight(8));
            //비과세 금액
            strReq.Append(string.Format("{0:D9}", 0));
            //비밀번호
            strReq.Append(string.Empty.PadRight(18));
            //주유정보
            strReq.Append(string.Empty.PadRight(24));
            //하위사업자번호
            strReq.Append(string.Empty.PadRight(10));
            //POS시리얼 번호(16자리)
            strReq.Append("JTPOSDM16011E278");
            //부가정보 1
            strReq.Append(string.Empty.PadRight(32));
            //부가정보 2
            strReq.Append(string.Empty.PadRight(128));
            //Reserved
            strReq.Append(string.Empty.PadRight(64));

            //서명 미처리
            strReq.Append("N");

            //CR
            strReq.Append((char)0x0d);

            byte[] bReq = new byte[2048];
            byte[] bRes = new byte[2048];
            bReq.Initialize();
            bRes.Initialize();

            bReq = Encoding.ASCII.GetBytes(strReq.ToString());

            long lResult = FN_JTDMAUTHREQ(bReq, bReq.Length, bRes, 1);

            //SetResData(bRes);
            ApprovalResult ret = null;
            string strTemp = Encoding.GetEncoding(949).GetString(bRes);
            if (lResult == 1)
            {
                //승인 : 0210        취소: 0430
                ret = new ApprovalResult(strTemp, amount, tax, service);
                /*
                1115
                1010100493
                000125551905
                0001110011
                0001N62504
                0258#####NPI-6001001JTTPAYDAEMON
                2111250619175557     
                S           정상 S ’’, 에러 E
                0000
                99558590    [승인번호]
                250619175558[승인일시]
                517013254525[VAN고유번호]
                00919896837 [거래고유번호]   
                0310
                하나카드            
                0300
                외환카드            
                CP
                
                Y
                Y                                                                                                                00                                                                                                                                                                                                                41190580*********                                                                                                                                                                           0024MDAxMgCyXNzmfoHB1TAwAA==                                                                                                                                                                                                                                                                                                                                                                                    

                */

                //TB_RES.Text = Encoding.GetEncoding(949).GetString(bRes);
                return ret;
                /*
                if (strTemp[99] == 'E')
                {
                    return;
                }

                if (strTemp.ToString().Substring(100, 4) == "0000")
                {
                    TB_AUTHNO.Text = strTemp.ToString().Substring(104, 12);
                    TB_AUTHDATE.Text = strTemp.ToString().Substring(116, 12);
                    TB_ORGNO.Text = strTemp.ToString().Substring(128, 12);
                }
                */
            }
            else
            {
                ret = new ApprovalResult();
                ret.ReqCode = "1010";
                int nSize = Convert.ToInt32(strTemp.ToString().Substring(0, 4));
                ret.ResponseCode = strTemp.ToString().Substring(4, 4);
                ret.Message1 = strTemp.ToString().Substring(8, nSize - 11).Trim();
            }
            return ret;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dtApproval">250619170838</param>
        /// <param name="approvalNo">99838375    </param>
        /// 517013254467
        /// <param name="amount"></param>
        /// <param name="tax"></param>
        /// <param name="service"></param>
        private ApprovalResult ReqCancelCard(string terminalNo, string dtApproval, string approvalNo, string uniqueCode, int amount, int tax, int service)
        {
            StringBuilder strReq = new StringBuilder(2048);
            strReq.Clear();

            //헤더 정보
            strReq = SetHeaderData(false, terminalNo);
            //카드리더기
            strReq.Append((char)0x20);

            strReq.Append(string.Empty.PadRight(100));

            //할부개월
            strReq.Append("00");

            //거래금약
            strReq.Append(Convert.ToString(amount).PadLeft(9, '0'));
            //세금
            strReq.Append(Convert.ToString(tax).PadLeft(9, '0'));
            //봉사료
            strReq.Append(Convert.ToString(service).PadLeft(9, '0'));

            //통화코드
            strReq.Append("KRW");

            //카드승인
            strReq.Append(dtApproval.ToString().Substring(0, 6).PadRight(6));
            strReq.Append(approvalNo.PadRight(12));
            strReq.Append(uniqueCode.PadRight(12));

            //폴백 정보
            strReq.Append(string.Empty.PadRight(3));
            //결제코드
            strReq.Append(string.Empty.PadRight(2));
            //서비스코드
            strReq.Append(string.Empty.PadRight(8));
            //비과세 금액
            strReq.Append(string.Format("{0:D9}", 0));
            //비밀번호
            strReq.Append(string.Empty.PadRight(18));
            //주유정보
            strReq.Append(string.Empty.PadRight(24));
            //하위사업자번호
            strReq.Append(string.Empty.PadRight(10));
            //POS시리얼 번호
            strReq.Append("JTPOSDM16011E278");
            //부가정보 1
            strReq.Append(string.Empty.PadRight(32));
            //부가정보 2
            strReq.Append(string.Empty.PadRight(128));
            //Reserved
            strReq.Append(string.Empty.PadRight(64));

            //서명 미처리
            strReq.Append("N");

            //CR
            strReq.Append((char)0x0d);

            byte[] bReq = new byte[2048];
            byte[] bRes = new byte[2048];
            bReq.Initialize();
            bRes.Initialize();

            bReq = Encoding.ASCII.GetBytes(strReq.ToString());

            long lResult = FN_JTDMAUTHREQ(bReq, bReq.Length, bRes, 1);

            ApprovalResult ret = null;
            string strTemp = Encoding.GetEncoding(949).GetString(bRes);
            if (lResult == 1)
            {
                //승인 : 0210        취소: 0430
                ret = new ApprovalResult(strTemp, amount, tax, service);
                /*
                if (strTemp[99] == 'E')
                {
                    return;
                }

                if (strTemp.ToString().Substring(100, 4) == "0000")
                {
                    TB_AUTHNO.Text = strTemp.ToString().Substring(104, 12);
                    TB_AUTHDATE.Text = strTemp.ToString().Substring(116, 12);
                    TB_ORGNO.Text = strTemp.ToString().Substring(128, 12);
                }
                */
                //TB_RES.Text = Encoding.GetEncoding(949).GetString(bRes);
                return ret;
            }
            else
            {
                ret = new ApprovalResult();
                ret.ReqCode = "1050";
                int nSize = Convert.ToInt32(strTemp.ToString().Substring(0, 4));
                ret.ResponseCode = strTemp.ToString().Substring(4, 4);
                ret.Message1 = strTemp.ToString().Substring(8, nSize - 11).Trim();
            }
            return ret;

            return null;
        }

        /// <summary>
        /// 카드 승인을 중지한다.
        /// </summary>
        public void RequestStopApproval()
        {
            //SpcnVirtualPosStopProcess(0);
            //REQ_STOP();
        }

        /// <summary>
        /// 서명을 요청한다.
        /// </summary>
        public int RequestSign(ref byte[] signData)
        {
            //return REQ_SIGNDATA(signData);
            return 0;
        }

        private StringBuilder SetHeaderData(bool bApproval, string tid)
        {
            StringBuilder _Header = new StringBuilder(38);
            string strTime = DateTime.Now.ToString("yymmddhhmmss");
            string strPOS = DateTime.Now.ToString("yymmddhh") + string.Format("{0:D4}", g_iPOSseq);

            //전문 종류
            if (bApproval)
                _Header.Append("1010");
            else
                _Header.Append("1050");


            //TID
            _Header.Append(tid);
            //전문 관리 번호(주문번호)
            _Header.Append(strPOS);
            //전문 생성 일자
            _Header.Append(strTime);

            g_iPOSseq++;

            if (g_iPOSseq > 9999)
                g_iPOSseq = 1; //시퀀스 번호 초기화 

            return _Header;
        }
    }

    public class ApprovalResult
    {
        /// <summary>
        /// 전문종류 승인 : 0210        취소: 0430
        /// </summary>
        public string ReqCode { get; set; }
        /// <summary>
        /// 거래구분 신용 신용 망상취소 : 10    현금영수증: 21 은련 QuickPass : QP(영수증 출력시 Qui ckPass 출력 필요 )
        /// </summary>
        public string TradeType { get; set; }
        /// <summary>
        /// 단말기번호
        /// </summary>
        public string TerminalNo { get; set; }
        /// <summary>
        /// 응답코드 정상: 0000
        /// </summary>
        public string ResponseCode { get; set; }
        /// <summary>
        /// POS ENTRY MODE
        /// </summary>
        public string POS_EntryMode { get; set; }
        /// <summary>
        /// 카드번호
        /// </summary>
        public string CardNo { get; set; }
        /// <summary>
        /// 승인일자
        /// </summary>
        public string ApprovalDate { get; set; }
        /// <summary>
        /// 승인번호
        /// </summary>
        public string ApprovalNo { get; set; }
        /// <summary>
        /// 발급사명
        /// </summary>
        public string Issuer { get; set; }
        /// <summary>
        /// 발급사코드
        /// </summary>
        public string IssuerCode { get; set; }
        /// <summary>
        /// 매입사명
        /// </summary>
        public string Buyer { get; set; }
        /// <summary>
        /// 매입사코드
        /// </summary>
        public string BuyerCode { get; set; }
        /// <summary>
        /// 가맹점번호
        /// </summary>
        public string StoreNo { get; set; }
        /// <summary>
        /// 전송구분
        /// </summary>
        public string TransmissionType { get; set; }
        /// <summary>
        /// 메시지1
        /// </summary>
        public string Message1 { get; set; }
        /// <summary>
        /// 메시지2
        /// </summary>
        public string Message2 { get; set; }
        /// <summary>
        /// 메시지3
        /// </summary>
        public string Message3 { get; set; }
        /// <summary>
        /// 메시지4
        /// </summary>
        public string Message4 { get; set; }
        /// <summary>
        /// Reserved
        /// </summary>
        public string Reserved { get; set; }

        /// <summary>
        /// 사업자번호
        /// </summary>
        public string BusinessNo { get; set; }
        /// <summary>
        /// 사맹점이름
        /// </summary>
        public string StoreName { get; set; }
        /// <summary>
        /// 대표자이름
        /// </summary>
        public string OwnerName { get; set; }
        /// <summary>
        /// 가맹점 전화
        /// </summary>
        public string StoreTel { get; set; }
        /// <summary>
        /// 가맹점 주소
        /// </summary>
        public string StoreAddress { get; set; }

        //////////////////////////////////////////////////////////
        /// 2024.11월 추가

        /// <summary>
        /// 거래금액
        /// </summary>
        public int TradePrice { get; set; }
        /// <summary>
        /// 부가세
        /// </summary>
        public int VAT { get; set; }
        /// <summary>
        /// 봉사료
        /// </summary>
        public int ServiceCharge { get; set; }
        /// <summary>
        /// 할부개월
        /// </summary>
        public string InstallationMonth { get; set; }
        /// <summary>
        /// 카드구분 0 : 신용카드 1 : 체크카드 2 : 선불카드
        /// </summary>
        public string CardType { get; set; }
        /// <summary>
        /// POS 전달 전문관리번호(POS에서 생성한 주문번호)
        /// </summary>
        public string OrderNo { get; set; }
        /// <summary>
        /// 카드번호 대체 거래일련번호
        /// </summary>
        public string OrderSerialNo { get; set; }


        public string ToString()
        {
            string ret = "";

            ret += "Req=" + this.ReqCode + ", ";
            ret += "TradeType=" + this.TradeType + ", ";
            ret += "TerminalNo=" + this.TerminalNo + ", ";
            ret += "ResponseCode=" + this.ResponseCode + ", ";
            ret += "ApprovalDate=" + this.ApprovalDate + ", ";
            ret += "ApprovalNo=" + this.ApprovalNo + ", ";
            ret += "CardNo=" + this.CardNo + ", ";
            ret += "Message1=" + this.Message1 + ", ";
            ret += "Message2=" + this.Message2 + ", ";
            ret += "Message3=" + this.Message3;
            return ret;
        }

        public ApprovalResult()
        {

        }

        public ApprovalResult(string result)
        {
            string[] resultText = result.Split(new char[] { (char)0x1C, });
            ReqCode = resultText[0].Trim(); //거래구분  승인 : 0210        취소: 0430
            TradeType = resultText[1].Trim();//거래유형 신용 신용 망상취소 : 10    현금영수증: 21 은련 QuickPass : QP(영수증 출력시 Qui ckPass 출력 필요 )
            ResponseCode = resultText[2].Trim(); //응답코드  정상: 0000
            TradePrice = Convert.ToInt32(resultText[3].Trim());
            VAT = Convert.ToInt32(resultText[4].Trim());
            ServiceCharge = Convert.ToInt32(resultText[5].Trim());
            InstallationMonth = resultText[6].Trim();
            ApprovalNo = resultText[7].Trim();
            ApprovalDate = resultText[8].Trim();
            IssuerCode = resultText[9].Trim();
            Issuer = resultText[10].Trim();
            BuyerCode = resultText[11].Trim();
            Buyer = resultText[12].Trim();
            StoreNo = resultText[13].Trim();
            TerminalNo = resultText[14].Trim();
            Message1 = resultText[16].Trim();
            CardType = resultText[18].Trim();
            OrderNo = resultText[19].Trim();
            OrderSerialNo = resultText[20].Trim();
            BusinessNo = resultText[31].Trim();
            CardNo = resultText[34].Trim(); //카드번호 대신 사용
            OrderSerialNo = resultText[34].Trim(); //카드번호 대신 사용
            Message2 = "실승인금액:" + resultText[36].Trim();
        }

        public ApprovalResult(string result, int amount, int vat, int service)
        {
            if (result[99] == 'S')
            {
                if (result.ToString().Substring(100, 4) == "0000")
                {
                    /*
                    1115101010049300012511190700011100110001N625040258#####NPI-6001001JTTPAYDAEMON2111250619191147     S000099148709    
                    25061919114851701325456900919896837    
                    0310하나카드            0300외환카드            CP 
                    Y
                    Y
                    00                                41190580*********                                                                                                                                                                           0024MDAxMgCyXNzmfoHB1TAwAA==                                                                                                                                                                                                                                                                                                                                                                                    

                     */
                    ReqCode = result.ToString().Substring(4, 4); //거래구분  승인 : 1010        취소: 1050

                    TradeType = "10";//거래유형 신용 신용 망상취소 : 10    현금영수증: 21 은련 QuickPass : QP(영수증 출력시 Qui ckPass 출력 필요 )
                    ResponseCode = result.ToString().Substring(100, 4); //응답코드  정상: 0000
                    TradePrice = amount;
                    VAT = vat;
                    ServiceCharge = service;
                    InstallationMonth = "00";
                    ApprovalNo = result.ToString().Substring(104, 12).Trim();
                    ApprovalDate = result.ToString().Substring(116, 12).Trim();
                    IssuerCode = result.ToString().Substring(154, 5).Trim();
                    Issuer = result.ToString().Substring(159, 16).Trim();
                    BuyerCode = result.ToString().Substring(175, 4);
                    Buyer = result.ToString().Substring(179, 16).Trim();
                    StoreNo = "";
                    TerminalNo = result.ToString().Substring(14, 10).Trim();
                    Message1 = "";
                    CardType = result.ToString().Substring(195, 2).Trim();
                    OrderNo = result.ToString().Substring(14, 12).Trim();
                    OrderSerialNo = "";
                    BusinessNo = "";
                    CardNo = result.ToString().Substring(195 + 327, 20).Trim();  //카드번호 대신 사용
                    OrderSerialNo = result.ToString().Substring(128, 12).Trim(); //카드번호 대신 사용
                    Message2 = "";
                }
                else
                {
                    Message1 = result.ToString().Substring(104, 36).Trim();
                }
            }
        }
    }
}
