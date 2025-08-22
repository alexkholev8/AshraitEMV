using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AshraitEMV_test
{
    class InputData
    {
        public static string Amount { get; set; }       // סכום באגורות; - MANDATORY FIELD
        public static string Currency { get; set; }     // קוד מטבע
        public static string CreditType { get; set; }   // סוג אשראי
        public static string TranType { get; set; }     // סוג עסקה
        public static string InputPan { get; set; }     // Card data from PinPad - MANDATORY FIELD
        public static string SerialPort { get; set; }   // Serial COM Port
        public static string RetailerNr { get; set; }   // מספר מסוף (Retailer Number)
        public static string Address { get; set; }
        public static string ZipCode { get; set; }
        public static string StationNr { get; set; }
        public static string MTI { get; set; }
        public static bool Cancel { get; set; } 
        public static bool Initialization { get; set; }
        public static bool StartBatch { get; set; }
        public static bool DownloadPP { get; set; }         // ADDED ON 15/11/2017
        public static bool StatView { get; set; }           // ADDED ON 21/12/2017
        public static bool CheckPinpadType { get; set; }    // ADDED ON 12/03/2018
        public static int OperMode { get; set; }
        public static string AshPath { get; set; }      // from RRBS כספים
        public static string ExpYear { get; set; }
        public static string ExpMonth { get; set; }
        public static string ExpDate { get; set; }
        // added since 16/10/2017 : ////////////////
        public static string NoPayment { get; set; }
        public static string FirstPayment { get; set; }
        public static string ConstPayment { get; set; }
        public static int DeviceType { get; set; }
        public static string DeviceTypeName { get; set; }
        public static string WorkingDirectory { get; set; } // added on 23/01/2018
        public static string CurrentDirectory { get; set; } // added on 04/03/2018 
        public static bool PrintReceiptClient { get; set; } // added on 12/02/2018
        public static bool PrintReceiptDealer { get; set; } // added on 12/02/2018
        public static string AuthorizationNo { get; set; }  // added on 12/02/2018
        public static string OriginalUid { get; set; }      // added on 14/02/2018
        public static int CompanyCode { get; set; }         // added on 14/02/2018
        public static string PanEntryMode { get; set; }     // added on 20/02/2018
        public static string ID { get; set; }               // added on 21/02/2018
        public static string CVV2 { get; set; }             // added on 21/02/2018
        public static string ExpirationDate { get; set; }   // added on 21/02/2018
        public static string ClientInputPan { get; set; }   // added on 21/02/2018
        public static bool SecondaryAshrait { get; set; }   // added on 01/02/2021
        // end added ////////////////////////////

        private const string ZERO_AMOUNT = "000000000000";
        public static readonly int MIN_INT_AMOUNT       = 100;
        public static readonly double MIN_DBL_AMOUNT    = 1.00;     // added on 12/12/2017
        public const string VERSION_ABS                 = "16.22";  // changed on 25/10/2020
        public static readonly string NORMAL_DEAL_MTI   = "100";    // added on 14/02/2018
        public static readonly string CANCEL_DEAL_MTI   = "400";    // added on 14/02/2018
        public static readonly string PAN_ENTRY_MODE_PINPAD = "40"; // added on 21/02/2018
        public static readonly string PAN_ENTRY_MODE_TELEPH = "50"; // added on 21/02/2018
        public static readonly decimal MIN_CREDIT_SUM    = 75.00M;  // added on 25/09/2018
        public static readonly int MIN_CREDIT_PAYMENTS  = 3;        // added on 25/09/2018 
        public static readonly int MIN_INSTAL_PAYMENTS  = 2;        // added on 25/09/2018 
        public const string SELECTION_HEADER    = "בחר פריט מהרשימה";   // added on 22/02/2018
        public static readonly string VERSION   = "0.2.23";         // changed on 13/07/2021
        // version 0.2.0 defined on 14/03/2018; updated to 0.2.1 on 26/04/2018; updated to 0.2.2 on 03/05/2018
        // version 0.2.9 defined on 28/07/2020

        public enum DeviceTypes { Verifone, Caspit, Uicpp791, XACpp8006, XPAXs300, VerifoneVx805 };


        internal protected static string GetExpirationDate(string ExpirationDateEMV)
        {
            if (!string.IsNullOrEmpty(ExpirationDateEMV))
            {
                ExpYear     = ExpirationDateEMV.Substring(0, 2);
                ExpMonth    = ExpirationDateEMV.Substring(2, 2);
                ExpDate     = ExpMonth + ExpYear;
            }

            return ExpDate;
        }

        internal protected static string GetServiceCode(string expDate, string source)
        {
            string service = string.Empty;
            string search = string.Format("D{0}", expDate);
            int i = source.IndexOf(search);
            if (i != -1)
            {
                service = source.Substring(i + search.Length, 3);
            }
            else
            {
                service = "000";    // condition added on 21/02/2018
            }

            return service;
        }

        internal protected static string GetInt_OtString(EmvInterface.clsOutput Output) // function corrected on 05/03/2018
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendFormat("{0:000}0000{1,16}{2}", Convert.ToInt16(Output.ashStatus.valueTag), Output.pan.valueTag, 
                string.IsNullOrEmpty(Output.brand.valueTag) ? "0" : Output.brand.valueTag);
            sb.Replace(' ', '0');
            sb.AppendFormat("{0}{1}", string.IsNullOrEmpty(Output.solek.valueTag) ? "0" : Output.solek.valueTag,
                GetServiceCode(Output.expirationDate.valueTag, Output.track2.valueTag));
            sb.AppendFormat("{0}{1}", string.IsNullOrEmpty(Output.parameterJ.valueTag) ? "0" : Output.parameterJ.valueTag,
                ExpDate ?? GetExpirationDate(Output.expirationDate.valueTag));
            sb.AppendFormat("{0}{1}", string.IsNullOrEmpty(Output.responseId.valueTag) ? "0" : Output.responseId.valueTag, 
                string.IsNullOrEmpty(Output.responseCvv2.valueTag) ? "0" : Output.responseCvv2.valueTag);
            sb.AppendFormat("{0:000000000000}{1,7} EMV {2}", Convert.ToInt64(Output.amount.valueTag.TrimStart('0')), Output.compRetailerNum.valueTag, // corrected on 17/08/2020
                string.IsNullOrEmpty(Output.manpik.valueTag) ? "09" : Output.manpik.valueTag);
            sb.AppendFormat("{0:00}{1} {2}", Convert.ToInt16(Output.tranType.valueTag.TrimStart('0')),  // corrected on 17/08/2020 
                string.IsNullOrEmpty(Output.creditTerms.valueTag) ? "0" : Output.creditTerms.valueTag, 
                string.IsNullOrEmpty(Output.currency.valueTag) ? "376" : Output.currency.valueTag);
            sb.AppendFormat("|{0:00}{1}{2} {3,4}|", string.IsNullOrEmpty(Output.panEntryMode.valueTag) ? 0 : Convert.ToInt16(Output.panEntryMode.valueTag), // corrected on 23/04/2018
                string.IsNullOrEmpty(Output.authCodeManpik.valueTag) ? "0" : Output.authCodeManpik.valueTag,
                string.IsNullOrEmpty(Output.authCodeSolek.valueTag) ? "0" : Output.authCodeSolek.valueTag, Output.mti.valueTag);
            sb.AppendFormat("{0:000000000000}", string.IsNullOrEmpty(Output.firstPayment.valueTag) ? 0 : Convert.ToInt64(Output.firstPayment.valueTag));
            sb.AppendFormat("{0:000000000000}", string.IsNullOrEmpty(Output.notFirstPayment.valueTag) ? 0 : Convert.ToInt64(Output.notFirstPayment.valueTag));
            sb.AppendFormat("{0:000}", string.IsNullOrEmpty(Output.noPayments.valueTag) ? 0 : Convert.ToInt16(Output.noPayments.valueTag));
            sb.AppendFormat("{0}{1}{2}", string.IsNullOrEmpty(Output.fileNo.valueTag) ? "00" : Output.fileNo.valueTag,
                string.IsNullOrEmpty(Output.termNo.valueTag) ? "000" : Output.termNo.valueTag,
                string.IsNullOrEmpty(Output.termSeq.valueTag) ? "000" : Output.termSeq.valueTag);
            sb.AppendFormat("{0,16}{1,12}{2,10}{3,15}", Output.cardName.valueTag, Output.rrn.valueTag, Output.retailer.valueTag, Output.terminalName.valueTag);
            sb.Replace("TEST", " טסט");
            return sb.ToString();
        }

        internal protected static string ConvertSumInShekelToAgorot(string sumShekel)
        {
            string sumAgorot = "";
            decimal sum = (string.IsNullOrEmpty(sumShekel)) ? 0.00M : Convert.ToDecimal(sumShekel) * 100;
            sumAgorot = (Convert.ToUInt64(sum)).ToString();

            return sumAgorot;
        }

        internal protected static string GetPaymentNumberByShva(string noPayment)
        {
            string noPaymentShva = (Convert.ToInt16(noPayment) - 1).ToString();

            return noPaymentShva;
        }

        internal protected static DateTime GetOperationDate(string outputDateTime)
        {
            if (string.IsNullOrEmpty(outputDateTime) || outputDateTime.Length != 10)
                return DateTime.Now;

            string date = string.Format("{0}.{1}.{2} {3}:{4}:{5}", DateTime.Now.Year,
                outputDateTime.Substring(0, 2), outputDateTime.Substring(2, 2), outputDateTime.Substring(4, 2), outputDateTime.Substring(6, 2), outputDateTime.Substring(8, 2));
            DateTime dateTime = Convert.ToDateTime(date);

            return dateTime;
        }

        internal protected static string GetAuthorizationFactor(string authCodeManpik)
        {
            string authFactor = string.Empty;

            switch (authCodeManpik)
            {
                case "1":
                case "7":
                    authFactor = "חברה";
                    break;
                case "3":
                    authFactor = "שב''א";
                    break;
                case "5":
                    authFactor = "ידני";
                    break;
                case "8":
                    authFactor = "כרטיס";
                    break;
                default:
                    authFactor = "";
                    break;
            }

            return authFactor;
        }
    }
}
