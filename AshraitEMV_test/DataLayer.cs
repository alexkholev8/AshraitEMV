using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Data;
using System.Data.Odbc;
using System.Data.SqlClient;
using System.IO;
using System.Windows.Forms;
//using EmvInterface;
using System.Reflection;
using System.Diagnostics;

namespace AshraitEMV_test
{
    class DataLayer
    {
        #region constants_and_defaults
        private const string INI_FILE_NAME      = "oow.ini";
        private const string DB_SECTION_KEY     = "[Database]";
        private const string DB_LINE_KEY        = "DbParm=ConnectString='";
        private const string PARAM_LINE_CODE    = "@line_code";
        private const string VERSION_CHECK_QRY  = "select @@version from dummy";
        private const string AUTHENTICATION_QRY = "SET TEMPORARY OPTION CONNECTION_AUTHENTICATION='Company=RR Systems;Application=Medical;Signature=000fa55157edb8e14d818eb4fe3db41447146f1571g39f4655dbd367a13689ceda04c5a1af8771cdd54'";
        private const string AUTHENTICATION_ERR = " Failed during Authentication";
        private const string CONNECTION_ERROR   = "ODBC Connection Failed";
        private const string ODBC_COMMAND_ERROR = "ODBC Command Failed";
        private const string CONNECTION_STRING  = @"DSN=oow;Automatic_Timestamp=ON;SuppressWarnings=YES";   // DSN=temp
        private const string EMV_TRANS_ERROR    = "עסקה לא אושרה";

        private const string SELECT_ALL_DEALS   = @"SELECT trim(t_ck.masofname) as [שם מסוף], trim(t_ck.compname) as [סוג כרטיס], t_ck.ckdate as [תאריך עסקה], 
                                                    (SELECT t_log_ashrait.i_account as [מספר כרטיס אשראי] FROM creator.t_log_ashrait WHERE t_log_ashrait.logkod = t_ck.ashkod_log),
                                                    t_ck.nuaccount as [ארבע ספרות אחרונות], t_ck.curramount as [סכום עסקה ש''ח], t_ck.emv_uid as [מספר מזהה] FROM creator.t_ck 
                                                    WHERE t_ck.cokod = {0} AND t_ck.cktype = 'CREDIT_C' AND t_ck.ofacctype = 'CUST'" +
                                                    " AND t_ck.emv_mti = '100'" +
                                                    " ORDER BY t_ck.ckdate DESC";
        private const string SELECT_COMPANIES   = @"SELECT DISTINCT TRIM(t_ck.compname) as compname FROM creator.t_ck WHERE t_ck.cokod = {0} AND t_ck.cktype = 'CREDIT_C' AND t_ck.ofacctype = 'CUST'" +
                                                    " AND t_ck.emv_mti = '100'" +
                                                    " AND LEN(TRIM(t_ck.compname)) > 0 ORDER BY compname";
        private const string SELECT_TERMINALS   = @"SELECT DISTINCT TRIM(t_ck.masofname) as terminal FROM creator.t_ck WHERE t_ck.cokod = {0} AND t_ck.cktype = 'CREDIT_C' AND t_ck.ofacctype = 'CUST'" +
                                                    " AND t_ck.emv_mti = '100'"+
                                                    " AND LEN(TRIM(t_ck.masofname)) > 0 ORDER BY terminal";
        private const string SELECT_ACCOUNTS    = @"SELECT DISTINCT TRIM(t_log_ashrait.i_account) as [client pan] FROM creator.t_log_ashrait WHERE t_log_ashrait.emv_mti IS NOT NULL" +
                                                    " AND t_log_ashrait.emv_mti <> '400' ORDER BY [client pan]";

        private const string SELECT_FLTR_DEALS  = @"SELECT trim(t_ck.masofname) as [שם מסוף], trim(t_ck.compname) as [סוג כרטיס], t_ck.ckdate as [תאריך עסקה], " +
                                                    @"t_log_ashrait.i_account as [מספר כרטיס אשראי], t_ck.nuaccount as [ארבע ספרות אחרונות], " +
                                                    @"t_ck.curramount as [סכום עסקה ש''ח], t_ck.emv_uid as [מספר מזהה] FROM creator.t_ck, creator.t_log_ashrait " + 
                                                    @"WHERE t_ck.cokod = {0} AND t_ck.cktype = 'CREDIT_C' AND t_ck.ofacctype = 'CUST'" +
                                                    @" AND t_log_ashrait.logkod = t_ck.ashkod_log";

        // added on 15/03/2018 : ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        private const string SELECT_CK_CKKOD    = @"SELECT t_ck.ckkod FROM creator.t_ck WHERE t_ck.cktype = 'CREDIT_C' AND t_ck.ofacctype = 'CUST' AND t_ck.cokod = :cokod AND t_ck.emv_uid = :uid";
        private const string SELECT_LINKCK_FKOD = @"SELECT t_linkck.fkod, t_linkck.formkod FROM creator.t_linkck WHERE t_linkck.cokod = :cokod AND t_linkck.ckkod = :ckkod AND t_linkck.formtype like '%קבלה%'";
        private const string UPDATE_FORM_SHIDUR = @"UPDATE creator.t_form SET t_form.sba_trans_num = :sba_trans_num, t_form.is_sba_trans = 'y' WHERE t_form.cokod = :cokod AND t_form.fkod = :fkod" +
                                                  @" AND t_form.formkod = :formkod AND (t_form.formtype like '%קבלה%' OR t_form.formtype like '%חשבו%') AND t_form.toacctype = 'CUST' AND t_form.currtype = 'IL'";
        private const string ODBC_CMD_INI_ERROR = "Failed to initialize ODBC Command";
        private const string CONN_STRING_ERROR  = "Connection string is not defined";
        private const string ODBC_CONNECT_ERROR = "Failed to open connection with data base";
        // end added ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        private const string TRANSACTIONS_LOG   = "translog.txt";   // added on 14/03/2018
        private const string OPEN_TRANS_EXECUTE = "OpenTran.exe";   // added on 14/03/2018

        private const int LAST_VERSION  = 11;
        private const int UID_POS = 67;
        private const int UID_LEN = 23;
        #endregion constants_and_defaults

        private string ConnectionString { get; set; }
        private decimal Logkod { get; set; }

        // static constructor
        internal protected static DataLayer GetDataLayer()
        {
            return new DataLayer
            {
                ConnectionString = GetConnectionString() ?? CONNECTION_STRING,     
                Logkod = 0,

            };
        }

        internal protected static List<string> TerminalsList { get; set; }
        internal protected static List<string> CompaniesList { get; set; }

        private static OdbcConnection GetOpenedConnection(string connString)
        {
            OdbcConnection conn = null;
            try
            {
                conn = new OdbcConnection(connString);
                if (conn != null)
                {
                    conn.Open();
                }
            }
            catch (Exception ex)
            {
                if (!string.IsNullOrEmpty(ex.Message))
                {
                    MessageBox.Show(ex.Message, CheckDLL.APPLICATION_NAME);
                    CheckDLL.WriteToErrorsLog(ex.Message);
                }
                CloseConnection(conn);
            }

            return conn;
        }

        private static void CloseConnection(OdbcConnection conn)
        {
            if (conn != null)
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
                conn.Dispose();
                conn = null;
            }
        }

        public static string GetConnectionString()
        {
            string ret = null;
            string err = null;

            // added on 28/02/2018
            //string workDir = Directory.GetCurrentDirectory();
            if (string.IsNullOrEmpty(InputData.WorkingDirectory))
                InputData.WorkingDirectory = Path.GetDirectoryName(Assembly.GetEntryAssembly().Location);
            if (string.IsNullOrEmpty(InputData.CurrentDirectory))
                InputData.CurrentDirectory = Directory.GetCurrentDirectory();
            string fileName = Path.Combine(InputData.CurrentDirectory, INI_FILE_NAME);
            // end added
            if (!File.Exists(fileName))
            {
                fileName = Path.Combine(InputData.WorkingDirectory, INI_FILE_NAME);
                if (!File.Exists(fileName))
                {
                    MessageBox.Show("File " + INI_FILE_NAME + " is not found");
                    return ret;
                }
            }
                
            using (StreamReader reader = new StreamReader(fileName))
            {
                try
                {
                    reader.DiscardBufferedData();
                    string line;
                    bool match = false;
                    // Read and display lines from the file until the end of the file is reached. 
                    while ((line = reader.ReadLine()) != null)
                    {
                        if (line.Contains(DB_SECTION_KEY))
                        {
                            match = true;
                            ret = string.Empty;
                            continue;
                        }
                        if (match)
                        {
                            if (line.Contains(DB_LINE_KEY))
                            {
                                ret += line;
                            }
                            if (line.Contains('['))
                            {
                                break;
                            }
                        }
                    }
                }
                catch (IOException ex)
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
                        MessageBox.Show(err, CheckDLL.APPLICATION_NAME);
                        CheckDLL.WriteToErrorsLog(err);
                        ret = null;
                        reader.Close();
                    }
                }
            }

            if (!string.IsNullOrEmpty(ret))
                ret = ret.Substring(DB_LINE_KEY.Length).Split(',')[0].Trim('\'');

            return ret;
        }

        private static string CheckVersion(OdbcConnection conn)
        {
            string version = null;
            OdbcCommand command = new OdbcCommand(VERSION_CHECK_QRY, conn);
            if (command == null)
                return version;
            try
            {
                version = command.ExecuteScalar().ToString();
            }
            catch (Exception ex)
            {
                if (!string.IsNullOrEmpty(ex.Message))
                {
                    MessageBox.Show(ex.Message, CheckDLL.APPLICATION_NAME);
                    CheckDLL.WriteToErrorsLog(ex.Message);
                }
            }
            finally
            {
                command.Dispose();
            }

            return version;
        }

        private static void Authentication(OdbcConnection conn)
        {
            try
            {
                string version = CheckVersion(conn);
                if (version.Substring(1, 1).Equals("."))
                    return;

                if (string.IsNullOrEmpty(version))
                    return;

                if (Convert.ToInt32(version.Substring(0, 2).TrimEnd('.')) >= LAST_VERSION)
                {
                    OdbcCommand cmd = new OdbcCommand(AUTHENTICATION_QRY, conn);
                    int ret = cmd.ExecuteNonQuery();
                    cmd.Dispose();
                }
            }
            catch (Exception ex)
            {
                if (!string.IsNullOrEmpty(ex.Message))
                {
                    MessageBox.Show(ex.Message + AUTHENTICATION_ERR, CheckDLL.APPLICATION_NAME);
                    CheckDLL.WriteToErrorsLog(ex.Message + AUTHENTICATION_ERR);
                }
            }
        }

        internal protected void InsertData(EmvInterface.clsOutput Output, EmvInterface.clsInput Input)
        {
            string Error = string.Empty;
            bool isError = !(Convert.ToInt16(Output.ashStatus.valueTag) == 0);
            int rows = 0;
            DateTime ashDate = InputData.GetOperationDate(Output.dateTime.valueTag);    // added on 11/02/2018
            OdbcConnection conn = GetOpenedConnection(ConnectionString);
            if (conn == null || conn.State != ConnectionState.Open) // 2-nd condition added on 16/11/2020
                return;
            Authentication(conn);

            OdbcCommand cmd = new OdbcCommand();
            if (cmd == null)
                return;

            // added on 28/08/2017 : ////////////
            OdbcTransaction transaction = null;               
            transaction = conn.BeginTransaction();
            // end added on 28/08/2017 //////////
            // condition added on 16/11/2020 : //
            if (cmd.Parameters.Count > 0)
                cmd.Parameters.Clear();
            // end condition added on 16/11/2020
            cmd.CommandType = CommandType.Text;
            cmd.Connection = conn;
            cmd.Transaction = transaction;  // added on 28/08/2017
            // commented on 16/11/2020 : ////////////////////////////////////////////////////////////////////////////////////////////////////////////
            //cmd.CommandText = "INSERT INTO creator.t_log_ashrait ( " +
            //"crdate, crtime, int_in, int_ot, file_name, status, i_account, i_amount, i_bisclass, i_credclass, i_nuishur, i_tokef, o_shovar, " +
            //"ashpath, last_action, creation_date, remark, ErrMsg, prog_rand, emv_appVersion, emv_uid, emv_aid, emv_rrn, emv_atc, " +
            //"emv_cardSeqNumber, emv_tsi, emv_arc, emv_tvr, emv_mti, emv_authorized_by, emv_telAuthAbility, emv_AuthorizationNo ) " +
            //"VALUES ( " +
            //":crdate, :crtime, :int_in, :int_ot, :filename, :status, :account, :amount, :bisclass, :credclass, :nuishur, :tokef, :shovar, " +
            //":ashpath, :last_action, :creation_date, :remark, :errmsg, :prog_rand, :emv_appVersion, :emv_uid, :emv_aid, :emv_rrn, :emv_atc, " + 
            //":emv_cardSeqNumber, :emv_tsi, :emv_arc, :emv_tvr, :emv_mti, :emv_authorized_by, :emv_telAuthAbility, :emv_AuthorizationNo )";
            // corrected on 16/11/2020 : ////////////////////////////////////////////////////////////////////////////////////////////////////////////
            cmd.CommandText = "UPDATE creator.t_log_ashrait SET " +
            "crdate = :crdate, crtime = :crtime, int_in = :int_in, int_ot = :int_ot, file_name = :filename, status = :status, i_account = :account, " +
            "i_amount = :amount, i_bisclass = :bisclass, i_credclass = :credclass, i_nuishur = :nuishur, i_tokef = :tokef, o_shovar = :shovar, " +
            "ashpath = :ashpath, last_action = :last_action, creation_date = :creation_date, remark = :remark, ErrMsg = :errmsg, prog_rand = :prog_rand, " +
            "emv_appVersion = :emv_appVersion, emv_uid = :emv_uid, emv_aid = :emv_aid, emv_rrn = :emv_rrn, emv_atc = :emv_atc, " +
            "emv_cardSeqNumber = :emv_cardSeqNumber, emv_tsi = :emv_tsi, emv_arc = :emv_arc, emv_tvr = :emv_tvr, emv_mti = :emv_mti, " +
            "emv_authorized_by = :emv_authorized_by, emv_telAuthAbility = :emv_telAuthAbility, emv_AuthorizationNo = :emv_AuthorizationNo " +
            string.Format("WHERE t_log_ashrait.logkod = {0}", Program.LogKod);

            cmd.Parameters.AddWithValue("@crdate", ashDate.Date /*DateTime.Now.Date*/);
            cmd.Parameters.AddWithValue("@crtime", ashDate.TimeOfDay /*DateTime.Now.TimeOfDay*/);
            cmd.Parameters.AddWithValue("@int_in", string.Format("{0}Z{1}", Input.clientInputPan, Output.uid.valueTag)); // corrected 08/02/2018
            cmd.Parameters.AddWithValue("@int_ot", InputData.GetInt_OtString(Output));
            cmd.Parameters.AddWithValue("@filename", "no file"); //
            //cmd.Parameters.AddWithValue("@status", Output.ashStatus.valueTag);  // commented on 17/04/2018
            cmd.Parameters.AddWithValue("@status", string.Format("{0:000}", Convert.ToInt16(Output.ashStatus.valueTag)));  // corrected on 17/04/2018
            cmd.Parameters.AddWithValue("@account", Output.pan.valueTag);
            cmd.Parameters.AddWithValue("@amount", Output.amount.valueTag.TrimStart('0'));
            cmd.Parameters.AddWithValue("@bisclass", Output.tranType.valueTag.TrimStart('0'));  // corrected on 17/08/2020
            cmd.Parameters.AddWithValue("@credclass", Output.creditTerms.valueTag);
            cmd.Parameters.AddWithValue("@nuishur", Output.authManpikNo.valueTag);
            cmd.Parameters.AddWithValue("@tokef", InputData.ExpDate ?? InputData.GetExpirationDate(Output.expirationDate.valueTag));
            cmd.Parameters.AddWithValue("@shovar", Output.fileNo.valueTag + Output.termNo.valueTag + Output.termSeq.valueTag);
            cmd.Parameters.AddWithValue("@ashpath", InputData.AshPath);
            cmd.Parameters.AddWithValue("@last_action", DateTime.Now);
            cmd.Parameters.AddWithValue("@creation_date", ashDate /*DateTime.Now*/);
            cmd.Parameters.AddWithValue("@remark", Output.ashStatusDes.valueTag);
            cmd.Parameters.AddWithValue("@errmsg", isError ? EMV_TRANS_ERROR : string.Empty);
            cmd.Parameters.AddWithValue("@prog_rand", Program.ProgRand);
            // added on 13/02/2018 for new additional fields : //
            cmd.Parameters.AddWithValue("@emv_appVersion", Output.appVersion.valueTag);
            cmd.Parameters.AddWithValue("@emv_uid", Output.uid.valueTag);
            cmd.Parameters.AddWithValue("@emv_aid", Output.aid.valueTag);
            cmd.Parameters.AddWithValue("@emv_rrn", Output.rrn.valueTag);
            cmd.Parameters.AddWithValue("@emv_atc", Output.atc.valueTag);
            cmd.Parameters.AddWithValue("@emv_cardSeqNumber", Output.cardSeqNumber.valueTag);
            cmd.Parameters.AddWithValue("@emv_tsi", Output.tsi.valueTag);
            cmd.Parameters.AddWithValue("@emv_arc", Output.arc.valueTag);
            cmd.Parameters.AddWithValue("@emv_tvr", Output.tvr.valueTag);
            //cmd.Parameters.AddWithValue("@emv_mti", Output.mti.valueTag.Substring(1,3));  // commented on 11/12/2018
            cmd.Parameters.AddWithValue("@emv_mti", Input.mti);                             // inserted to replace previous definition on 11/12/2018
            cmd.Parameters.AddWithValue("@emv_authorized_by", InputData.GetAuthorizationFactor(Output.authCodeManpik.valueTag));
            cmd.Parameters.AddWithValue("@emv_telAuthAbility", Output.telAuthAbility.valueTag);
            cmd.Parameters.AddWithValue("@emv_AuthorizationNo", Input.authorizationNo);

            try
            {
                rows = cmd.ExecuteNonQuery();
                // ADDED FOR TEST PURPOSES ONLY : //////////////////////////////////
                //MessageBox.Show(string.Format("{0} ROWS AFFECTED FOR LOGKOD = {1}", 
                //    rows.ToString(), Program.LogKod));
                // END ADDED FOR TEST PURPOSES /////////////////////////////////////

                if (rows != 0)
                {
                    transaction.Commit();   // added on 28/08/2017
                    // corrections made on 16/11/2020 : ///////////////////////////////////////////////////////
                    //cmd.CommandText = "SELECT MAX(creator.t_log_ashrait.logkod) FROM creator.t_log_ashrait";
                    //Logkod = Convert.ToDecimal(cmd.ExecuteScalar());
                    Logkod = Program.LogKod;    // added on 16/11/2020
                    // end corrections made on 16/11/2020 /////////////////////////////////////////////////////
                }
            }
            catch (OdbcException ex)
            {
                Error = "ODBC Exception: " + ex.Message;
            }
            catch (IOException ex)
            {
                Error = "I/O Exception: " + ex.Message;
            }
            catch (ObjectDisposedException ex)
            {
                Error = "Object Disposed Exception: " + ex.Message;
            }
            catch (InvalidOperationException ex)
            {
                Error = "Invalid Operation Exception: " + ex.Message;
            }
            catch (Exception ex)
            {
                Error = "Exception: " + ex.Message;
            }
            finally
            {
                if (!string.IsNullOrEmpty(Error))
                {
                    MessageBox.Show(Error, CheckDLL.APPLICATION_NAME);
                    CheckDLL.WriteToErrorsLog(Error);
                    // added on 28/08/2017 : ////
                    try
                    {
                        transaction.Rollback();
                    }
                    catch (Exception extr)
                    {
                        CheckDLL.WriteToErrorsLog("Rollback exception: " + extr.Message);
                    }
                    // end added on 28/08/2017 //
                }
                cmd.Dispose();
                transaction.Dispose();  // added on 28/08/2017
                CloseConnection(conn);
            }
        }


        internal protected static string GetRRSystemsAshraitLicenseValidityDate(ref DateTime ashraitDate, int compCode)
        {
            string Error    = string.Empty;
            string conStr   = GetConnectionString() ?? CONNECTION_STRING;

            if (string.IsNullOrEmpty(conStr))
            {
                Error = CONN_STRING_ERROR;
                return Error;
            }

            using (OdbcConnection conn = GetOpenedConnection(conStr))
            {
                if (conn == null)
                {
                    Error = ODBC_CONNECT_ERROR;
                    return Error;
                }
                Authentication(conn);

                using (OdbcCommand cmd = new OdbcCommand())
                {
                    if (cmd == null)
                    {
                        Error = ODBC_CMD_INI_ERROR;
                        return Error;
                    }

                    cmd.CommandType = CommandType.Text;
                    cmd.Connection = conn;
                    cmd.CommandText = "SELECT ashdate FROM creator.t_Compan WHERE cokod = :cokod";
                    cmd.Parameters.AddWithValue("@cokod", compCode);

                    try
                    {
                        object ret = cmd.ExecuteScalar();   // variable added on 28/02/2018
                        if (ret != DBNull.Value)            // condition added on 28/02/2018
                            ashraitDate = Convert.ToDateTime(ret);
                        else
                            Error = "תוקף אשראית אינו מוגדר. נא לפנות למחלקת התמיכה של ר.ר. מערכות בע''מ"; //"[t_Compan].[ashdate] = NULL";
                    }
                    catch (OdbcException ex)
                    {
                        Error = "ODBC Exception: " + ex.Message;
                    }
                    catch (IOException ex)
                    {
                        Error = "I/O Exception: " + ex.Message;
                    }
                    catch (ObjectDisposedException ex)
                    {
                        Error = "Object Disposed Exception: " + ex.Message;
                    }
                    catch (InvalidOperationException ex)
                    {
                        Error = "Invalid Operation Exception: " + ex.Message;
                    }
                    catch (Exception ex)
                    {
                        Error = "Exception: " + ex.Message;
                    }
                    finally
                    {
                        if (!string.IsNullOrEmpty(Error))
                        {
                            MessageBox.Show(Error, CheckDLL.APPLICATION_NAME);
                            CheckDLL.WriteToErrorsLog(Error);
                        }
                        if (conn.State == ConnectionState.Open)
                        {
                            conn.Close();
                        }
                    }
                }
            }

            return Error;
        }

        internal protected string UpdateShvaTransmissionData(ref SBATransmissionData shvaTransData)
        {
            string Error = string.Empty;
            string conStr = GetConnectionString() ?? CONNECTION_STRING;

            if (string.IsNullOrEmpty(conStr))
            {
                Error = CONN_STRING_ERROR;
                return Error;
            }

            using (OdbcConnection conn = GetOpenedConnection(conStr))
            {
                if (conn == null)
                {
                    Error = ODBC_CONNECT_ERROR;
                    return Error;
                }
                Authentication(conn);


                using (OdbcCommand cmd = new OdbcCommand())
                {
                    if (cmd == null)
                    {
                        Error = ODBC_CMD_INI_ERROR;
                        if (conn.State == ConnectionState.Open)
                            conn.Close();
                        return Error;
                    }
                    OdbcTransaction transaction = null;
                    transaction = conn.BeginTransaction();

                    cmd.CommandType = CommandType.Text;
                    cmd.Connection = conn;
                    cmd.Transaction = transaction;
                    cmd.CommandText = @"INSERT INTO creator.t_sba_transmission ( is_active, last_action, trans_date, asmachta ) " + 
                        @"VALUES( :is_active, :last_action, :trans_date, :asmachta )";

                    cmd.Parameters.AddWithValue("@is_active", shvaTransData.IsActive);
                    cmd.Parameters.AddWithValue("@last_action", DateTime.Now);
                    cmd.Parameters.AddWithValue("@trans_date", shvaTransData.TransDate);
                    cmd.Parameters.AddWithValue("@asmachta", shvaTransData.Asmachta);

                    try
                    {
                        int Row = cmd.ExecuteNonQuery();
                        if (Row != 0)
                        {
                            cmd.CommandText = @"SELECT MAX(creator.t_sba_transmission.Code) FROM creator.t_sba_transmission";
                            cmd.Parameters.Clear();
                            shvaTransData.Code = Convert.ToInt32(cmd.ExecuteScalar());
                            transaction.Commit();
                        }
                    }
                    catch (OdbcException ex)
                    {
                        Error = "ODBC Exception: " + ex.Message;
                    }
                    catch (IOException ex)
                    {
                        Error = "I/O Exception: " + ex.Message;
                    }
                    catch (ObjectDisposedException ex)
                    {
                        Error = "Object Disposed Exception: " + ex.Message;
                    }
                    catch (InvalidOperationException ex)
                    {
                        Error = "Invalid Operation Exception: " + ex.Message;
                    }
                    catch (Exception ex)
                    {
                        Error = "Exception: " + ex.Message;
                    }
                    finally
                    {
                        if (!string.IsNullOrEmpty(Error))
                        {
                            //MessageBox.Show(Error, CheckDLL.APPLICATION_NAME);
                            CheckDLL.WriteToErrorsLog(Error);
                            try
                            {
                                transaction.Rollback();
                            }
                            catch (Exception extr)
                            {
                                CheckDLL.WriteToErrorsLog("Rollback exception: " + extr.Message);
                            }
                        }
                        if (conn.State == ConnectionState.Open)
                        {
                            conn.Close();
                        }
                        transaction.Dispose();
                    }
                }
            }

            return Error;
        }

        internal protected void UpdateFormTableWithShvaTransData(SBATransmissionData shvaTransData)
        {
            string Error = string.Empty;
            string conStr = GetConnectionString() ?? CONNECTION_STRING;

            if (string.IsNullOrEmpty(conStr))
            {
                Error = CONN_STRING_ERROR;
                MessageBox.Show(Error);
                return;
            }

            using (OdbcConnection conn = GetOpenedConnection(conStr))
            {
                if (conn == null)
                {
                    Error = ODBC_CONNECT_ERROR;
                    MessageBox.Show(Error);
                    return;
                }

                using (OdbcCommand cmd = new OdbcCommand())
                {
                    if (cmd == null)
                    {
                        Error = ODBC_CMD_INI_ERROR;
                        MessageBox.Show(Error);
                        if (conn.State == ConnectionState.Open)
                            conn.Close();
                        return;
                    }
                    OdbcTransaction transaction = null;
                    transaction = conn.BeginTransaction();

                    cmd.CommandType = CommandType.Text;
                    cmd.Connection = conn;
                    cmd.Transaction = transaction;
                    cmd.CommandText = @"UPDATE creator.t_form SET sba_trans_num = :sba_trans_num, is_sba_trans = 'y' " + 
                            @"WHERE( creator.t_form.is_sba_trans = 'n' ) AND ( creator.t_form.sba_trans_num is null )";

                    cmd.Parameters.AddWithValue("@sba_trans_num", shvaTransData.Code);

                    try
                    {
                        
                        int Row = cmd.ExecuteNonQuery();
                        if (Row != 0)
                        {
                            transaction.Commit();
                            cmd.Parameters.Clear();
                        }
                    }
                    catch (OdbcException ex)
                    {
                        Error = "ODBC Exception: " + ex.Message;
                    }
                    catch (IOException ex)
                    {
                        Error = "I/O Exception: " + ex.Message;
                    }
                    catch (ObjectDisposedException ex)
                    {
                        Error = "Object Disposed Exception: " + ex.Message;
                    }
                    catch (InvalidOperationException ex)
                    {
                        Error = "Invalid Operation Exception: " + ex.Message;
                    }
                    catch (Exception ex)
                    {
                        Error = "Exception: " + ex.Message;
                    }
                    finally
                    {
                        if (!string.IsNullOrEmpty(Error))
                        {
                            MessageBox.Show(Error);
                            CheckDLL.WriteToErrorsLog(Error);
                            try
                            {
                                transaction.Rollback();
                            }
                            catch (Exception extr)
                            {
                                CheckDLL.WriteToErrorsLog("Rollback exception: " + extr.Message);
                            }
                        }
                        if (conn.State == ConnectionState.Open)
                        {
                            conn.Close();
                        }
                        transaction.Dispose();
                    }
                }
            }
        }

        //private DateTime GetOperationDate(string outputDateTime)
        //{
        //    if (string.IsNullOrEmpty(outputDateTime) || outputDateTime.Length != 10)
        //        return DateTime.Now;

        //    string date = string.Format("{0}.{1}.{2} {3}:{4}:{5}", DateTime.Now.Year, 
        //        outputDateTime.Substring(0, 2), outputDateTime.Substring(2, 2), outputDateTime.Substring(4, 2), outputDateTime.Substring(6, 2), outputDateTime.Substring(8, 2));
        //    DateTime dateTime = Convert.ToDateTime(date);

        //    return dateTime;
        //}

        //private string GetAuthorizationFactor(string authCodeManpik)
        //{
        //    string authFactor = string.Empty;

        //    switch (authCodeManpik)
        //    {
        //        case "1": case "7":
        //            authFactor = "חברה";
        //            break;
        //        case "3":
        //            authFactor = "שב''א";
        //            break;
        //        case "5":
        //            authFactor = "ידני";
        //            break;
        //        case "8":
        //            authFactor = "כרטיס";
        //            break;
        //        default:
        //            authFactor = "";
        //            break;
        //    }

        //    return authFactor;
        //}

        internal protected static DataSet GetAshraitDataSet(ref List<string> companyList, ref List<string> terminalList, ref List<string> accountList)
        {
            string conStr = GetConnectionString() ?? CONNECTION_STRING;
            string Error = string.Empty;
            DataSet ashDataSet = new DataSet();

            if (string.IsNullOrEmpty(conStr))
            {
                Error = CONN_STRING_ERROR;
                MessageBox.Show(Error);
                return null;
            }

            string sql_query = string.Format(SELECT_ALL_DEALS, InputData.CompanyCode);  // Program.CompanyCode
            try
            {
                using (OdbcConnection connection = GetOpenedConnection(conStr))
                {
                    using (OdbcDataAdapter dataAdapter = new OdbcDataAdapter(sql_query, connection))
                    {
                        dataAdapter.Fill(ashDataSet, "t_ck");
                    }
                    companyList  = GetDataList(SELECT_COMPANIES, connection);
                    terminalList = GetDataList(SELECT_TERMINALS, connection);
                    accountList  = GetDataList(SELECT_ACCOUNTS, connection);
                    connection.Close();
                }
            }
            catch (OdbcException ex)
            {
                Error = "ODBC Exception: " + ex.Message;
            }
            catch (IOException ex)
            {
                Error = "I/O Exception: " + ex.Message;
            }
            catch (ObjectDisposedException ex)
            {
                Error = "Object Disposed Exception: " + ex.Message;
            }
            catch (InvalidOperationException ex)
            {
                Error = "Invalid Operation Exception: " + ex.Message;
            }
            catch (Exception ex)
            {
                Error = "Exception: " + ex.Message;
            }
            finally
            {
                if (!string.IsNullOrEmpty(Error))
                {
                    MessageBox.Show(Error);
                    CheckDLL.WriteToErrorsLog(Error);
                }
            }

            return ashDataSet;
        }

        private static List<string> GetDataList(string sqlQueryFormat, OdbcConnection connection)
        {
            List<string> dataList = new List<string>();
            string Error = string.Empty;
            string sql_query = string.Format(sqlQueryFormat, InputData.CompanyCode); // Program.CompanyCode
            DataSet companySet = new DataSet();

            try
            {
                using (OdbcDataAdapter dataAdapter = new OdbcDataAdapter(sql_query, connection))
                {
                    dataAdapter.Fill(companySet);
                }
                if (companySet.Tables[0].Rows.Count != 0)
                {
                    foreach (DataRow dataRow in companySet.Tables[0].Rows)
                    {
                        string item = dataRow.ItemArray[0].ToString();
                        if (sqlQueryFormat == SELECT_ACCOUNTS)
                        {
                            if (item.Length < 16 || item.Length > 19)
                                continue;
                        }
                        dataList.Add(item);
                    }
                    dataList.Insert(0, /*"בחר פריט"*/ InputData.SELECTION_HEADER);
                }
            }
            catch (OdbcException ex)
            {
                Error = "ODBC Exception: " + ex.Message;
            }
            catch (IOException ex)
            {
                Error = "I/O Exception: " + ex.Message;
            }
            catch (ObjectDisposedException ex)
            {
                Error = "Object Disposed Exception: " + ex.Message;
            }
            catch (InvalidOperationException ex)
            {
                Error = "Invalid Operation Exception: " + ex.Message;
            }
            catch (Exception ex)
            {
                Error = "Exception: " + ex.Message;
            }
            finally
            {
                if (!string.IsNullOrEmpty(Error))
                {
                    dataList.Clear();
                    MessageBox.Show(Error);
                    CheckDLL.WriteToErrorsLog(Error);
                }
            }

            return dataList;
        }

        internal protected static DataSet GetFilteredDataGridData(DateTime FromDate, DateTime ToDate, string Terminal, string CardName, string CardNumber, string Last4Digits, string Sum)
        {
            string conStr = GetConnectionString() ?? CONNECTION_STRING;
            string Error = string.Empty;
            DataSet filteredDataSet = new DataSet();

            if (Terminal == InputData.SELECTION_HEADER)
                Terminal = string.Empty;
            if (CardName == InputData.SELECTION_HEADER)
                CardName = string.Empty;
            if (CardNumber == InputData.SELECTION_HEADER)
                CardNumber = string.Empty;

            if (string.IsNullOrEmpty(conStr))
            {
                Error = CONN_STRING_ERROR;
                MessageBox.Show(Error);
                return null;
            }

            StringBuilder sbSql = new StringBuilder();
            sbSql.AppendFormat(SELECT_FLTR_DEALS, InputData.CompanyCode);   // Program.CompanyCode
            sbSql.AppendFormat(" AND (t_ck.ckdate BETWEEN '{0}' AND '{1}')", ConvertToTimestamp(FromDate), ConvertToTimestamp(ToDate));
            if (!string.IsNullOrEmpty(Terminal))
                sbSql.AppendFormat(" AND TRIM(t_ck.masofname) = '{0}'", Terminal);
            if (!string.IsNullOrEmpty(CardName))
                sbSql.AppendFormat(" AND TRIM(t_ck.compname) = '{0}'", CardName);
            if (!string.IsNullOrEmpty(CardNumber))
                sbSql.AppendFormat(" AND t_log_ashrait.i_account = '{0}'", CardNumber);
            if (!string.IsNullOrEmpty(Last4Digits))
                sbSql.AppendFormat(" AND t_ck.nuaccount = '{0}'", Last4Digits);
            if (!string.IsNullOrEmpty(Sum) && Convert.ToDouble(Sum) >= 1.0)
                sbSql.AppendFormat(" AND t_ck.amount = {0}", Convert.ToDouble(Sum));
            sbSql.AppendFormat(" AND t_ck.emv_mti = '100'");
            sbSql.Append(" ORDER BY t_ck.ckdate DESC");
            string sql_query = sbSql.ToString();

            try
            {
                using (OdbcConnection connection = GetOpenedConnection(conStr))
                {
                    using (OdbcDataAdapter dataAdapter = new OdbcDataAdapter(sql_query, connection))
                    {
                        dataAdapter.Fill(filteredDataSet, "t_ck");
                    }
                    connection.Close();
                }
            }
            catch (OdbcException ex)
            {
                Error = "ODBC Exception: " + ex.Message;
            }
            catch (IOException ex)
            {
                Error = "I/O Exception: " + ex.Message;
            }
            catch (ObjectDisposedException ex)
            {
                Error = "Object Disposed Exception: " + ex.Message;
            }
            catch (InvalidOperationException ex)
            {
                Error = "Invalid Operation Exception: " + ex.Message;
            }
            catch (Exception ex)
            {
                Error = "Exception: " + ex.Message;
            }
            finally
            {
                if (!string.IsNullOrEmpty(Error))
                {
                    MessageBox.Show(Error);
                    CheckDLL.WriteToErrorsLog(Error);
                }
            }

            return filteredDataSet;
        }

        private static string ConvertToTimestamp(DateTime currDateTime)
        {
            string timestamp = string.Format("{0}/{1}/{2}", currDateTime.Year, currDateTime.Month, currDateTime.Day);

            return timestamp;
        }

        // added on 14/03/2018
        internal protected List<string> GetTransactionsDataPerSbaReference(string backFileName)
        {
            List<string> Transactions = new List<string>();
            string exeFileName = Path.Combine(CheckDLL.WorkingDirectory, OPEN_TRANS_EXECUTE);  // added on 21/12/2017
            string logFileName = Path.Combine(CheckDLL.WorkingDirectory, TRANSACTIONS_LOG);
            if (!File.Exists(exeFileName))
            {
                MessageBox.Show(string.Format("קובץ {0} אינו נמצא בספריית ריצה", OPEN_TRANS_EXECUTE));
                return null;
            }
            //Process.Start(exeFileName, string.Format(" /td={0} /ts={1}", TRANSACTIONS_LOG.Replace("log", "log1"), backFileName));

            using (Process procnew = new Process())
            {
                procnew.StartInfo.UseShellExecute = false;
                procnew.StartInfo.CreateNoWindow = true;
                procnew.StartInfo.WorkingDirectory = CheckDLL.WorkingDirectory;
                procnew.StartInfo.FileName = exeFileName;
                procnew.StartInfo.Arguments = string.Format(" /td={0} /ts={1}", TRANSACTIONS_LOG, backFileName);
                bool isStart = procnew.Start();
                if (isStart)
                    procnew.WaitForExit();
                procnew.Close();
            }

            if (!File.Exists(logFileName))
            {
                MessageBox.Show(string.Format("קובץ {0} אינו נמצא בספריית ריצה", 
                    TRANSACTIONS_LOG));
                return null;
            }

            using (StreamReader reader = new StreamReader(logFileName))  // ATTENTION! REPLACE WAS ADDED TEMPORARY
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    string uid = line.Substring(UID_POS, UID_LEN);
                    if (!string.IsNullOrEmpty(uid))
                        Transactions.Add(uid);
                }
                reader.Close();
            }

            return Transactions;
        }

        internal protected void UpdateFormTableWithShvaTransData(SBATransmissionData shvaTransData, List<string> transList)
        {
            string Error = string.Empty;
            string conStr = GetConnectionString() ?? CONNECTION_STRING;
            if (string.IsNullOrEmpty(conStr))
            {
                MessageBox.Show(CONN_STRING_ERROR);
                return;
            }

            using (OdbcConnection conn = GetOpenedConnection(conStr))
            {
                if (conn == null)
                {
                    MessageBox.Show(ODBC_CONNECT_ERROR);
                    return;
                }
                transList.ForEach(x => ProcessTransItem(x, shvaTransData.Asmachta, conn));

                if (conn.State == ConnectionState.Open)
                    conn.Close();
            }
        }

        private void ProcessTransItem(string uid, string asmachta, OdbcConnection conn)
        {
            //Console.WriteLine(string.Format("asmachta: {0}\t uid: {1}", asmachta, uid));
            int fkod    = 0;
            long formkod = 0;           
            long ckkod  = GetCkCodeValueFromCkTable(uid, conn);
            if (ckkod > 0)
            {
                fkod = GetFkodValueFromLinkCkTable(ckkod, conn, ref formkod);
                if (fkod > 0 && formkod > 0) // condition corrected on 25/03/2018 
                {
                    UpdateFormTableWithSbaTransDataPerSession(fkod, formkod, asmachta, conn);
                }
            }
        }

        private long GetCkCodeValueFromCkTable(string uid, OdbcConnection conn)
        {
            string Error = string.Empty;
            long ckkod = 0;
            using (OdbcCommand cmd = new OdbcCommand())
            {
                if (cmd == null)
                {
                    MessageBox.Show(ODBC_CMD_INI_ERROR);
                    return ckkod;
                }

                cmd.CommandType = CommandType.Text;
                cmd.Connection = conn;
                cmd.CommandText = SELECT_CK_CKKOD;
                cmd.Parameters.AddWithValue("@cokod", InputData.CompanyCode);
                cmd.Parameters.AddWithValue("@emv_uid", uid);

                try
                {
                    object ret = cmd.ExecuteScalar();
                    if (ret != DBNull.Value)
                        ckkod = Convert.ToInt64(ret);
                    else
                        Error = "[t_ck].[ckkod] = NULL";
                }
                catch (OdbcException ex)
                {
                    Error = "ODBC Exception: " + ex.Message;
                }
                catch (IOException ex)
                {
                    Error = "I/O Exception: " + ex.Message;
                }
                catch (ObjectDisposedException ex)
                {
                    Error = "Object Disposed Exception: " + ex.Message;
                }
                catch (InvalidOperationException ex)
                {
                    Error = "Invalid Operation Exception: " + ex.Message;
                }
                catch (Exception ex)
                {
                    Error = "Exception: " + ex.Message;
                }
                finally
                {
                    if (!string.IsNullOrEmpty(Error))
                    {
                        MessageBox.Show(Error, CheckDLL.APPLICATION_NAME);
                        CheckDLL.WriteToErrorsLog(Error);
                    }
                    cmd.Parameters.Clear();
                }
            }

            return ckkod;
        }

        private int GetFkodValueFromLinkCkTable(long ckkod, OdbcConnection conn, ref long formkod)
        {
            string Error = string.Empty;
            int fkod = 0;
            using (OdbcCommand cmd = new OdbcCommand())
            {
                if (cmd == null)
                {
                    MessageBox.Show(ODBC_CMD_INI_ERROR);
                    return fkod;
                }

                cmd.CommandType = CommandType.Text;
                cmd.Connection = conn;
                cmd.CommandText = SELECT_LINKCK_FKOD;
                cmd.Parameters.AddWithValue("@cokod", InputData.CompanyCode);
                cmd.Parameters.AddWithValue("@ckkod", ckkod);

                try
                {
                    OdbcDataReader reader = cmd.ExecuteReader();
                    if (reader != null && reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            if (reader[0] != DBNull.Value)
                            {
                                fkod = reader.GetInt32(0);
                            }
                            else
                            {
                                Error = "[t_linkck].[fkod] = NULL";
                            }

                            if (reader[1] != DBNull.Value)
                            {
                                formkod = (long) reader.GetDecimal(1);
                                //formkod = Convert.ToInt64(reader.GetDecimal(1));
                            }
                            else
                            {
                                Error = "[t_linkck].[formkod] = NULL";
                            }
                            break;
                        }
                        if (!reader.IsClosed)
                            reader.Close();
                    }
                    else
                        Error = "Failed to retrieve data from table [t_linkck]";
                }
                catch (OdbcException ex)
                {
                    Error = "ODBC Exception: " + ex.Message;
                }
                catch (IOException ex)
                {
                    Error = "I/O Exception: " + ex.Message;
                }
                catch (ObjectDisposedException ex)
                {
                    Error = "Object Disposed Exception: " + ex.Message;
                }
                catch (InvalidOperationException ex)
                {
                    Error = "Invalid Operation Exception: " + ex.Message;
                }
                catch (Exception ex)
                {
                    Error = "Exception: " + ex.Message;
                }
                finally
                {
                    if (!string.IsNullOrEmpty(Error))
                    {
                        MessageBox.Show(Error, CheckDLL.APPLICATION_NAME);
                        CheckDLL.WriteToErrorsLog(Error);
                    }
                    cmd.Parameters.Clear();
                }
            }

            return fkod;
        }

        private void UpdateFormTableWithSbaTransDataPerSession(int fkod, long formkod, string asmachta, OdbcConnection conn)
        {
            if (string.IsNullOrEmpty(asmachta))
                return;

            string Error = string.Empty;
            int sbaTransNum = 0;
            if (!int.TryParse(asmachta, out sbaTransNum) || sbaTransNum <= 0)
                return;
            Authentication(conn);   // added for test

            using (OdbcCommand cmd = new OdbcCommand())
            {
                if (cmd == null)
                {
                    Error = ODBC_CMD_INI_ERROR;
                    MessageBox.Show(Error);
                    return;
                }
                OdbcTransaction transaction = null;
                transaction = conn.BeginTransaction();

                cmd.CommandType = CommandType.Text;
                cmd.Connection = conn;
                cmd.Transaction = transaction;
                cmd.CommandText = UPDATE_FORM_SHIDUR;
                cmd.Parameters.AddWithValue("@sba_trans_num", sbaTransNum);
                cmd.Parameters.AddWithValue("@cokod", InputData.CompanyCode);
                cmd.Parameters.AddWithValue("@fkod", fkod);
                cmd.Parameters.AddWithValue("@formkod", formkod);

                try
                {
                    int Row = cmd.ExecuteNonQuery();
                    if (Row != 0)
                    {
                        transaction.Commit();
                    }
                }
                catch (OdbcException ex)
                {
                    Error = "ODBC Exception: " + ex.Message;
                }
                catch (IOException ex)
                {
                    Error = "I/O Exception: " + ex.Message;
                }
                catch (ObjectDisposedException ex)
                {
                    Error = "Object Disposed Exception: " + ex.Message;
                }
                catch (InvalidOperationException ex)
                {
                    Error = "Invalid Operation Exception: " + ex.Message;
                }
                catch (Exception ex)
                {
                    Error = "Exception: " + ex.Message;
                }
                finally
                {
                    if (!string.IsNullOrEmpty(Error))
                    {
                        MessageBox.Show(Error);
                        CheckDLL.WriteToErrorsLog(Error);
                        try
                        {
                            transaction.Rollback();
                        }
                        catch (Exception extr)
                        {
                            CheckDLL.WriteToErrorsLog("Rollback exception: " + extr.Message);
                        }
                    }
                    cmd.Parameters.Clear();
                    transaction.Dispose();
                }
            }
        }

        // added on 01/12/2020: //
        internal protected static string GetODBC_DataSource(string path)
        {
            string ret = null, text = null, err = null;
            string fileName = Path.Combine(path, INI_FILE_NAME);
            using (StreamReader reader = new StreamReader(fileName))
            {
                try
                {
                    reader.DiscardBufferedData();
                    text = reader.ReadToEnd();
                    if (!string.IsNullOrEmpty(text) && text.Contains(DB_LINE_KEY))
                    {
                        ret = text.Substring(text.IndexOf(DB_LINE_KEY) + DB_LINE_KEY.Length).Split(';')[0].TrimStart('\'');
                    }
                }
                catch (IOException ex)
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
                        MessageBox.Show(err, CheckDLL.APPLICATION_NAME);
                        CheckDLL.WriteToErrorsLog(err);
                        ret = null;
                        reader.Close();
                    }
                }
            }

            return ret ?? string.Empty;
        }
        // end added on 01/12/2020
    }
}
