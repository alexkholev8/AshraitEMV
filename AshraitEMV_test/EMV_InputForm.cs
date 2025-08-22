using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Forms;
using System.Reflection;
using System.Diagnostics;
using System.IO;

using System.Threading;
using EmvPinpad;

namespace AshraitEMV_test
{
    public partial class EMV_InputForm : Form
    {
        Dictionary<string, string> mti = new Dictionary<string, string> { { "עסקה רגילה", "100" }, { "עסקת ביטול", "400" }, { "reversal", "420" } };
        Dictionary<string, string> creditTerms = new Dictionary<string, string> { { "רגיל", "1" },
            { "עדיף/+30 /ישראקרדיט", "2" }, { "חיוב מיידי", "3" }, { "קרדיט", "6" }, { "תשלומים", "8" } };
        Dictionary<string, string> tranType = new Dictionary<string, string> { { "חובה רגילה", "1" }, { "פריקה", "2" },
            { "חובה מאולצת", "3" }, { "CashBack", "6" }, { "מזומן", "7" }, { "הוראת קבע", "11" },
            { "בירור יתרה", "30" }, { "זכות", "53" }, { "טעינה", "55" } };
        // added on 20/02/2018 : //
        Dictionary<string, string> panEntryMode = new Dictionary<string, string> { { "PinPad", "40" }, { "טלפונית", "50" } };
        // end added

        string[] SerialCommPorts = { "COM1", "COM2", "COM3", "COM4", "COM5", "COM6", "COM7", "COM8", "COM9", "COM10", "COM11", "COM12", "COM13" };

        const string DEFAULT_PAYMENTS = "2";
        const short CENTUM = 100;
        const string STAT_VIEW_FILE = "StatView.exe";   // added on 21/12/2017
        const string BATCH_EMV_FILE = "BatchEMV.exe";   // added on 21/12/2017
        const char POINT = '.';

        public EMV_InputForm()
        {
            InitializeComponent();
            //cmbTranCategory.SelectedText  = "עסקה רגילה";
            //cmbTranCategory.SelectedIndex = 0;    // commented on 27/03/2018
            cmbTranCategory.SelectedIndex = cmbTranCategory.FindString(Program.TransChar);    // corrected on 27/03/2018
            cmbTranCategory.Enabled = (Debugger.IsAttached) ? string.IsNullOrEmpty(InputData.Amount) : !string.IsNullOrEmpty(InputData.Amount);  //false;   // added on 27/03/2018; corrected on 18/10/2020
            cmbSerialCommPort.SelectedIndex = SerialCommPorts.ToList<string>().IndexOf(InputData.SerialPort);
            cmbDeviceType.SelectedIndex = cmbDeviceType.Items.IndexOf(InputData.DeviceTypeName); //0;   // corrected on 31/12/2017
            cmbClientInputPan.SelectedIndex = 0;
            cmbCreditTerms.SelectedIndex = (InputData.SecondaryAshrait && Program.NumPayment > 1) ? 4 : 0;  // corrected on 01/06/2021
            //cmbTranType.SelectedIndex     = 0;    // commented on 27/03/2018
            cmbTranType.SelectedIndex = cmbTranType.FindString(Program.TransType);    // corrected on 27/03/2018
            cmbTranType.Enabled = (Debugger.IsAttached) ? string.IsNullOrEmpty(InputData.Amount) : false;   // added on 27/03/2018

            txtCurrency.Text = InputData.Currency;
            txtRetailerNum.Text = InputData.RetailerNr;
            txtTerminal.Text = InputData.StationNr;
            txtAmount.Select(); // added on 17/11/2020
            txtAmount.Text = InputData.Amount;         // added on 30/05/2017
            txtAmount.Enabled = string.IsNullOrEmpty(txtAmount.Text);  // TEST
            txtVersionABS.Text = InputData.VERSION_ABS;    // added on 21/12/2017
            // added on 16/10/2017
            grpBox_Payments.Enabled = !string.IsNullOrEmpty(txtAmount.Text);
            InputData.DeviceType = cmbDeviceType.SelectedIndex;
            InputData.DeviceTypeName = cmbDeviceType.Text;
            lblVersion.Text = "גרסה: " + InputData.VERSION;   //string.Format("גרסה: {0}", InputData.VERSION);
            // added on 16/04/2018 : //
            if (!string.IsNullOrEmpty(InputData.OriginalUid))
            {
                txtNumberUid.Text = InputData.OriginalUid;
            }
            // end added //////////////
            txtSnif.Text = InputData.CompanyCode.ToString();    // added on 02/02/2021
            // condition added on 01/06/2021 : ///////
            if (InputData.SecondaryAshrait/* && Program.NumPayment > 1*/)   // corrected on 22/11/2021
            {
                txtNoPayment.Text = InputData.NoPayment;
                lblAshrait.Text = "אשראית משנית";
                lblAshrait.ForeColor = Color.DarkOrange;
            }
            else
            {
                lblAshrait.Text = "אשראית ראשית";
                lblAshrait.ForeColor = Color.DarkGreen;
            }
            // end condition added on 01/06/2021 /////

            this.Text = this.Text + " - Branch " + txtSnif.Text;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            InputData.Cancel = true;
            InputData.StartBatch = false;
            InputData.StatView = false;
            // ADDED FOR TEST PURPOSES ONLY
            //EmvPinpad.clsPinPad pinpad = new clsPinPad();
            ////deal.PinPadAuth(inputObj, ref pinpad);
            ////deal.ForceStop(inputObj, pinpad, ref globalObj, false);
            //// END TEST  
            //Thread THREAD = null;
            //THREAD = new Thread(CheckDLL.CancelFunc);
            //THREAD.Start(pinpad);
            // END ADDED FOR TEST
            this.Hide();    // added on 14/03/2018 TEST
            // commented on 09/02/2021 : //////////////////
            //MessageBox.Show("יציאה מהתוכנה אשראית", CheckDLL.APPLICATION_NAME, MessageBoxButtons.OK, MessageBoxIcon.Information,
            //    MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
            // corrected on 09/02/2021 : /////////////
            MessageBox.Show("יציאה מהתוכנה אשראית", CheckDLL.APPLICATION_NAME + " - Branch " + InputData.CompanyCode, MessageBoxButtons.OK, MessageBoxIcon.Information,
                MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
            // end commented and corrected on 09/02/2021 //
            Close();
        }

        private void btnInit_Click(object sender, EventArgs e)
        {
            InputData.Initialization = true;
            InputData.StartBatch = false;
            InputData.DownloadPP = false;
            InputData.StatView = false;    // added on 21/12/2017
            InputData.Cancel = true;
            // added on 13/07/2021 : ////////////
            MessageBox.Show("יציאה מהתוכנה אשראית", CheckDLL.APPLICATION_NAME + " - Branch " + InputData.CompanyCode, MessageBoxButtons.OK, MessageBoxIcon.Information,
                MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
            // end added on 13/07/2021 //////////
            Close();
        }

        private void btnPerformQuery_Click(object sender, EventArgs e)
        {
            InputData.Cancel = false;
            InputData.CreditType = creditTerms.FirstOrDefault(a => a.Key == cmbCreditTerms.SelectedItem.ToString()).Value;
            InputData.TranType = tranType.FirstOrDefault(a => a.Key == cmbTranType.SelectedItem.ToString()).Value;
            InputData.SerialPort = cmbSerialCommPort.SelectedItem.ToString();
            InputData.Amount = txtAmount.Text;
            InputData.Initialization = chkInitialization.Checked;
            InputData.StartBatch = chkStartBatchEMV.Checked;
            InputData.OperMode = optBasicOperation.Checked ? 0 : 1;
            InputData.StatView = false; // added on 21/12/2017
            InputData.CheckPinpadType = chkPinpadCheck.Checked; // added on 12/03/2018
            InputData.MTI = mti.FirstOrDefault(a => a.Key == cmbTranCategory.SelectedItem.ToString()).Value;    // added on 06/02/2018
            InputData.PrintReceiptClient = chkPrintReceiptClient.Checked;   // added on 12/02/2018
            InputData.PrintReceiptDealer = chkPrintReceiptDealer.Checked;   // added on 12/02/2018
            InputData.AuthorizationNo = txtTelAuthNumber.Text;
            InputData.OriginalUid = txtNumberUid.Text;  // added on 14/02/2018
            // added on 20-21/02/2018 for עסקה טלפונית: //
            InputData.PanEntryMode = panEntryMode.FirstOrDefault(a => a.Key == cmbClientInputPan.SelectedItem.ToString()).Value;
            InputData.ID = txtID.Text;
            InputData.CVV2 = txtCVV2.Text;
            InputData.ExpirationDate = txtYear.Text + txtMonth.Text;
            InputData.ClientInputPan = txtCardNumber.Text;
            double sum = 0D;
            // end added //
            if (string.IsNullOrEmpty(InputData.Amount))
            {
                MessageBox.Show("סכום בשקלים לא מוגדר", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                lblWarning.Visible = true;
                return;
            }
            else if (!double.TryParse(InputData.Amount, out sum) || sum <= 0.0) // condition added on 01/04/2018
            {
                MessageBox.Show("סכום בשקלים לא נכון: אנא הקלד מספר חיובי", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                lblWarning.Visible = true;
                return;
            }
            else if (Convert.ToDouble(InputData.Amount) < InputData.MIN_DBL_AMOUNT)
            {
                MessageBox.Show("סכום בשקלים לא נכון: הוא פחות מהסכום המינימלי. אנא הכנס סכום החל משקל 1", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                lblWarning.Visible = true;
                return;
            }
            // condition added on 14/02/2018 : //
            if (InputData.MTI == InputData.CANCEL_DEAL_MTI && string.IsNullOrEmpty(InputData.OriginalUid))
            {
                MessageBox.Show("מספר מזהה עסקה המקורי אינו מוגדר. אנא הקלד אותו", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            // condition added on 11/03/2018 : // commented temporary on 12/03/2018
            if (InputData.CheckPinpadType)
            {
                if (!string.IsNullOrEmpty(CheckPinPadDevice(cmbDeviceType.Text)))
                {
                    return;
                }
            }
            //end added //
            if (cmbCreditTerms.Text == "תשלומים")
            {
                if (string.IsNullOrEmpty(txtNoPayment.Text) || string.IsNullOrEmpty(txtFirstPayment.Text) || string.IsNullOrEmpty(txtNotFirstPayment.Text))
                {
                    MessageBox.Show("פרטי התשלומים לא מוגדרים\nאנה הגדרו פרטי התשלום או בחרו אופן התשלום - רגיל", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (!CheckPaymentData(sum))    // condition added on 01/04/2018
                {
                    return;
                }
            }
            // condition added on 25/09/2018 : //
            else if (cmbCreditTerms.Text == "קרדיט")
            {
                if (string.IsNullOrEmpty(txtNoPayment.Text))
                {
                    MessageBox.Show("מספר התשלומים אינו מוגדר", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (Convert.ToInt16(txtNoPayment.Text) < InputData.MIN_CREDIT_PAYMENTS)
                {
                    MessageBox.Show(":מספר תשלומים לא נכון\nבמיקרה וסוג אשראי הוא קרדיט, המספר המינימלי של תשלומים חייב להיות לפחות 3",
                        this.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (Convert.ToDecimal(txtAmount.Text) < InputData.MIN_CREDIT_SUM)
                {
                    MessageBox.Show(":סכום בשקלים לא נכון\nבמיקרה וסוג אשראי הוא קרדיט, סכום המינימלי בשקלים חייב להיות לפחות 75.00",
                        this.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            // condition added on 21/02/2018 : //
            if (InputData.PanEntryMode == InputData.PAN_ENTRY_MODE_TELEPH)
            {
                if (string.IsNullOrEmpty(txtID.Text))
                {
                    MessageBox.Show("מספר תעודת זהות אינו מוגדר. אנא הקלד אותו", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (string.IsNullOrEmpty(txtCVV2.Text))
                {
                    MessageBox.Show("אינו מוגדר. אנא הקלד אותו CVV", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (string.IsNullOrEmpty(txtMonth.Text) || string.IsNullOrEmpty(txtYear.Text))
                {
                    MessageBox.Show("תאריך תוקף אינו מוגדר. אנה הקלד אותו", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (string.IsNullOrEmpty(txtCardNumber.Text))
                {
                    MessageBox.Show("מספר כרטיס אשראי אינו מוגדר. אנה הקלד אותו", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            // end added //

            Close();
        }

        private void txtAmount_TextChanged(object sender, EventArgs e)
        {
            CorrectNumericText(sender); // added on 14/05/2018

            lblWarning.Visible = string.IsNullOrEmpty(txtAmount.Text);          // corrected on 16/10/2017
            grpBox_Payments.Enabled = !string.IsNullOrEmpty(txtAmount.Text);    // added on 16/10/2017
            InputData.Amount = txtAmount.Text;                                  // added on 16/10/2017
            cmbTranCategory.Enabled = !string.IsNullOrEmpty(txtAmount.Text);     // added on 18/10/2020

            if (!string.IsNullOrEmpty(txtNoPayment.Text))
                UpdatePaymentByNumberOfPayments();
        }

        private void btnStartBatch_Click(object sender, EventArgs e)
        {
            InputData.Initialization = false;
            InputData.StartBatch = true;
            InputData.DownloadPP = false;
            InputData.StatView = false;    // added on 21/12/2017
            InputData.Cancel = true;

            string fileName = Path.Combine(CheckDLL.WorkingDirectory, BATCH_EMV_FILE);  // added on 21/12/2017

            // CORRECTED ON 16/01/2017 : ////////
            using (Process procnew = new Process())
            {
                //Process procnew = new Process();
                procnew.StartInfo.UseShellExecute = false;
                procnew.StartInfo.CreateNoWindow = true;
                procnew.StartInfo.WorkingDirectory = CheckDLL.WorkingDirectory;
                procnew.StartInfo.FileName = fileName;
                bool isStart = procnew.Start();
                if (isStart)
                    procnew.WaitForExit();
            }
            // END CORRECTIONS
            UpdateShvaTransmissionData();   // added;
                                            //Close();
        }

        private void lblCurrency_Click(object sender, EventArgs e)
        {
            CheckDLL.ClearLog();
        }

        private void cmbSerialCommPort_SelectedIndexChanged(object sender, EventArgs e)
        {
            InputData.SerialPort = cmbSerialCommPort.SelectedItem.ToString();
        }

        private void cmbTranType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if ((sender as ComboBox) == cmbTranType)
            {
                if (cmbTranType.SelectedItem.ToString() != "חובה רגילה" && cmbTranType.SelectedItem.ToString() != "זכות")
                {
                    cmbTranType.SelectedItem = "חובה רגילה";
                }
            }
        }

        private void cmbCreditTerms_SelectedIndexChanged(object sender, EventArgs e)
        {
            if ((sender as ComboBox) == cmbCreditTerms)
            {
                if (cmbCreditTerms.SelectedItem.ToString() != "רגיל" &&
                    cmbCreditTerms.SelectedItem.ToString() != "תשלומים" &&
                    cmbCreditTerms.SelectedItem.ToString() != "קרדיט" &&
                    cmbCreditTerms.SelectedItem.ToString() != "חיוב מיידי")
                {
                    cmbCreditTerms.SelectedItem = "רגיל";
                }
                // conditiom added on 01/06/2021 : ////////
                else if (cmbCreditTerms.SelectedItem.ToString() != "תשלומים" &&
                    cmbCreditTerms.SelectedItem.ToString() != "קרדיט" && 
                    InputData.SecondaryAshrait && Program.NumPayment > 1)
                {      
                    StringBuilder sb = new StringBuilder("שים לב! ");
                    sb.Append("תוכנה פועלת במצב של אשראית המשנית");
                    sb.Append('\n');
                    sb.Append("?האם אתה רוצה להמשיך");
                    if (MessageBox.Show(sb.ToString(), "אזהרה של אשראית משנית", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                        cmbCreditTerms.SelectedItem = "תשלומים";
                }
                // end condition added on 01/06/2021 //////

                grpBox_Payments.Visible = (cmbCreditTerms.SelectedItem.ToString() == "תשלומים" || cmbCreditTerms.SelectedItem.ToString() == "קרדיט");
                //if (grpBox_Payments.Visible && string.IsNullOrEmpty(txtNoPayment.Text))
                //    txtNoPayment.Text = 2.ToString();

                // condition added on 23/09/2018 : ////////
                if (cmbCreditTerms.SelectedItem.ToString() == "קרדיט")
                {
                    txtFirstPayment.Text = string.Empty;
                    txtNotFirstPayment.Text = string.Empty;
                    txtFirstPayment.Visible = false;
                    txtNotFirstPayment.Visible = false;
                    lblFirstPayment.Visible = false;
                    lblNotFirstPayment.Visible = false;
                    grpBox_Payments.Text = "עסקת קרדיט";
                    if (grpBox_Payments.Visible && (string.IsNullOrEmpty(txtNoPayment.Text) || Convert.ToInt16(txtNoPayment.Text) < InputData.MIN_CREDIT_PAYMENTS) )
                        txtNoPayment.Text = 3.ToString();
                }
                else if (cmbCreditTerms.SelectedItem.ToString() == "תשלומים")
                {
                    txtFirstPayment.Visible     = true;
                    txtNotFirstPayment.Visible  = true;
                    lblFirstPayment.Visible     = true;
                    lblNotFirstPayment.Visible  = true;
                    grpBox_Payments.Text = "עסקת תשלומים";
                    if (grpBox_Payments.Visible && string.IsNullOrEmpty(txtNoPayment.Text))
                        txtNoPayment.Text = 2.ToString();

                    if (!string.IsNullOrEmpty(txtAmount.Text))
                        UpdatePaymentByNumberOfPayments();  // added on 25/09/2018
                }
                // end condition added on 23/09.2018 ///// 
            }
        }

        private void UpdatePaymentByNumberOfPayments()
        {
            int NoPayment = 0;
            decimal MaxPayments = 0.00M;
            decimal Amount = 0.00M;
            decimal FirstPayment = 0.00M;
            decimal ConstPayment = 0.00M;

            if (!decimal.TryParse(txtAmount.Text, out Amount) || Amount == 0)
            {
                MessageBox.Show("סכום התשלום אינו מוגדר", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else
                MaxPayments = Amount;

            if (!int.TryParse(txtNoPayment.Text, out NoPayment) || NoPayment == 0) // NoPayment <= 1
            {
                MessageBox.Show("מספר התשלומים אינו תקין", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNoPayment.Text = DEFAULT_PAYMENTS;
            }
            //else if (txtNoPayment.Text == "1")
            //{
            //    MessageBox.Show("מספר התשלומים אינו תקין", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    //txtNoPayment.Text = DEFAULT_PAYMENTS;
            //}
            else if (Convert.ToInt16(txtNoPayment.Text) > 1000)
            {
                MessageBox.Show("2-1000 נא להכניס מספר תשלומים בטווח\nמספר התשלומים גדול מ-1000", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNoPayment.Text = DEFAULT_PAYMENTS;
            }
            else
            {
                // added on 08/03/2018
                if (NoPayment > 1)
                {
                    //if (NoPayment > Math.Round(MaxPayments) && NoPayment > 2)
                    //   txtNoPayment.Text = (Math.Round(MaxPayments)).ToString();

                    // condition added on 23/09/2018 : /////////////////////////////////////////////////////////////////////
                    if (cmbCreditTerms.SelectedItem.ToString() == "תשלומים")
                    {
                        ConstPayment = (decimal)Math.Round((double)MaxPayments / NoPayment, MidpointRounding.AwayFromZero);
                        FirstPayment = MaxPayments - ConstPayment * (NoPayment - 1);
                        txtNotFirstPayment.Text = (ConstPayment).ToString("f2");
                        txtFirstPayment.Text    = (FirstPayment).ToString("f2");

                        if (NoPayment > Math.Round(MaxPayments) && NoPayment > 2)
                            txtNoPayment.Text = (Math.Round(MaxPayments)).ToString();
                    }
                    else
                    {
                        txtNotFirstPayment.Text = string.Empty;
                        txtFirstPayment.Text    = string.Empty;

                        if (string.IsNullOrEmpty(txtNoPayment.Text) || Convert.ToInt16(txtNoPayment.Text) < InputData.MIN_CREDIT_PAYMENTS)
                            txtNoPayment.Text = InputData.MIN_CREDIT_PAYMENTS.ToString();
                    }
                    // end condition added on 23/09/2018 ///////////////////////////////////////////////////////////////////

                    InputData.NoPayment     = NoPayment.ToString();
                    InputData.FirstPayment  = txtFirstPayment.Text;
                    InputData.ConstPayment  = txtNotFirstPayment.Text;
                }
            }
        }

        private void txtNoPayment_TextChanged(object sender, EventArgs e)
        {
            // correction block added on 01/04/2018
            string temp = (sender as TextBox).Text;
            if (temp.Any(c => Char.IsLetter(c) || c == '-'))
                (sender as TextBox).Text = temp.Trim(temp.ToCharArray().FirstOrDefault(c => Char.IsLetter(c) || c == '-'));
            // end correction block added

            UpdatePaymentByNumberOfPayments();
        }

        private void txtNoPayment_Leave(object sender, EventArgs e)
        {
            if ((sender as TextBox).Text == "1")
            {
                MessageBox.Show("מספר התשלומים אינו תקין", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                (sender as TextBox).Text = DEFAULT_PAYMENTS;
            }
        }

        private void txtNoPayment_KeyDown(object sender, KeyEventArgs e)
        {
            if ((sender as TextBox).Text == "1" && (e.KeyCode == Keys.Tab || e.KeyCode == Keys.Enter))
            {
                MessageBox.Show("מספר התשלומים אינו תקין", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                (sender as TextBox).Text = DEFAULT_PAYMENTS;
            }
        }

        private void txtFirstPayment_TextChanged(object sender, EventArgs e)    // corrected on 13-14/05/2018
        {
            CorrectNumericText(sender); // added on 14/05/2018
        }

        private void txtNotFirstPayment_TextChanged(object sender, EventArgs e)
        {
            int NoPayment = 0;
            decimal MaxPayments = 0.00M;
            decimal Amount = 0.00M;
            decimal FirstPayment = 0.00M;
            decimal ConstPayment = 0.00M;

            CorrectNumericText(sender); // added on 14/05/2018

            if (!decimal.TryParse(txtAmount.Text, out Amount) || Amount == 0)
            {
                MessageBox.Show("סכום התשלום אינו מוגדר", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else
                MaxPayments = Amount;

            if (!int.TryParse(txtNoPayment.Text, out NoPayment) || NoPayment <= 1)
            {
                MessageBox.Show("מספר התשלומים אינו תקין", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                //txtNoPayment.Text = DEFAULT_PAYMENTS;
                return;
            }

            // condition added on 23/09/2018 : //
            if (string.IsNullOrEmpty(txtNotFirstPayment.Text) && cmbCreditTerms.SelectedItem.ToString() == "קרדיט")
                return;
            // end condition added on 23/09/2018

            if (!decimal.TryParse(txtNotFirstPayment.Text, out ConstPayment) || ConstPayment < 0)
            {
                if (string.IsNullOrEmpty(txtNotFirstPayment.Text))
                {
                    MessageBox.Show("סכום תשלום קבוע אינו מוגדר", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                else
                {
                    //txtNotFirstPayment.Text = GetCorrectedNumericText(txtNotFirstPayment.Text);   // TEST
                    ConstPayment = decimal.Parse(GetCorrectedNumericText(txtNotFirstPayment.Text));
                }
            }
            //else
            //    ConstPayment = (long)ConstPayment/* / 100*/;

            ConstPayment = (decimal)Math.Round((double)ConstPayment, MidpointRounding.AwayFromZero);
            FirstPayment = (decimal)Math.Round((double)(MaxPayments - (ConstPayment * (NoPayment - 1)))/*, MidpointRounding.AwayFromZero*/);

            txtNotFirstPayment.Text = (ConstPayment).ToString("f2");
            txtFirstPayment.Text = (FirstPayment).ToString("f2");

            InputData.FirstPayment = txtFirstPayment.Text;
            InputData.ConstPayment = txtNotFirstPayment.Text;
        }

        private void cmbDeviceType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if ((sender as ComboBox).Text != InputData.DeviceTypeName)
            {
                InputData.DeviceType = (sender as ComboBox).SelectedIndex;
                InputData.DeviceTypeName = (sender as ComboBox).Text;
                if (chkPinpadCheck.Checked)
                    CheckPinPadDevice((sender as ComboBox).Text);
            }

            //InputData.DeviceType        = (sender as ComboBox).SelectedIndex;
            //InputData.DeviceTypeName    = (sender as ComboBox).Text;
        }

        private void btnDownloadPinPad_Click(object sender, EventArgs e)
        {
            InputData.Initialization    = false;
            InputData.StartBatch        = false;
            InputData.DownloadPP        = true;
            InputData.Cancel            = true;
            InputData.StatView          = false;    // added on 21/12/2017
            // added on 13/07/2021 : ////////////
            MessageBox.Show("יציאה מהתוכנה אשראית", CheckDLL.APPLICATION_NAME + " - Branch " + InputData.CompanyCode, MessageBoxButtons.OK, MessageBoxIcon.Information,
                MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
            // end added on 13/07/2021 //////////
            Close();
        }

        private void btnStatView_Click(object sender, EventArgs e)
        {
            InputData.Initialization    = false;
            InputData.StartBatch        = false;
            InputData.DownloadPP        = false;
            InputData.StatView          = true;    // added on 21/12/2017
            InputData.Cancel            = true;

            string fileName = Path.Combine(CheckDLL.WorkingDirectory, STAT_VIEW_FILE);
            //MessageBox.Show("StatView file = '" + fileName + "'", "TEST");  // TEST ONLY

            //Process process = Process.Start(fileName);
            //process.Start();
            //Process.Start(fileName);  // TEST
            //int id = process.Id;
            //Process tempProc = Process.GetProcessById(id);
            //tempProc.WaitForExit();

            // CORRECTED ON 16/01/2017 : ////////
            using (Process procnew = new Process())
            {
                //Process procnew = new Process();
                procnew.StartInfo.UseShellExecute = false;
                procnew.StartInfo.CreateNoWindow = true;
                procnew.StartInfo.WorkingDirectory = CheckDLL.WorkingDirectory;
                procnew.StartInfo.FileName = fileName;
                bool isStart = procnew.Start();
                if (isStart)
                    procnew.WaitForExit();
            }
            // END CORRECTIONS          
            //Close();
        }

        private void txtAmount_Leave(object sender, EventArgs e)
        {
            decimal Amount = 0.00M;

            if (!string.IsNullOrEmpty(txtAmount.Text))
            {
                Amount = Convert.ToDecimal(GetCorrectedNumericText(txtAmount.Text));        // corrected on 14/05/2018
                txtAmount.Text = Amount.ToString("f2");
            }
        }

        private void txtAmount_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Tab || e.KeyCode == Keys.Enter)
            {
                decimal Amount = 0.00M;
                if (!string.IsNullOrEmpty(txtAmount.Text))
                {
                    Amount = Convert.ToDecimal(GetCorrectedNumericText(txtAmount.Text));    // corrected on 14/05/2018
                    txtAmount.Text = Amount.ToString("f2");
                }
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape)
            {
                InputData.Cancel = true;
                InputData.StartBatch = false;
                InputData.StatView = false;
                // commented on 09/02/2021 : ////////////////////
                //MessageBox.Show("יציאה מהתוכנה אשראית", CheckDLL.APPLICATION_NAME, MessageBoxButtons.OK, MessageBoxIcon.Information,
                //    MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
                // corrected on 09/02/2021 : ////////////////////
                MessageBox.Show("יציאה מהתוכנה אשראית", CheckDLL.APPLICATION_NAME + " - Branch " + InputData.CompanyCode, MessageBoxButtons.OK, MessageBoxIcon.Information,
                    MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
                // end commented and corrected on 09/02/2021 ////
                Close();
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        // added on 05/02/2018
        private static void UpdateShvaTransmissionData()
        {
            string status = string.Empty;
            SBATransmissionData ShvaTransData = SBATransmissionData.GetSBATransmissionDataInstance();
            status = ShvaTransData.GetSBATransmissionData();
            if (!string.IsNullOrEmpty(status))
            {
                MessageBox.Show(status);
                return;
            }

            DataLayer DAL = DataLayer.GetDataLayer();
            status = DAL.UpdateShvaTransmissionData(ref ShvaTransData);
            if (!string.IsNullOrEmpty(status))
                MessageBox.Show(status);
            else
            {
                List<string> transList = DAL.GetTransactionsDataPerSbaReference(ShvaTransData.TransFile);
                if (transList != null && transList.Count != 0)
                    DAL.UpdateFormTableWithShvaTransData(ShvaTransData, transList);
            }
        }

        private void cmbTranCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            string value;
            if ((sender as ComboBox).SelectedIndex > 1)
                (sender as ComboBox).SelectedIndex = 0;

            grpBox_NumberUid.Visible = ((sender as ComboBox).SelectedIndex == 1);

            if (mti.TryGetValue((sender as ComboBox).Text, out value))
                InputData.MTI = value.ToString();
        }

        private void cmbClientInputPan_SelectedIndexChanged(object sender, EventArgs e)
        {
            string value;

            grpBox_Telephonit.Visible = ((sender as ComboBox).SelectedIndex == 1);

            if (panEntryMode.TryGetValue((sender as ComboBox).Text, out value))
                InputData.PanEntryMode = value.ToString();
        }

        private void txtMonth_TextChanged(object sender, EventArgs e)
        {   // added on 22/02/2018
            if ((sender as TextBox).Text.Length == 2)
            {
                txtYear.Focus();
                txtYear.SelectAll();
            }
        }

        private void btnSearchUID_Click(object sender, EventArgs e)
        {
            Form dealFinder = new EMV_DealFinder();
            dealFinder.ShowDialog();
            //Application.Run(new EMV_DealFinder());
            txtNumberUid.Text = InputData.OriginalUid;
        }

        private void btnCheckPinPadDevice_Click(object sender, EventArgs e)
        {
            CheckDLL.CheckPinPadDevice();
        }

        private string CheckPinPadDevice(string pinPadDeviceName)
        {
            return CheckDLL.CheckPinPadDevice(pinPadDeviceName);
        }

        private bool CheckPaymentData(double sum)
        {
            bool ret = true;
            int payments = 0;
            double firstPayment = 0D;
            double constPayment = 0D;
            StringBuilder sbError = new StringBuilder();
            if (!int.TryParse(txtNoPayment.Text, out payments) || payments <= 1)
            {
                sbError.Append("מספר תשלומים אינו תקין. אנא הקלד ערך חיובי גדול מ-1");
                sbError.Append("\r\n");
            }
            if (!double.TryParse(txtFirstPayment.Text, out firstPayment) || firstPayment <= 0.0)
            {
                sbError.Append("סכום תשלום ראשון אינו תקין. אנא הקלד מספר חיובי");
                sbError.Append("\r\n");
            }
            if (!double.TryParse(txtNotFirstPayment.Text, out constPayment) || constPayment <= 0.0)
            {
                sbError.Append("סכום תשלום קבוע אינו תקין. אנא הקלד מספר חיובי");
                sbError.Append("\r\n");
            }
            if (Convert.ToUInt32(sum * 100) != Convert.ToUInt32((firstPayment + constPayment * (payments - 1)) * 100))
            {
                sbError.Append("סכום של תשלומים אינו תואם סכום של עסקה");
                sbError.Append("\r\n");
            }
            if (sbError.Length > 0)
            {
                ret = false;
                MessageBox.Show(sbError.ToString(), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            return ret;
        }

        public static void CallUpdateShvaTransmitionData()
        {
            CheckDLL.WorkingDirectory = Path.GetDirectoryName(Assembly.GetEntryAssembly().Location);
            string fileName = Path.Combine(CheckDLL.WorkingDirectory, BATCH_EMV_FILE);
            // CORRECTED ON 16/01/2017 : ////////
            using (Process procnew = new Process())
            {
                procnew.StartInfo.UseShellExecute = false;
                procnew.StartInfo.CreateNoWindow = true;
                procnew.StartInfo.WorkingDirectory = CheckDLL.WorkingDirectory;
                procnew.StartInfo.FileName = fileName;
                bool isStart = procnew.Start();
                if (isStart)
                    procnew.WaitForExit();
            }
            // END CORRECTIONS
            UpdateShvaTransmissionData();
            MessageBox.Show("שידור לשב''א הסתיים", "AshraitEMV - שידור לשב''א", MessageBoxButtons.OK, MessageBoxIcon.Information,
                MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
        }

        // block of functions added on 13-14/05/2018 : //
        private void txtFirstPayment_Leave(object sender, EventArgs e)
        {
            (sender as TextBox).Text = GetCorrectedNumericText((sender as TextBox).Text);       // added on 14/05/2018
            FirstPaymentChanged();
        }

        private void txtFirstPayment_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Tab || e.KeyCode == Keys.Enter)
            {
                (sender as TextBox).Text = GetCorrectedNumericText((sender as TextBox).Text);   // added on 14/05/2018
                FirstPaymentChanged();
            }
        }

        private void FirstPaymentChanged()
        {
            int NoPayment = 0;
            decimal MaxPayments = 0.00M;
            decimal Amount = 0.00M;
            decimal FirstPayment = 0.00M;
            decimal ConstPayment = 0.00M;

            if (!decimal.TryParse(txtAmount.Text, out Amount) || Amount == 0)
            {
                MessageBox.Show("סכום התשלום אינו מוגדר", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else
                MaxPayments = Amount;

            if (!int.TryParse(txtNoPayment.Text, out NoPayment) || NoPayment <= 1)
            {
                MessageBox.Show("מספר התשלומים אינו תקין", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                //txtNoPayment.Text = DEFAULT_PAYMENTS;
                return;
            }

            if (!decimal.TryParse(txtFirstPayment.Text, out FirstPayment) || FirstPayment < 0)
            {
                MessageBox.Show("סכום תשלום ראשון אינו מוגדר", this.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ConstPayment = (decimal)Math.Round((double)((MaxPayments - FirstPayment) / (NoPayment - 1)), MidpointRounding.AwayFromZero);
            FirstPayment = (decimal)(MaxPayments - ConstPayment * (NoPayment - 1));
            txtFirstPayment.Text = (FirstPayment).ToString("f2");
            txtNotFirstPayment.Text = (ConstPayment).ToString("f2");

            InputData.FirstPayment = txtFirstPayment.Text;
            InputData.ConstPayment = txtNotFirstPayment.Text;
        }

        private string GetCorrectedNumericText(string inputText)
        {
            if (!inputText.All(c => Char.IsNumber(c)))
            {
                if ( (inputText.Contains(POINT) && inputText.IndexOf(POINT) != inputText.LastIndexOf(POINT)) ||
                    inputText.Any(c => (Char.IsLetter(c) || Char.IsSymbol(c) || (Char.IsPunctuation(c) && c != POINT)) ) )
                {
                    StringBuilder sb = new StringBuilder();
                    char[] chrArray = inputText.ToCharArray();
                    short chrIndex = 0; // current index of any char in array
                    int   position = inputText.Length - 3;  // expectable position of decimal point in the string

                    foreach (char c in chrArray)
                    {
                        if (char.IsNumber(c))
                            sb.Append(c);
                        if (c == POINT && chrIndex == position)
                            sb.Append(c);
                        chrIndex++;
                    }
                    if (sb.Length != 0)
                    {
                        inputText = sb.ToString().Trim(POINT);
                    }
                }
            }

            return inputText;
        }

        private void CorrectNumericText(object sender)
        {
            string temp = (sender as TextBox).Text;
            if (!string.IsNullOrEmpty(temp))
            {
                if (!temp.All(c => Char.IsNumber(c)))
                {
                    string corr = temp.Trim(temp.ToCharArray().FirstOrDefault(c => !Char.IsNumber(c) && c != '.'));
                    (sender as TextBox).Text = corr.Trim(corr.ToCharArray().LastOrDefault(c => !Char.IsNumber(c) && c != '.'));
                }
            }
        }

        private void chkEditSum_CheckedChanged(object sender, EventArgs e)
        {
            txtAmount.Enabled = ((CheckBox)sender).Checked;
        }

        private void btnInfo_Click(object sender, EventArgs e)
        {
            string dataSource = DataLayer.GetODBC_DataSource(AppDomain.CurrentDomain.BaseDirectory);
            StringBuilder strBuilder = new StringBuilder();
            strBuilder.Append("Program Version:\t\t").Append(InputData.VERSION).Append("\n\n");
            strBuilder.Append("שב''א Version:\t\t").Append(InputData.VERSION_ABS).Append("\n\n");
            //strBuilder.Append(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location)).Append('\n');
            //strBuilder.Append(Path.GetDirectoryName(Assembly.GetExecutingAssembly().GetName().CodeBase)).Append('\n');  // INCLUDE 'file:'
            //strBuilder.Append(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location)).Append('\n');
            //strBuilder.Append(Path.GetDirectoryName(Application.ExecutablePath)).Append('\n');
            //strBuilder.Append(Application.StartupPath).Append('\n');
            strBuilder.Append("ODBC Data Source:\t").Append(dataSource).Append("\n\n");
            strBuilder.Append("Ashrait EMV Directory:\t").Append(AppDomain.CurrentDomain.BaseDirectory).Append("\n\n");
            strBuilder.Append("כספים RRBS Directory:\t").Append(Directory.GetCurrentDirectory()).Append('\\').Append("\n\n");  // directory of run source
            strBuilder.Append("Ashrait:\t\t\t").Append((InputData.SecondaryAshrait) ? "Secondary" : "Primary").Append("\n");
            strBuilder.Append(":מספר סניף\t\t").Append(InputData.CompanyCode.ToString()).Append("\n");  // added on 02/02/2021
            strBuilder.Append("[t_log_ashrait].[logkod]:\t").Append(Program.LogKod.ToString()).Append("\n");  // added on 17/02/2021
            // INCLUDE FILE NAME:
            //strBuilder.Append(Assembly.GetExecutingAssembly().Location).Append('\n');
            //strBuilder.Append(Assembly.GetEntryAssembly().Location).Append('\n');

            MessageBox.Show(strBuilder.ToString(), "פרטי תוכנה", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}

