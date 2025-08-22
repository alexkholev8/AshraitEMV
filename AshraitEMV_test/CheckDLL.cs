using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Windows.Forms;
using System.Xml;
using System.Reflection;
using System.Drawing.Printing;
using System.Diagnostics;
using System.Threading;

// additional DLLs for EMV Ashrait
using EmvTran;
using EmvInterface;
using EmvPinpad;
using DAL;
using Model;
using ModelData;
using ModelInsideData;
using BLL;
using TransEMV;
using TransStructures;
using Utils;
using PRUtility;
using PinPadEMV;
//using OpenTran; // added on 08/03/2018 for test

using EMVINTERFACEDLL       = EmvInterface.clsRequestTreatment;
using EMVINTERFACEINPUT     = EmvInterface.clsInput;
using EMVINTERFACEOUTPUT    = EmvInterface.clsOutput;
using EMVINTERFACEGLOBAL    = EmvInterface.clsGlobal;
using EMVINTERFACERECEIPT   = EmvInterface.clsReceipt;
using DALSHAREDETAILS       = DAL.clsShareDetails;
using EMVPINPAD             = EmvPinpad.clsPinPad;
using TRANSEMVDLL           = TransEMV.TransEMVDLL;
using PINPADTYPE            = EmvPinpad.clsPinPad.pinpadType;   // added on 17/10/2017
using STARTBATCHOUT         = TransStructures.StartBatchOut;    // added on 04/02/2018

namespace AshraitEMV_test
{
    class CheckDLL
    {
        #region constants_and_defaults
        const string DEFAULT_PORT       = "COM9";
        const string DEFAULT_CURCODE    = "376";
        const string DEF_CREDIT_TYPE    = "1";
        const string PAYMENTS_CREDIT    = "8"; // added on 19/12/2017
        const string GAININGS_CREDIT    = "6"; // added on 23/09/2018
        const string DEF_CHARGE_TYPE    = "1";
        const string DEF_DATA_SOURCE    = "PinPad";
        const string BATCH_START_LOG    = "Ashrait_BatchStart.log";
        const string DEVICE_FAIL_LOG    = "Ashrait_DeviceErrors.log";
        const string DEVICE_INIT_LOG    = "Ashrait_Initialization.log";      
        const string ASH_ERRORS_LOG     = "Ashrait_ProgramErrors.log";
        const string ASH_ERRORS_ST_LOG  = "Ashrait_ProgramErrorsStat.log";  // added on 05/03/2018
        const string USED_COMM_PORT     = "Ashrait_SerialCommPort.log";
        const string USED_PINPAD_DEVICE = "Ashrait_PinPadDevice.log";       // added on 31/12/2017
        const string ASHRAIT_APP_LOG    = "Ashrait_AppWorkProcess.log";
        const string ASHRAIT_APP_ST_LOG = "Ashrait_AppWorkProcessStat.log"; // added on 04/03/2018
        const string ASHRAIT_INI_FILE   = "ashraitEMV.ini";                 // added on 02/05/2018
        //const string ASHRAIT_CHECK_LOG  = "AshraitOutputControl.log";     // added on 08/02/2018
        const string LOGS_DIRECTORY     = "LOGS";
        const string START_XML_FILE     = "Start.xml";
        const string TERM_XML_FILE      = "TermSeq.xml";
        const string DEF_RETAILERNUM    = "0882542013"; // added on 22/05/2017
        const string DEF_TERMINALNUM    = "1";                  // added on 22/05/2017
        const string PP_UPDATE_FILE     = "EvoDownload.dld";    // added on 15/11/2017
        const string DEFAULT_PP_DEVICE  = "Verifone";           // added on 31/12/2017
        const string DEFAULT_MTI        = "100";                // added on 06/02/2018
        const string DEF_PAN_ENTRY_MODE = "40";                 // added on 20/02/2018
        const string ASHR_LOG_DIRECTORY = "ASHRAIT EMV LOG";    // added on 04/03/2018
        internal protected static string APPLICATION_NAME   = "AshraitEMV";   // added on 06/08/2017
        internal protected readonly string[] OperationMode  = { "Basic Operation mode", "Data Exchange Operation mode" };
        private readonly string[] RECEIPT_FILE_SET = { "receipt.txt", "receiptcl.txt" };
        private enum ReceiptCopyType : int { Dealer, Client};

        // added on 23/10/2017
        const string PINPAD_DEVICE_STATUS = "PinPad Device {0} {1}"; 
        // end added
        #endregion constants_and_defaults

        // added on 22/05/2017 for OOW (R.R.B.S.) calling project path definition
        //internal protected static string CurrentDirectory { get; set; }
        internal protected static string WorkingDirectory { get; set; }
        // end additions 

        internal protected /*static*/ int StartAshraitProcess()
        { 
            int retCode         = 0;
            bool bIsInit        = true;
            bool bIsLoad        = false;
            string ashStatus    = string.Empty;
            TRANSEMVDLL dllTrans    = new TRANSEMVDLL();
            StringBuilder sbStatus  = new StringBuilder();

            EMVINTERFACEDLL     deal        = new EMVINTERFACEDLL();    // EmvInterface.clsRequestTreatment();
            EMVINTERFACEINPUT   inputObj    = new EMVINTERFACEINPUT();
            EMVINTERFACEGLOBAL  globalObj   = new EMVINTERFACEGLOBAL();
            EMVINTERFACERECEIPT Receipt     = null; // new EMVINTERFACERECEIPT();
            EMVINTERFACEOUTPUT  Output      = null; // new EMVINTERFACEOUTPUT();

            if (string.IsNullOrEmpty(InputData.WorkingDirectory))
            {
                WorkingDirectory = Path.GetDirectoryName(Assembly.GetEntryAssembly().Location);
                InputData.WorkingDirectory = WorkingDirectory;  // added on 23/01/2018
            }
            else
            {
                WorkingDirectory = InputData.WorkingDirectory;
            }
            // end corrections
            OnInitInputData();
            Application.Run(new EMV_InputForm());

            //bIsLoad = deal.PinPadDownload(Directory.GetCurrentDirectory(), InputData.SerialPort); // commented on 22/05/2017
            deal.path.workingDirectory = WorkingDirectory;
            deal.serialCommPort     = InputData.SerialPort;
            deal.pinpadDriverType   = GetPinPadDriverType();    //pinPadType; - corrected on 06/02/2018
            // end insertions
            
            if (InputData.StartBatch)
            {
                retCode = dllTrans.StartBatch();
                if (retCode == 0)
                {
                    WriteBatchStartLog();
                }
                else
                {
                    WriteDeviceErrorsLog(retCode);
                }

                WriteToApplicationLog(string.Format("StartBatch retCode = {0}", retCode));
                if (InputData.Cancel)
                    return retCode;
            }

            if (InputData.Initialization)
            {
                // איתחול מכשיר - VeriFone
                string serialNumber = string.Empty, softwareVersion = string.Empty;
                if (deal.PinPadGetDetails(InputData.WorkingDirectory, InputData.SerialPort, ref serialNumber, ref softwareVersion)) // condition added on 30/04/2018
                {
                    bIsInit = deal.PinPadDeviceInitialize(WorkingDirectory, InputData.SerialPort);
                    if (bIsInit)
                    {
                        MessageBox.Show(string.Format(PINPAD_DEVICE_STATUS, InputData.DeviceTypeName, "Initialization is OK"), APPLICATION_NAME);
                        WriteDeviceInitializationLog();
                        WriteToApplicationLog(string.Format(PINPAD_DEVICE_STATUS, InputData.DeviceTypeName, "Initialization is OK"));
                    }
                    else
                    {
                        MessageBox.Show(string.Format(PINPAD_DEVICE_STATUS, InputData.DeviceTypeName, "Initialization failed"), APPLICATION_NAME);
                        WriteToErrorsLog(string.Format(PINPAD_DEVICE_STATUS, InputData.DeviceTypeName, "Initialization failed"));
                        WriteDeviceErrorsLog();
                    }
                }
                if (InputData.Cancel)
                    return retCode;
            }

            if (InputData.DownloadPP)
            {
                //if (ChekPinPadDeviceConformity(deal))  // condition added on 01/02/2018
                {
                    bIsLoad = deal.PinPadDownload(Path.Combine(WorkingDirectory, "EvoDownload.dld"), InputData.SerialPort);
                    if (bIsLoad)
                    {
                        MessageBox.Show(string.Format(PINPAD_DEVICE_STATUS, InputData.DeviceTypeName, "Download is OK.\nPlease wait until PinPad device will finish with its update.\n(Process takes approximately 2-3 minutes.)"), APPLICATION_NAME);
                        WriteToApplicationLog(string.Format(PINPAD_DEVICE_STATUS, InputData.DeviceTypeName, "PinPad Download is OK"));
                    }
                    else
                    {
                        MessageBox.Show(string.Format(PINPAD_DEVICE_STATUS, InputData.DeviceTypeName, "Download failed"), APPLICATION_NAME);
                        WriteToErrorsLog(string.Format(PINPAD_DEVICE_STATUS, InputData.DeviceTypeName, "PinPad Download failed"));
                    }
                }

                if (InputData.Cancel)
                    return retCode;
            }

            if (InputData.StatView)
            {
                // CODE HERE

                if (InputData.Cancel)
                    return retCode;
            }

            if (InputData.Cancel)
                return retCode;

            //bIsLoad = deal.PinPadDownload(WorkingDirectory, InputData.SerialPort);  // corrected on 22/05/2017
            //bIsLoad = deal.PinPadDownload(Path.Combine(WorkingDirectory, "EvoDownload.dld"), InputData.SerialPort);
            bIsLoad = true; // test

            if (retCode != 0 || !bIsInit || !bIsLoad) //if (retCode != 0 || !bIsLoad)
            {
                WriteToErrorsLog(string.Format(PINPAD_DEVICE_STATUS, InputData.DeviceTypeName, "Error"));
                MessageBox.Show(string.Format(PINPAD_DEVICE_STATUS, InputData.DeviceTypeName, "Error"), APPLICATION_NAME);
                return retCode;
            }

            //inputObj.amount       = InputData.Amount; // commented on 12/12/2017
            inputObj.amount         = InputData.ConvertSumInShekelToAgorot(InputData.Amount);   // added on 12/12/2017
            inputObj.currency       = InputData.Currency;
            inputObj.creditTerms    = InputData.CreditType;
            inputObj.tranType       = InputData.TranType;
            inputObj.clientInputPan = InputData.InputPan;
            inputObj.mti            = InputData.MTI;   // added on 06/02/2018
            if (inputObj.mti == "400")
            {
                inputObj.originalUid = InputData.OriginalUid;
            }
            // condition added on 21/02/2018 for עסקה טלפונית : //
            if (InputData.PanEntryMode == InputData.PAN_ENTRY_MODE_TELEPH)
            {
                inputObj.panEntryMode   = InputData.PanEntryMode;
                inputObj.clientInputPan = InputData.ClientInputPan;
                inputObj.id             = InputData.ID;
                inputObj.cvv2           = InputData.CVV2;
                inputObj.expirationDate = InputData.ExpirationDate;
            }
            // end added on 21/02/2018 //
            //inputObj.parameterJ     = "5";  // optional ?
            // ADDED FOR TASHLUMIM ON 19/12/2017 :
            if (InputData.CreditType == PAYMENTS_CREDIT)
            {
                inputObj.noPayments = InputData.GetPaymentNumberByShva(InputData.NoPayment);
                inputObj.notFirstPayment = InputData.ConvertSumInShekelToAgorot(InputData.ConstPayment);
                inputObj.firstPayment = InputData.ConvertSumInShekelToAgorot(InputData.FirstPayment);
            }
            // ADDED FOR CREDIT ON 23/09/2018 :
            else if (InputData.CreditType == GAININGS_CREDIT)
            {
                inputObj.noPayments = InputData.NoPayment;
                inputObj.notFirstPayment = InputData.ConstPayment;
                inputObj.firstPayment = InputData.FirstPayment;
            }
            // ADDED ON 12/02/2018 FOR ISHUR MEMAANE KOLI
            if (!string.IsNullOrEmpty(InputData.AuthorizationNo))
            {
                inputObj.authorizationCodeManpik = "5";
                inputObj.authorizationNo = InputData.AuthorizationNo;
            }
            // END ADDED FOR TASHLUMIM VAISHUR MEMAANE KOLI ///////////

            //SetUsedPort();
            //SetUsedPinPadDevice();    // added on 31/12/2017
            SetUsedPinPadAndPort();     // added on 02/05/2018
            sbStatus.Clear();
            WriteToApplicationLog(OperationMode[InputData.OperMode] + " started");
            sbStatus.AppendFormat("Ashrait-EMV Working Directory: {0} \r\n", WorkingDirectory);         // added on 24/04/2018
            sbStatus.AppendFormat("PinPad Device: {0} \r\n", InputData.DeviceTypeName);                 // added on 23/10/2017
            sbStatus.AppendFormat("Amount (NIS): {0:0.00} \r\n", Convert.ToDecimal(InputData.Amount));  // corrected on 01/02/2018
            
            try
            {
                if (InputData.OperMode == 0)
                {                   
                    retCode = deal.AshGen(inputObj, ref globalObj);
                    if (retCode == 0)
                    {
                        Receipt = globalObj.receiptObj;
                    }
                    Output = globalObj.outputObj;
                    sbStatus.AppendFormat("AshGen function return code = {0}\r\n", retCode);
                    string status = GetOutputLogStatusString(ref sbStatus, Output, inputObj);   // added on 05/03/2018
                    WriteToApplicationLog(sbStatus.ToString());
                    WriteToApplicationLog(OperationMode[InputData.OperMode] + " finished");
                }
                else
                {   // if InputData.OperMode == 1
                    EMVPINPAD pinPad = new EMVPINPAD();
                    retCode = deal.AshPinPadStart(ref inputObj, ref pinPad, ref globalObj);
                    sbStatus.AppendFormat("AshPinPadStart function return code = {0}\r\n", retCode);
                    Output = globalObj.outputObj;

                    if (retCode == 777) // Success, may be continued; // 777 - success, 41 - authorization is needed for J2
                    {
                        string pan = Output.pan.valueTag;
                        string manpik = Output.manpik.valueTag;
                        string cardtype = Output.spType.valueTag;
                        // Check whether we need
                        // teudat zehut,AVS,Zip code.
                        // If yes ("1") it is possible to open an appropriate window here
                        // and put the value as, for instance, following:
                        /*
                        if (globalObj.outputObj.mustTz.valueTag == "1")
                            inputObj.id = "123456789";
                        if (globalObj.outputObj.mustCvv.valueTag == "1")
                            inputObj.cvv2 = "123";
                        if (globalObj.outputObj.mustZip.valueTag == "1")
                            inputObj.zip = "1234567";
                        if (globalObj.outputObj.mustAvs.valueTag == "1")
                            inputObj.address = "Tel-Aviv";
                        */
                        sbStatus.AppendFormat("Credit Card Number (pan) = {0}\r\n", pan);
                        sbStatus.AppendFormat("Manpik = {0}\r\n", manpik);
                        sbStatus.AppendFormat("Credit Card Type = {0}\r\n", cardtype);
                        sbStatus.AppendFormat("ID required: {0}\r\n", Output.mustTz.valueTag == "1" ? "Yes" : "No");
                        sbStatus.AppendFormat("CVV required: {0}\r\n", Output.mustCvv.valueTag == "1" ? "Yes" : "No");
                        sbStatus.AppendFormat("ZIP required: {0}\r\n", Output.mustZip.valueTag == "1" ? "Yes" : "No");
                        sbStatus.AppendFormat("Address required: {0}\r\n", Output.mustAvs.valueTag == "1" ? "Yes" : "No");
                    }
                    else
                    {
                        // text of exception
                        string sMsg = Output.ashStatus.valueTag + " - " + Output.ashStatusDes.valueTag;
                        deal.ForceStop(inputObj, pinPad, ref globalObj, false);
                        EMVINTERFACEOUTPUT OutputOnStop = globalObj.outputObj;
                        sbStatus.AppendFormat("ID required: {0}\r\n", OutputOnStop.mustTz.valueTag == "1" ? "Yes" : "No");
                        sbStatus.AppendFormat("CVV required: {0}\r\n", OutputOnStop.mustCvv.valueTag == "1" ? "Yes" : "No");
                        //Console.WriteLine("Force Stop: " + sMsg);
                        MessageBox.Show("Force Stop: " + sMsg, APPLICATION_NAME);
                        WriteToErrorsLog("Force Stop: " + sMsg);
                        WriteToApplicationLog("Ashrait PinPad Process Force Stop: " + sMsg);
                        return -1;
                    }

                    retCode = deal.AshPinPadProcess(inputObj, pinPad, ref globalObj);
                    if (retCode == 0)
                    {
                        Receipt = globalObj.receiptObj;
                    }

                    Output = globalObj.outputObj;
                    ashStatus = Output.ashStatus.valueTag + " - " + Output.ashStatusDes.valueTag;
                    sbStatus.AppendFormat("Card No: {0}\r\n", Output.pan.valueTag);
                    WriteToApplicationLog(string.Format("Ashrait PinPad Process retCode = {0}\r\n", retCode));
                    sbStatus.AppendFormat("AshPinPadProcess function return code = {0}\r\n", retCode);
                    sbStatus.AppendFormat("Ashrait PinPad Process status = {0}\r\n", ashStatus);
                    WriteToApplicationLog(sbStatus.ToString()); // added on 28/02/2018
                    WriteToApplicationLog(OperationMode[InputData.OperMode] + " finished\r\n");
                }

                // added on 09/08/2017: ////////////////////////
                if (Output != null)
                {
                    if (retCode == 0)
                    {
                        PrintReceipt(); // added on 12/02/2018
                        // added for correction on 17/08/2020 : //////////
                        if (inputObj.mti == "400" && Output.mti.valueTag.TrimStart('0') == "520" && 
                            Output.tranType.valueTag.TrimStart('0') == "1")
                        {
                            //inputObj.mti = "100"; // optional condition
                            Output.tranType.valueTag = "53";
                            Output.ashStatusDes.valueTag = Output.ashStatusDes.valueTag + " " + "(טופס הפוך)";
                        }
                        // end added for correction on 17/08/2020 ////////

                        DataLayer DAL = DataLayer.GetDataLayer();
                        DAL.InsertData(Output, inputObj);
                        // commented on 09/02/2021 : //////////////////////////////////////////////
                        //MessageBox.Show("הפעולה עברה בהצלחה",
                        //    APPLICATION_NAME, 
                        //    MessageBoxButtons.OK,
                        //    MessageBoxIcon.Information,
                        //    MessageBoxDefaultButton.Button1, 
                        //    MessageBoxOptions.DefaultDesktopOnly);
                        // corrected on 09/02/2021 : //////////////////////////////////////////////
                        MessageBox.Show("הפעולה עברה בהצלחה",
                            APPLICATION_NAME + " - Branch " + InputData.CompanyCode,
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information,
                            MessageBoxDefaultButton.Button1,
                            MessageBoxOptions.DefaultDesktopOnly);
                        // end commented and corrected on 09/02/2021 //////////////////////////////
                    }
                    else
                    {
                        if ( retCode == 3 && Output.telAuthAbility != null && Output.telAuthAbility.valueTag == "1")
                        {
                            MessageForm.Message = Output.ashStatusDes.valueTag + "!\r\n\r\n" +
                                @"לעסקה שקיבלת סירוב, ניתן להתקשר לחברת האשראי לצורך קבלת מספר אישור ממענה קולי, ולמספר אישור זה לבצע אימות אישור" + '.';
                            Application.Run(new MessageForm());

                        }
                        else
                        {
                            // commented on 09/02/2021 : //////////////////////////////////////////
                            //MessageBox.Show(Output.ashStatusDes.valueTag,
                            //    APPLICATION_NAME,
                            //    MessageBoxButtons.OK,
                            //    MessageBoxIcon.Exclamation,
                            //    MessageBoxDefaultButton.Button1,
                            //    MessageBoxOptions.DefaultDesktopOnly);
                            // corrected on 09/02/2021 : //////////////////////////////////////////
                            MessageBox.Show(Output.ashStatusDes.valueTag,
                                APPLICATION_NAME + " - Branch " + InputData.CompanyCode,
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Exclamation,
                                MessageBoxDefaultButton.Button1,
                                MessageBoxOptions.DefaultDesktopOnly);
                            // end commented and corrected on 09/02/2021 //////////////////////////
                            if (string.IsNullOrEmpty(Output.pan.valueTag) || Output.pan.valueTag.Length < 16)
                                WriteToErrorsLog(Output.ashStatusDes.valueTag);
                            else
                                WriteToErrorsLog(string.Format("{0} (************{1})", Output.ashStatusDes.valueTag, Output.pan.valueTag.Substring(12, 4)));
                        }
                    }
                }
                // end added on 09/08/2017 /////////////////////
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                WriteToErrorsLog(ex.Message);
            }

            return retCode;
        }

        #region auxiliar_functions
        private bool CheckStartBatchLog()
        {
            //string batchLogFile = Path.Combine(Directory.GetCurrentDirectory(), BATCH_START_LOG); // commented on 22/05/2017
            //string batchLogsDir = Path.Combine(Directory.GetCurrentDirectory(), LOGS_DIRECTORY);  // commented on 22/05/2017
            string batchLogFile = Path.Combine(WorkingDirectory, BATCH_START_LOG);  // corrected on 22/05/2017
            string batchLogsDir = Path.Combine(WorkingDirectory, LOGS_DIRECTORY);   // corrected on 22/05/2017
            string[] files = Directory.GetFiles(batchLogsDir); 
            if (File.Exists(batchLogFile) || (files != null && files.Length != 0) )
            {
                return true;
            }

            return false;
        }

        private bool CheckDeviceInitializationLog()
        {
            //string batchLogFile = Path.Combine(Directory.GetCurrentDirectory(), DEVICE_INIT_LOG); // commented on 22/05/2017
            string batchLogFile = Path.Combine(WorkingDirectory, DEVICE_INIT_LOG);  // corrected on 22/05/2017
            if (File.Exists(batchLogFile))
            {
                return true;
            }

            return false;
        }

        private bool WriteBatchStartLog()
        {
            string error = string.Empty;
            string batchLogFile = string.Empty;
            // corrections since 05/03/2018 : /////
            string logDirectory = Path.Combine(WorkingDirectory, ASHR_LOG_DIRECTORY);
            if (Directory.Exists(logDirectory))
            {
                batchLogFile = Path.Combine(logDirectory, BATCH_START_LOG);
            }
            else
            {
                batchLogFile = Path.Combine(WorkingDirectory, BATCH_START_LOG);
            }
            // end corrections
            try
            {
                using (StreamWriter writer = new StreamWriter(batchLogFile))
                {
                    writer.WriteLine(string.Format("Batch EMV started on {0} at {1}", 
                        DateTime.Now.ToShortDateString(), DateTime.Now.ToShortTimeString()));
                    writer.Close();
                }
            }
            catch (FileNotFoundException ex)
            {
                error = ex.Message.ToString();
            }
            catch (IOException ex)
            {
                error = ex.Message.ToString();
            }
            catch (Exception ex)
            {
                error = ex.Message.ToString();
            }
            finally
            {
                if (!string.IsNullOrEmpty(error))
                {
                    WriteToErrorsLog(error);
                }
            }
            
            return string.IsNullOrEmpty(error);
        }

        private bool WriteDeviceInitializationLog()
        {
            string error    = string.Empty;
            string logFile  = string.Empty;
            // added on 04/03/2018 : /////
            string logDirectory = Path.Combine(InputData.WorkingDirectory, ASHR_LOG_DIRECTORY);
            if (Directory.Exists(logDirectory))
            {
                logFile = Path.Combine(logDirectory, DEVICE_INIT_LOG);
            }
            else
            {
                logFile = Path.Combine(InputData.WorkingDirectory, DEVICE_INIT_LOG);
            }
            // end added /////

            try
            {
                using (StreamWriter writer = new StreamWriter(logFile))
                {
                    writer.WriteLine(string.Format("PinPad Device {0} initialization started on {1} at {2}",
                        InputData.DeviceTypeName, DateTime.Now.ToShortDateString(), DateTime.Now.ToShortTimeString()));
                    writer.WriteLine("Result: initialization is OK");   // added on 02/05/2018
                    writer.Close();
                }
            }
            catch (FileNotFoundException ex)
            {
                error = ex.Message.ToString();
            }
            catch (IOException ex)
            {
                error = ex.Message.ToString();
            }
            catch (Exception ex)
            {
                error = ex.Message.ToString();
            }
            finally
            {
                if (!string.IsNullOrEmpty(error))
                {
                    WriteToErrorsLog(error);
                }
            }

            return string.IsNullOrEmpty(error);
        }

        private bool WriteDeviceErrorsLog(int code = -1)
        {
            string error    = string.Empty;
            string logFile  = string.Empty;
            // added on 04/03/2018 : /////
            string logDirectory = Path.Combine(InputData.WorkingDirectory, ASHR_LOG_DIRECTORY);
            if (Directory.Exists(logDirectory))
            {
                logFile = Path.Combine(logDirectory, DEVICE_FAIL_LOG);
            }
            else
            {
                logFile = Path.Combine(WorkingDirectory, DEVICE_FAIL_LOG);
            }
            // end added /////

            try
            {

                using (StreamWriter writer = new StreamWriter(logFile, true))   // corrected on 22/05/2017
                {
                    if (code != -1)
                    {
                        writer.WriteLine(string.Format("Batch EMV failed on {0} at {1}. Return Code = {2}",
                            DateTime.Now.ToShortDateString(), DateTime.Now.ToShortTimeString(), code));
                    }
                    else
                    {
                        writer.WriteLine(string.Format("PinPad Device {0} initialization failed on {1} at {2}",
                            InputData.DeviceTypeName, DateTime.Now.ToShortDateString(), DateTime.Now.ToShortTimeString()));
                    }
                    writer.Close();
                }
            }
            catch (FileNotFoundException ex)
            {
                error = ex.Message.ToString();
            }
            catch (IOException ex)
            {
                error = ex.Message.ToString();
            }
            catch (Exception ex)
            {
                error = ex.Message.ToString();
            }
            finally
            {
                if (!string.IsNullOrEmpty(error))
                {
                    WriteToErrorsLog(error);
                }
            }

            return string.IsNullOrEmpty(error);
        }

        internal protected static void WriteToErrorsLog(string error)
        {
            string innerError   = string.Empty;
            // added on 05/03/2018 : /////
            string logDirectory = Path.Combine(InputData.WorkingDirectory, ASHR_LOG_DIRECTORY);
            string statLog = string.Empty, currLog = string.Empty;

            if (Directory.Exists(logDirectory))
            {
                statLog = Path.Combine(logDirectory, ASH_ERRORS_ST_LOG);
                currLog = Path.Combine(logDirectory, ASH_ERRORS_LOG);
            }
            else
            {
                statLog = Path.Combine(InputData.WorkingDirectory, ASH_ERRORS_ST_LOG);
                currLog = Path.Combine(InputData.WorkingDirectory, ASH_ERRORS_LOG);
            }
            // end added /////

            try
            {
                using (StreamWriter writer = new StreamWriter(statLog, true))
                {
                    writer.WriteLine(string.Format("{0} {1} | {2}", 
                        DateTime.Now.ToShortDateString(), DateTime.Now.ToShortTimeString(), error));
                    writer.Close();
                }
                using (StreamWriter writer = new StreamWriter(currLog))
                {
                    writer.WriteLine(string.Format("{0} {1} | {2}",
                        DateTime.Now.ToShortDateString(), DateTime.Now.ToShortTimeString(), error));
                    writer.Close();
                }
            }
            catch (FileNotFoundException ex)
            {
                innerError = ex.Message.ToString();
            }
            catch (IOException ex)
            {
                innerError = ex.Message.ToString();
            }
            catch (Exception ex)
            {
                innerError = ex.Message.ToString();
            }
            finally
            {
                if (!string.IsNullOrEmpty(innerError))
                {
                    MessageBox.Show("Failed to write error into errors log:\n" + innerError);
                }
            }
        }

        internal protected static void WriteToApplicationLog(string status, bool append = true)
        {
            string error = string.Empty;
            // added on 04/03/2018 : /////
            string logDirectory = Path.Combine(InputData.WorkingDirectory, ASHR_LOG_DIRECTORY);
            string statLog = string.Empty, currLog = string.Empty;
            if (Directory.Exists(logDirectory))
            {
                statLog = Path.Combine(logDirectory, ASHRAIT_APP_ST_LOG);
                currLog = Path.Combine(logDirectory, ASHRAIT_APP_LOG);
            }
            else
            {
                statLog = Path.Combine(InputData.WorkingDirectory, ASHRAIT_APP_ST_LOG);
                currLog = Path.Combine(InputData.WorkingDirectory, ASHRAIT_APP_LOG);
            }
            // end added /////

            try
            {
                using (StreamWriter writer = new StreamWriter(currLog, append))
                {
                    writer.WriteLine(string.Format("{0} {1} | {2}",
                        DateTime.Now.ToShortDateString(), DateTime.Now.ToShortTimeString(), status));
                    writer.Close();
                }
                // added on 05/03/2018 : /////////////
                using (StreamWriter writer = new StreamWriter(statLog, true))
                {
                    writer.WriteLine(string.Format("{0} {1} | {2}",
                        DateTime.Now.ToShortDateString(), DateTime.Now.ToShortTimeString(), status));
                    writer.Close();
                }
                // end added /////////////////////////
            }
            catch (FileNotFoundException ex)
            {
                error = ex.Message.ToString();
            }
            catch (IOException ex)
            {
                error = ex.Message.ToString();
            }
            catch (Exception ex)
            {
                error = ex.Message.ToString();
            }
            finally
            {
                if (!string.IsNullOrEmpty(error))
                {
                    WriteToErrorsLog(error);
                }
            }
        }

        private void OnInitInputData()
         {
            InputData.Amount                = (Program.Amount != null && Program.Amount > 0) ? string.Format("{0:0.00}", Program.Amount) : string.Empty; // formatted string instead simple convertion (Program.Amount).ToString(); - corrected on 24/01/2018
            InputData.AshPath               = Program.AshPath ?? string.Empty;  // added on 15/08/2017; corrected on 29/08/2017
            InputData.CompanyCode           = Program.CompanyCode;  // added on 14/02/2018
            InputData.Cancel                = false;
            InputData.CreditType            = DEF_CREDIT_TYPE;
            InputData.TranType              = DEF_CHARGE_TYPE;
            InputData.Currency              = DEFAULT_CURCODE;
            InputData.Address               = "";
            InputData.ZipCode               = "";
            InputData.Initialization        = false;
            InputData.StartBatch            = false;
            InputData.DownloadPP            = false;
            InputData.StatView              = false;    // added on 21/12/2017
            InputData.OperMode              = 0;        // basic operation; 1 - operation with data extraction
            InputData.InputPan              = DEF_DATA_SOURCE;   // "PinPad";
            //InputData.MTI                 = "100";    // commented on 06/02/2018
            InputData.RetailerNr            = GetRetailerNumber();
            InputData.StationNr             = GetStationNumber();
            //InputData.SerialPort            = GetUsedCommPort();
            //InputData.DeviceTypeName        = GetUsedPinPadDevice();    // added on 31/12/2017
            GetUsedPinPadAndPort(); // added on 02/05/2018
            // conditions added on 04/03/2018 : /////
            if (string.IsNullOrEmpty(InputData.WorkingDirectory))
                InputData.WorkingDirectory      = Path.GetDirectoryName(Assembly.GetEntryAssembly().Location);  // added on 01/02/2018
            if (string.IsNullOrEmpty(InputData.CurrentDirectory))
                InputData.CurrentDirectory      = Directory.GetCurrentDirectory();  // added on 04/03/2018
            // end conditions added /////
            InputData.PrintReceiptClient    = true; // added on 12/02/2018
            InputData.PrintReceiptDealer    = true; // added on 12/02/2018
            InputData.AuthorizationNo       = "";   // added on 12/02/2018
            InputData.OriginalUid           = Program.Uid;  //"";   // added on 14/02/2018; corrected on 16/04/2018
            InputData.PanEntryMode          = DEF_PAN_ENTRY_MODE;   // added on 20/02/2018
            InputData.ID                    = "";   // added on 21/02/2018
            InputData.CVV2                  = "";   // added on 21/02/2018
            InputData.ExpirationDate        = "";   // added on 21/02/2018
            InputData.ClientInputPan        = "";   // added on 21/02/2018
            InputData.SecondaryAshrait      = Program.SecondaryAshrait;         // added on 01/06/2021
            InputData.NoPayment             = Program.NumPayment.ToString();    // added on 01/06/2021
        }

        internal protected static bool CheckProgramLogDirectory()
        {

            if (string.IsNullOrEmpty(InputData.WorkingDirectory))
            {
                InputData.WorkingDirectory = Path.GetDirectoryName(Assembly.GetEntryAssembly().Location);
            }

            bool status = true;
            string error = string.Empty;
            string logDirectory = Path.Combine(InputData.WorkingDirectory, ASHR_LOG_DIRECTORY);
            if (!Directory.Exists(logDirectory))
            {
                try
                {
                    Directory.CreateDirectory(logDirectory);
                }
                catch (DirectoryNotFoundException ex)
                {
                    error = ex.Message;
                }
                catch (IOException ex)
                {
                    error = ex.Message;
                }
                catch (Exception ex)
                {
                    error = ex.Message;
                }
                finally
                {
                    if (!string.IsNullOrEmpty(error))
                    {
                        MessageBox.Show("Failed to reach program log directory:\n" + error);
                        status = false;
                    }
                }
            }

            return status;
        }

        private string GetRetailerNumber()
        {
            string ret  = string.Empty;
            string err  = string.Empty;
            try
            {
                XmlDocument doc = new XmlDocument();
                doc.Load(Path.Combine(WorkingDirectory, START_XML_FILE));    // corrected on 22/05/2017
                ret = doc.GetElementsByTagName("RetailerNumber")[0].InnerText.ToString();
            }
            catch (XmlException ex)
            {
                err = ex.Message.ToString();
            }
            catch (Exception ex)
            {
                err = ex.Message.ToString();
            }
            finally
            {
                if (!string.IsNullOrEmpty(err))
                {
                    WriteToErrorsLog(err);
                }
            }

            return ret ?? DEF_RETAILERNUM;
        }

        private string GetStationNumber()
        {
            string ret  = string.Empty;
            string err  = string.Empty;
            try
            {
                XmlDocument doc = new XmlDocument();
                //doc.Load(Path.Combine(Directory.GetCurrentDirectory(), TERM_XML_FILE));   // commented on 22/05/2017
                doc.Load(Path.Combine(WorkingDirectory, TERM_XML_FILE)); // corrected on 22/05/2017
                ret = doc.GetElementsByTagName("TermNo")[0].InnerText.ToString();
            }
            catch (XmlException ex)
            {
                err = ex.Message.ToString();
            }
            catch (Exception ex)
            {
                err = ex.Message.ToString();
            }
            finally
            {
                if (!string.IsNullOrEmpty(err))
                {
                    WriteToErrorsLog(err);
                }
            }

            return ret ?? DEF_TERMINALNUM;
        }

        private string GetUsedCommPort()
        {
            string error    = null;
            string portNum  = null;
            //string logFile  = Path.Combine(Directory.GetCurrentDirectory(), USED_COMM_PORT);  // commented on 22/05/2017
            string logFile = Path.Combine(WorkingDirectory, USED_COMM_PORT); // corrected on 22/05/2017

            try
            {
                if (File.Exists(logFile))
                {
                    using (StreamReader reader = new StreamReader(logFile))
                    {
                        string line = reader.ReadLine();
                        if (!string.IsNullOrEmpty(line))
                        {
                            portNum = line.Split('=')[1];
                        }
                        reader.Close();
                    }
                }
            }
            catch (DirectoryNotFoundException ex)
            {
                error = ex.Message.ToString();
            }
            catch (FileNotFoundException ex)
            {
                error = ex.Message.ToString();
            }
            catch (Exception ex)
            {
                error = ex.Message.ToString();
            }
            finally
            {
                if (!string.IsNullOrEmpty(error))
                {
                    WriteToErrorsLog(error);
                }
            }

            return portNum ?? DEFAULT_PORT;
        }

        private void SetUsedPort()
        {
            string error    = null;
            //string logFile  = Path.Combine(Directory.GetCurrentDirectory(), USED_COMM_PORT);  // commented on 22/05/2017
            string logFile = Path.Combine(WorkingDirectory, USED_COMM_PORT); // corrected on 22/05/2017

            try
            {
                if (File.Exists(logFile))
                {
                    File.Delete(logFile);
                }
                using (StreamWriter writer = new StreamWriter(logFile))
                {
                    string line = string.Format("SerialCommPort={0}", InputData.SerialPort);
                    writer.WriteLine(line);
                    writer.Close();
                }
            }
            catch (DirectoryNotFoundException ex)
            {
                error = ex.Message.ToString();
            }
            catch (FileNotFoundException ex)
            {
                error = ex.Message.ToString();
            }
            catch (Exception ex)
            {
                error = ex.Message.ToString();
            }
            finally
            {
                if (!string.IsNullOrEmpty(error))
                {
                    WriteToErrorsLog(error);
                }
            }
        }

        internal protected static void ClearLog(string logFileName = ASHRAIT_APP_ST_LOG)
        {
            //string logFilePath = Path.Combine(Directory.GetCurrentDirectory(), logFileName);  // commented on 22/05/2017
            string logFilePath = Path.Combine(WorkingDirectory, logFileName);   // corrected on 22/05/2017
            string error = null;

            try
            {
                if (File.Exists(logFilePath))
                {
                    File.Delete(logFilePath);
                }
            }
            catch (DirectoryNotFoundException ex)
            {
                error = ex.Message.ToString();
            }
            catch (FileNotFoundException ex)
            {
                error = ex.Message.ToString();
            }
            catch (Exception ex)
            {
                error = ex.Message.ToString();
            }
            finally
            {
                if (!string.IsNullOrEmpty(error))
                {
                    MessageBox.Show(string.Format("Failed to clear operation log file \"{0}\" :\t{1}", logFilePath, error));
                }
            }
        }

        private string GetUsedPinPadDevice()
        {
            string error = null;
            string pinPadDevice = null;
            string logFile = Path.Combine(WorkingDirectory, USED_PINPAD_DEVICE);

            try
            {
                if (File.Exists(logFile))
                {
                    using (StreamReader reader = new StreamReader(logFile))
                    {
                        string line = reader.ReadLine();
                        if (!string.IsNullOrEmpty(line))
                        {
                            pinPadDevice = line.Split('=')[1];
                        }
                        reader.Close();
                    }
                }
            }
            catch (DirectoryNotFoundException ex)
            {
                error = ex.Message.ToString();
            }
            catch (FileNotFoundException ex)
            {
                error = ex.Message.ToString();
            }
            catch (Exception ex)
            {
                error = ex.Message.ToString();
            }
            finally
            {
                if (!string.IsNullOrEmpty(error))
                {
                    WriteToErrorsLog(error);
                }
            }

            return pinPadDevice ?? DEFAULT_PP_DEVICE;
        }

        private void SetUsedPinPadDevice()
        {
            string error = null;
            string logFile = Path.Combine(WorkingDirectory, USED_PINPAD_DEVICE);

            try
            {
                if (File.Exists(logFile))
                {
                    File.Delete(logFile);
                }
                using (StreamWriter writer = new StreamWriter(logFile))
                {
                    string line = string.Format("PinPadDevice={0}", InputData.DeviceTypeName);
                    writer.WriteLine(line);
                    writer.Close();
                }
            }
            catch (DirectoryNotFoundException ex)
            {
                error = ex.Message.ToString();
            }
            catch (FileNotFoundException ex)
            {
                error = ex.Message.ToString();
            }
            catch (Exception ex)
            {
                error = ex.Message.ToString();
            }
            finally
            {
                if (!string.IsNullOrEmpty(error))
                {
                    WriteToErrorsLog(error);
                }
            }
        }

        internal protected static bool ChekPinPadDeviceConformity(EMVINTERFACEDLL deal = null)
        {
            string serialNumber = "", softwareVersion = "";
            if (deal == null)
            {
                deal = new EMVINTERFACEDLL();
                deal.path.workingDirectory = InputData.WorkingDirectory;
                deal.serialCommPort = InputData.SerialPort;
                deal.pinpadDriverType = GetPinPadDriverType();
            }

            deal.PinPadGetDetails(InputData.WorkingDirectory, InputData.SerialPort, ref serialNumber, ref softwareVersion);
            if (string.IsNullOrEmpty(serialNumber) || string.IsNullOrEmpty(softwareVersion))
            {
                MessageBox.Show("סוג של מכשיר הפינפד אשר נמצא בשימוש אינו תואם לסוג מכשיר שנבחר בממשק משתמש. נא לבחור מכשיר המתאים",
                    APPLICATION_NAME, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return false;
            }

            return true;
        }

        public static PINPADTYPE GetPinPadDriverType()
        {
            PINPADTYPE pinPadType = PINPADTYPE.verifone;
            switch (InputData.DeviceType)
            {
                case (int)InputData.DeviceTypes.Verifone:
                    pinPadType = PINPADTYPE.verifone;
                    break;
                case (int)InputData.DeviceTypes.Uicpp791:
                    pinPadType = PINPADTYPE.Uicpp791;
                    break;
                case (int)InputData.DeviceTypes.Caspit:
                    pinPadType = PINPADTYPE.Caspit;
                    break;
                case (int)InputData.DeviceTypes.XACpp8006:
                    pinPadType = PINPADTYPE.JbXACpp8006;
                    break;
                case (int)InputData.DeviceTypes.XPAXs300:
                    pinPadType = PINPADTYPE.EditecPAXs300;
                    break;
                case (int)InputData.DeviceTypes.VerifoneVx805:
                    pinPadType = PINPADTYPE.VerifoneVx805;
                    break;
            }

            return pinPadType;
        }

        private void PrintReceipt()
        {
            if (InputData.PrintReceiptClient)
                OnPrintReceipt((int) ReceiptCopyType.Client);
            if (InputData.PrintReceiptDealer)
                OnPrintReceipt((int) ReceiptCopyType.Dealer);

            // TEST
            //using (StreamReader streamToPrint = new StreamReader(Path.Combine(InputData.WorkingDirectory, RECEIPT_FILE_SET[(int)ReceiptCopyType.Client])))
            //{
            //    PrintDialog printDlg = new PrintDialog();
            //    PrintDocument printDoc = new PrintDocument();
            //    printDoc.DocumentName = "Print Document";
            //    printDlg.Document = printDoc;
            //    printDlg.AllowSelection = true;
            //    printDlg.AllowSomePages = true;
            //    //Call ShowDialog
            //    if (printDlg.ShowDialog() == DialogResult.OK)
            //    {
            //        printDoc.PrinterSettings.PrinterName = printDlg.PrinterSettings.PrinterName;
            //        printDoc.Print();
            //    }
            //    streamToPrint.Close();
            //}
            // END TEST
        }

        private void OnPrintReceipt(int category)
        {
            string error    = string.Empty;
            ProcessStartInfo processInfo = new ProcessStartInfo();
            if (processInfo != null)
            {
                processInfo.UseShellExecute = true;
                processInfo.CreateNoWindow = true;
                processInfo.WindowStyle = ProcessWindowStyle.Hidden;
                processInfo.Verb = "print";
                processInfo.FileName = Path.Combine(InputData.WorkingDirectory, RECEIPT_FILE_SET[category]);
                using (Process process = new Process())
                {
                    if (process != null)
                    {
                        process.StartInfo = processInfo;
                        try
                        {
                            process.Start();
                        }
                        catch (DirectoryNotFoundException ex)
                        {
                            error = string.Format("Failed to print file {0}:\n{1}", RECEIPT_FILE_SET[category], ex.Message);
                        }
                        catch (FileNotFoundException ex)
                        {
                            error = string.Format("Failed to print file {0}:\n{1}", RECEIPT_FILE_SET[category], ex.Message);
                        }
                        catch (Exception ex)
                        {
                            error = string.Format("Failed to print file {0}:\n{1}", RECEIPT_FILE_SET[category], ex.Message);
                        }
                        finally
                        {
                            if (!string.IsNullOrEmpty(error))
                                MessageBox.Show(error);
                            process.Close();
                        }
                    }
                }
            }
        }

        // added on 28/02/2018: //
        internal protected static string CheckPinPadDevice(string selectedPPDName = null)
        {
            string error = string.Empty;
            EMVINTERFACEINPUT inputObj = new EMVINTERFACEINPUT();
            EMVINTERFACEDLL deal = new EMVINTERFACEDLL();
            // added on 13/03/2018 : /////
            string serialNumber     = string.Empty, softwareVersion = string.Empty, ppd_path;
            deal.pinpadDriverType   = GetPinPadDriverType();
            deal.serialCommPort     = InputData.SerialPort;

            bool ret = deal.PinPadGetDetails(InputData.WorkingDirectory, InputData.SerialPort, ref serialNumber, ref softwareVersion);
            if (!ret || string.IsNullOrEmpty(serialNumber) || string.IsNullOrEmpty(softwareVersion) || serialNumber == "00000000" || softwareVersion == "000000")
            {
                StringBuilder sbError = new StringBuilder();
                sbError.Append(":כישלון בחיבור למכשיר הפינפד. סיבות האפשריות");
                sbError.Append('\n');
                sbError.Append("א) פורט חיבור הנבחר לא נכון");
                sbError.Append('\n');
                sbError.Append("ב) סוג של מכשיר הפינפד אינו תואם לסוג הנבחר");
                sbError.Append('\n');
                sbError.Append(".נא לבחור מכשיר או/ופורט המתאים");
                error = sbError.ToString();
                sbError.Clear();
                MessageBox.Show(error, "PinPad Device or Serial Port Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                WriteToErrorsLog(error);
            }
            else
            {
                ppd_path = deal.path.workingDirectory;  // added on 30/04/2018
                if (string.IsNullOrEmpty(selectedPPDName))
                {
                    string status = string.Format("PinPad Type:     \t {0}\nSerial Number:   \t {1}\nSofrware Version:\t {2}", 
                        deal.pinpadDriverType, serialNumber, softwareVersion);
                    MessageBox.Show(status, "נתוני מכשיר");
                }
            }
            // end added on 13/03/2018 /////

            return error;
        }

        private string GetOutputLogStatusString(ref StringBuilder sbStatus, EMVINTERFACEOUTPUT Output, EMVINTERFACEINPUT Input)
        {
            string panEntryMode     = string.IsNullOrEmpty(Output.panEntryMode.valueTag) ? string.Empty : string.Format("{0:00}", Convert.ToInt16(Output.panEntryMode.valueTag));   // added on 24/04/2018
            OutputDataNotes Notes   = OutputDataNotes.GetOutputDataNotesInstance();
            if (Notes != null)
            {
                DateTime operationDate = InputData.GetOperationDate(Output.dateTime.valueTag);
                sbStatus.AppendFormat("Ashrait Status: \t{0}\r\n", Output.ashStatus.valueTag + " - " + Output.ashStatusDes.valueTag);
                sbStatus.AppendFormat("Pan (Card Number): \t{0}\r\n", Output.pan.valueTag);
                sbStatus.AppendFormat("cardName: \t{0}\r\n", Output.cardName.valueTag);
                sbStatus.AppendFormat("retailer: \t{0}\r\n", Output.retailer.valueTag);
                sbStatus.AppendFormat("terminalName: \t{0}\r\n", Output.terminalName.valueTag);
                sbStatus.AppendFormat("amount (agorot): \t{0}\r\n", Output.amount.valueTag.TrimStart('0')); // corrected on 17/08/2020
                sbStatus.AppendFormat("tranType (bisclass): \t{0} {1}\r\n", Output.tranType.valueTag.TrimStart('0'),    // corrected on 17/08/2020 
                    Notes.GetValueDescription(Output.tranType.nameTag, string.IsNullOrEmpty(Output.tranType.valueTag) ? "00" : string.Format("{0:00}", Convert.ToInt16(Output.tranType.valueTag))));
                sbStatus.AppendFormat("creditTerms (credclass): \t{0} {1}\r\n", Output.creditTerms.valueTag, Notes.GetValueDescription(Output.creditTerms.nameTag, Output.creditTerms.valueTag));
                sbStatus.AppendFormat("authManpikNo (ishur No): \t{0}\r\n", Output.authManpikNo.valueTag);
                sbStatus.AppendFormat("expirationDate: \t{0}\r\n", InputData.ExpDate ?? InputData.GetExpirationDate(Output.expirationDate.valueTag));
                sbStatus.AppendFormat("brand: \t{0} {1}\r\n", Output.brand.valueTag, Notes.GetValueDescription(Output.brand.nameTag, Output.brand.valueTag));
                sbStatus.AppendFormat("currency: \t{0}\r\n", Output.currency.valueTag);
                sbStatus.AppendFormat("currencyName: \t{0}\r\n", string.IsNullOrEmpty(Output.currencyName.valueTag) ? Notes.GetValueDescription(Output.currency.nameTag, Output.currency.valueTag) : Output.currencyName.valueTag);
                sbStatus.AppendFormat("compRetailerNum (מספר עסק בחברת האשראי) \t{0}\r\n", Output.compRetailerNum.valueTag);
                sbStatus.AppendFormat("solek: \t{0} {1}\r\n", Output.solek.valueTag, Notes.GetValueDescription(Output.solek.nameTag, Output.solek.valueTag));
                sbStatus.AppendFormat("manpik: \t{0} {1}\r\n", Output.manpik.valueTag,
                    Notes.GetValueDescription(Output.manpik.nameTag, string.IsNullOrEmpty(Output.manpik.valueTag) ? "09" : string.Format("{0:00}", Convert.ToInt16(Output.manpik.valueTag))));
                sbStatus.AppendFormat("parameterJ: \t{0}\r\n", Output.parameterJ.valueTag);
                //sbStatus.AppendFormat("track2: \t{0}\r\n", Output.track2.valueTag);
                sbStatus.AppendFormat("responseId: \t{0} {1}\r\n", Output.responseId.valueTag, Notes.GetValueDescription(Output.responseId.nameTag, Output.responseId.valueTag));
                sbStatus.AppendFormat("responseCvv2: \t{0} {1}\r\n", Output.responseCvv2.valueTag, Notes.GetValueDescription(Output.responseCvv2.nameTag, Output.responseCvv2.valueTag));
                sbStatus.Append("-------------------------\r\n");
                sbStatus.AppendFormat("fileNo: \t{0}\r\n", Output.fileNo.valueTag);
                sbStatus.AppendFormat("termNo: \t{0}\r\n", Output.termNo.valueTag);
                sbStatus.AppendFormat("termSeq: \t{0}\r\n", Output.termSeq.valueTag);
                sbStatus.Append("-------------------------\r\n");
                sbStatus.AppendFormat("shovar: \t{0} (fileNo & termNo & termSeq)\r\n", Output.fileNo.valueTag + Output.termNo.valueTag + Output.termSeq.valueTag);
                sbStatus.Append("=========================\r\n");
                sbStatus.AppendFormat("panEntryMode: \t{0} {1}\r\n", panEntryMode, Notes.GetValueDescription(Output.panEntryMode.nameTag, panEntryMode));   // corrected on 24/04/2018
                sbStatus.AppendFormat("authCodeSolek: \t{0} {1}\r\n", Output.authCodeSolek.valueTag, Notes.GetValueDescription(Output.authCodeSolek.nameTag, Output.authCodeSolek.valueTag));
                sbStatus.AppendFormat("authCodeManpik: \t{0} {1}\r\n", Output.authCodeManpik.valueTag, Notes.GetValueDescription(Output.authCodeManpik.nameTag, Output.authCodeManpik.valueTag));
                sbStatus.AppendFormat("Sertified by (גורם מאשר) \t{0}\r\n", InputData.GetAuthorizationFactor(Output.authCodeManpik.valueTag));
                sbStatus.AppendFormat("noPayments: \t{0}\r\n", Output.noPayments.valueTag);
                sbStatus.AppendFormat("firstPayment: \t{0}\r\n", Output.firstPayment.valueTag);
                sbStatus.AppendFormat("notFirstPayment: \t{0}\r\n", Output.notFirstPayment.valueTag);
                sbStatus.AppendFormat("telNoCom (phone number of solek): \t{0}\r\n", Output.telNoCom.valueTag);
                sbStatus.AppendFormat("Spec.Type: \t{0} {1}\r\n", Output.spType.valueTag, 
                    Notes.GetValueDescription(Output.spType.nameTag, string.IsNullOrEmpty(Output.spType.valueTag) ? "00" : string.Format("{0:00}", Convert.ToInt16(Output.spType.valueTag))));
                sbStatus.AppendFormat("mustTz: \t{0} {1}\r\n", Output.mustTz.valueTag, Notes.GetValueDescription(Output.mustTz.nameTag, Output.mustTz.valueTag));
                sbStatus.AppendFormat("mustCvv: \t{0} {1}\r\n", Output.mustCvv.valueTag, Notes.GetValueDescription(Output.mustCvv.nameTag, Output.mustCvv.valueTag));
                sbStatus.AppendFormat("appVersion: \t{0}\r\n", Output.appVersion.valueTag);
                sbStatus.AppendFormat("UID: \t{0}\r\n", Output.uid.valueTag);
                sbStatus.AppendFormat("aid (זיהוי יישום בשבב): \t{0}\r\n", Output.aid.valueTag);
                sbStatus.AppendFormat("RRN: \t{0}\r\n", Output.rrn.valueTag);
                sbStatus.AppendFormat("atc (סידורי ש) \t{0}\r\n", Output.atc.valueTag);
                sbStatus.AppendFormat("cardSeqNumber (סידורי כ) \t{0}\r\n", Output.cardSeqNumber.valueTag);
                sbStatus.AppendFormat("TSI: \t{0}\r\n", Output.tsi.valueTag);
                sbStatus.AppendFormat("ARC: \t{0}\r\n", Output.arc.valueTag);
                sbStatus.AppendFormat("TVR: \t{0}\r\n", Output.tvr.valueTag);
                sbStatus.AppendFormat("MTI IN: \t{0} {1}\r\n", Input.mti, Notes.GetValueDescription(Output.mti.nameTag, Input.mti));    // added to replace previous definition on 11/12/2018
                sbStatus.AppendFormat("MTI OUT: \t{0} {1}\r\n", Output.mti.valueTag.Substring(1, 3), Notes.GetValueDescription(Output.mti.nameTag, Output.mti.valueTag.Substring(1, 3)));   // corrected on 11/12/2018
                sbStatus.AppendFormat("telAuthAbility: \t{0} {1}\r\n", Output.telAuthAbility.valueTag, Notes.GetValueDescription(Output.telAuthAbility.nameTag, Output.telAuthAbility.valueTag));
                sbStatus.AppendFormat("verifiedByPin: \t{0}\r\n", Output.verifiedByPin.valueTag);
                sbStatus.AppendFormat("DateTime: \t{0}", operationDate.ToShortDateString() + " " + operationDate.ToShortTimeString());
            }
            return sbStatus.ToString();
        }

        // added on 02/05/2018 : //
        internal protected static bool UpdateAshraitPinPadPortIniFile()
        {
            bool ret = true;
            string error = string.Empty;
            string pinPadData, comPortData;
            if (string.IsNullOrEmpty(WorkingDirectory))
            {
                WorkingDirectory = Path.GetDirectoryName(Assembly.GetEntryAssembly().Location);
            }
            string pinPadDataFile   = Path.Combine(WorkingDirectory, USED_PINPAD_DEVICE);
            string comPortDataFile  = Path.Combine(WorkingDirectory, USED_COMM_PORT);

            try
            {
                if (File.Exists(comPortDataFile) && File.Exists(pinPadDataFile))
                {
                    using (StreamReader reader = new StreamReader(comPortDataFile))
                    {
                        comPortData = reader.ReadLine();
                        reader.Close();
                    }
                    using (StreamReader reader = new StreamReader(pinPadDataFile))
                    {
                        pinPadData = reader.ReadLine();
                        reader.Close();
                    }
                    using (StreamWriter writer = new StreamWriter(Path.Combine(WorkingDirectory, ASHRAIT_INI_FILE), false))
                    {
                        writer.WriteLine(comPortData ?? string.Format("SerialComPort={0}", DEFAULT_PORT));
                        writer.WriteLine(pinPadData ?? string.Format("PinPadDevice={0}", DEFAULT_PP_DEVICE));
                        writer.Flush();
                        writer.Close();
                    }
                    File.Delete(comPortDataFile);
                    File.Delete(pinPadDataFile);
                }
            }
            catch (DirectoryNotFoundException ex)
            {
                error = ex.Message.ToString();
            }
            catch (FileNotFoundException ex)
            {
                error = ex.Message.ToString();
            }
            catch (IOException ex)
            {
                error = ex.Message.ToString();
            }
            catch (Exception ex)
            {
                error = ex.Message.ToString();
            }
            finally
            {
                if (!string.IsNullOrEmpty(error))
                {
                   ret = false;
                }
            }

            return ret;
        }

        private void GetUsedPinPadAndPort()
        {
            string error = null;
            string line = null;
            string logFile = Path.Combine(WorkingDirectory, ASHRAIT_INI_FILE);

            try
            {
                if (File.Exists(logFile))
                {
                    using (StreamReader reader = new StreamReader(logFile))
                    {
                        while ((line = reader.ReadLine()) != null)
                        {
                            if (line.Contains("SerialCommPort="))
                                InputData.SerialPort = line.Split('=')[1] ?? DEFAULT_PORT;
                            else if (line.Contains("PinPadDevice="))
                                InputData.DeviceTypeName = line.Split('=')[1] ?? DEFAULT_PP_DEVICE;
                        }
                        reader.Close();
                    }
                }
            }
            catch (DirectoryNotFoundException ex)
            {
                error = ex.Message.ToString();
            }
            catch (FileNotFoundException ex)
            {
                error = ex.Message.ToString();
            }
            catch(IOException ex)
            {
                error = ex.Message.ToString();
            }
            catch (Exception ex)
            {
                error = ex.Message.ToString();
            }
            finally
            {
                if (!string.IsNullOrEmpty(error))
                {
                    WriteToErrorsLog(error);
                }
            }
        }

        private void SetUsedPinPadAndPort()
        {
            string error = null;

            try
            {
                using (StreamWriter writer = new StreamWriter(Path.Combine(WorkingDirectory, ASHRAIT_INI_FILE), false))
                {
                    writer.WriteLine(string.Format("SerialCommPort={0}", InputData.SerialPort));
                    writer.WriteLine(string.Format("PinPadDevice={0}", InputData.DeviceTypeName));
                    writer.Close();
                }
            }
            catch (DirectoryNotFoundException ex)
            {
                error = ex.Message.ToString();
            }
            catch (FileNotFoundException ex)
            {
                error = ex.Message.ToString();
            }
            catch (IOException ex)
            {
                error = ex.Message.ToString();
            }
            catch (Exception ex)
            {
                error = ex.Message.ToString();
            }
            finally
            {
                if (!string.IsNullOrEmpty(error))
                {
                    WriteToErrorsLog(error);
                }
            }
        }
        // end added //

        // TEST 
        public static void CancelFunc(Object pinpad = null)
        {
            EMVINTERFACEINPUT inputObj = new EMVINTERFACEINPUT();
            EMVINTERFACEGLOBAL globalObj = new EMVINTERFACEGLOBAL();
            EMVINTERFACEDLL deal = new EMVINTERFACEDLL();
            EMVPINPAD pinpadObj = (EMVPINPAD)pinpad;
            deal.ForceStop(inputObj, pinpadObj, ref globalObj, false);
            deal.PinPadCancel(InputData.WorkingDirectory, InputData.SerialPort, pinpadObj);
        }
        // END TEST
        #endregion auxiliar_functions
    }

}