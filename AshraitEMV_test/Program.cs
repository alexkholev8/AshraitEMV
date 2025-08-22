using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using System.Diagnostics;

namespace AshraitEMV_test
{
    class Program
    {  
        [DllImport("kernel32.dll")]
        static extern IntPtr GetConsoleWindow();
        [DllImport("user32.dll")]
        static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);
        [DllImport("user32.dll")]
        static extern IntPtr FindWindow(string lpClassName, string lpWindowName);   // added on 09/02/2021
        private static bool console = false;
        private const int SW_HIDE = 0;
        private const int SW_SHOW   = 5;
        private const int MAX_RAND  = 32700;
        private const char EQ = '=';

        internal protected static float? Amount { get; set; }
        internal protected static int ProgRand { get; set; }
        internal protected static string AshPath { get; set; }
        internal protected static int CompanyCode { get; set; }         // added on 18/01/2018
        internal protected static string TransType { get; set; }        // added on 27/03/2018    
        internal protected static string TransChar { get; set; }        // added on 27/03/2018
        internal protected static string Uid { get; set; }              // added on 16/04/2018
        internal protected static long LogKod { get; set; }             // added on 16/11/2020
        internal protected static int NumPayment { get; set; }          // added on 01/06/2021
        internal protected static bool SecondaryAshrait { get; set; }   // added on 01/06/2021 
        private static bool SbaTransMode { get; set; }              // added on 25/04/2018
                                                                    // 0        // 1
        private readonly static string [] TransTypesArray = { "חובה רגילה", "זכות" };         // added on 27/03/2018
        private readonly static string [] TransCharsArray = { "עסקה רגילה", "עסקת ביטול" };   // added on 27/03/2018

        static void Main(string[] args)
        {            
            // added on 14/03/2018 to check single instance of application : //
            string procName = Process.GetCurrentProcess().ProcessName;
            //MessageBox.Show("Process Name:\t" + procName);
            // get the list of all processes by that name
            Process[] processes = Process.GetProcessesByName(procName);
            string errorMessage = ".המערכת מטפלת בפניה קודמת. אנא נסה שנית עוד מספר שניות";
            // commented on 09/02/2021 : //////////////////////////////////////
            //if (processes.Length > 1 && !Debugger.IsAttached)
            //{             
            //    MessageBox.Show(errorMessage, CheckDLL.APPLICATION_NAME);
            //        return;              
            //}
            // end added to check single instance of application //////////////

            if (!console)
            {
                var handle = GetConsoleWindow();
                // Hide
                if (handle != null)
                    ShowWindow(handle, SW_HIDE);
                // Show
                // ShowWindow(handle, SW_SHOW);
            }

            string[] tmpArr;    // added on 27/03/2018
            
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            if (CheckDLL.CheckProgramLogDirectory())    // condition added on 05/03/2018
                CheckDLL.WriteToApplicationLog("Application Ashrait EMV started", false);  // added on 28/02/2018

            CompanyCode         = 0;
            SbaTransMode        = false;
            SecondaryAshrait    = false;
            NumPayment          = 1;
            // corrections and additions on 30/05/2017 : /////////////////
            if (args != null && args.Length != 0)
            {
                if (args.Length >= 1 && !string.IsNullOrEmpty(args[0])) // corrected on 26/04/2018
                {
                    tmpArr = args[0].Split(EQ);
                    if (tmpArr.Length == 2)
                    {
                        if (tmpArr[0] == "sum")
                        {
                            Amount = Convert.ToSingle(tmpArr[1]);
                        }
                        else if (tmpArr[0] == "cocode")
                        {
                            CompanyCode = Convert.ToInt16(tmpArr[1]);
                            SbaTransMode = true;
                        }
                    }
                }
                if (args.Length >= 2 && !string.IsNullOrEmpty(args[1])) // corrected on 18/01/2018
                {
                    tmpArr = args[1].Split(EQ);
                    if (tmpArr.Length == 2 && tmpArr[0] == "uid")
                    {
                        Uid = string.IsNullOrWhiteSpace(tmpArr[1]) ? string.Empty : tmpArr[1];
                    }
                }
                if (args.Length >= 3 && !string.IsNullOrEmpty(args[2]))
                {
                    tmpArr = args[2].Split(EQ);
                    if (tmpArr.Length == 2 && tmpArr[0] == "cocode")
                    {
                        CompanyCode = Convert.ToInt16(tmpArr[1]);
                    }
                }
                if (args.Length >= 4 && !string.IsNullOrEmpty(args[3]))
                {
                    tmpArr = args[3].Split(EQ);
                    if (tmpArr.Length == 2 && tmpArr[0] == "transtype")
                    {
                        TransType = TransTypesArray[Convert.ToInt16(tmpArr[1])];
                    }
                }
                if (args.Length >= 5 && !string.IsNullOrEmpty(args[4]))
                {
                    tmpArr = args[4].Split(EQ);
                    if (tmpArr.Length == 2 && tmpArr[0] == "cancel")
                    {
                        TransChar = TransCharsArray[Convert.ToInt16(tmpArr[1])];
                    }
                }
                if (args.Length >= 6 && !string.IsNullOrEmpty(args[5])) // condition added here on 22/04/2018; changed on 16/11/2020
                {
                    tmpArr = args[5].Split(EQ);
                    if (tmpArr.Length == 2 && tmpArr[0] == "ashpath")
                    {
                        AshPath = string.IsNullOrEmpty(tmpArr[1]) ? string.Empty : tmpArr[1].Replace('+', ' '); // corrected on 30/11/2020
                    }
                }
                // condition added on 16/11/2020: ////
                if (args.Length >= 7 && !string.IsNullOrEmpty(args[6])) // condition added here on 22/04/2018; changed on 16/11/2020
                {
                    tmpArr = args[6].Split(EQ);
                    if (tmpArr.Length == 2 && tmpArr[0] == "logkod")
                    {
                        LogKod = string.IsNullOrEmpty(tmpArr[1]) ? 0 : long.Parse(tmpArr[1]);
                    }
                }
                // condition added on 01/06/2021; corrected on 22/11/2021 : ////////
                if (args.Length >= 8 && !string.IsNullOrEmpty(args[7]))
                {
                    tmpArr = args[7].Split(EQ);
                    if (tmpArr.Length == 2 && tmpArr[0] == "numpay")
                    {
                        NumPayment = string.IsNullOrEmpty(tmpArr[1]) ? 1 : int.Parse(tmpArr[1]);
                        //if (NumPayment > 1)
                        //    SecondaryAshrait = true;
                        if (NumPayment == 0)
                            NumPayment = 1;
                        SecondaryAshrait = true;
                    }
                }
                // end corrections and additions ///////////////////////////////////

            }
            // added on 09/02/2021
            string mainAppWnsHeader = "Ashrait EMV - Transaction data - Branch " + CompanyCode.ToString();
            IntPtr ptrWnd = FindWindow(null, mainAppWnsHeader);
            if (ptrWnd != null && ptrWnd != IntPtr.Zero)
            {
                MessageBox.Show(errorMessage, procName + " - Branch " + CompanyCode);
                //Application.Exit();
                return;
            }
            // end added on 09/02/2021 ///////////////
            // added on 18/01/2018 : /////////////////
            if (!CheckRRSystemsAshraitLicenseValidity())
            {
                CheckDLL.WriteToApplicationLog("Application Ashrait EMV: exit because invalid license\r\n\r\n");  // added on 28/02/2018
                if (Application.MessageLoop)
                    Application.Exit();
                else
                    Environment.Exit(0);
            }
            // condition added on 25/04/2018
            if (SbaTransMode)
            {
                InputData.CompanyCode = CompanyCode;
                Application.UseWaitCursor = true;
                Cursor.Current = Cursors.WaitCursor;
                EMV_InputForm.CallUpdateShvaTransmitionData();
                Application.UseWaitCursor = false;
                Cursor.Current = Cursors.Default;
                //Application.Exit();
                return;
            }
            // end added /////////////////////////////
            CheckDLL.UpdateAshraitPinPadPortIniFile();  // added on 02/05/2018
            Random rand = new Random();
            ProgRand = rand.Next(MAX_RAND); // added on 09/08/2017

            CheckDLL checkDLL = new CheckDLL();
            int retCode = checkDLL.StartAshraitProcess();
            //Console.WriteLine(string.Format("ashStatus return code = {0}", retCode));
            //Console.Read();
            CheckDLL.WriteToApplicationLog(string.Format("Application Ashrait EMV finished with return code {0}\r\n\r\n", retCode));  // added on 28/02/2018
        }

        private static bool CheckRRSystemsAshraitLicenseValidity()
        {
            bool ret        = true;
            string error    = string.Empty;
            string status   = string.Empty;

            if (CompanyCode <= 0)
            {
                error = "COMPANY CODE IS NOT DEFINED";
            }
            else
            {
                DateTime ashraitDate = new DateTime();
                if (string.IsNullOrEmpty(status = DataLayer.GetRRSystemsAshraitLicenseValidityDate(ref ashraitDate, CompanyCode)))
                  {
                    if (DateTime.Now.Date > ashraitDate.Date)
                    {
                        error = "YOUR LICENSE FOR ASHRAIT-EMV HAS EXPIRED";
                    }
                }
                else
                {
                    error = "YOUR LICENSE EXPIRATION DATE FOR ASHRAIT-EMV IS NULL OR NOT DEFINED:\n" + status;
                }

            }

            if (!string.IsNullOrEmpty(error))
            {
                ret = false;
                MessageBox.Show(error, CheckDLL.APPLICATION_NAME);
            }

            return ret;
        }

    }
}
