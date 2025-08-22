namespace AshraitEMV_test
{
    partial class EMV_InputForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblRetailerNum = new System.Windows.Forms.Label();
            this.txtRetailerNum = new System.Windows.Forms.TextBox();
            this.lblTerminal = new System.Windows.Forms.Label();
            this.txtTerminal = new System.Windows.Forms.TextBox();
            this.lblTranCategory = new System.Windows.Forms.Label();
            this.cmbTranCategory = new System.Windows.Forms.ComboBox();
            this.lblSerialCommPort = new System.Windows.Forms.Label();
            this.cmbSerialCommPort = new System.Windows.Forms.ComboBox();
            this.lblDeviceType = new System.Windows.Forms.Label();
            this.cmbDeviceType = new System.Windows.Forms.ComboBox();
            this.grpBox_CommonData = new System.Windows.Forms.GroupBox();
            this.txtSnif = new System.Windows.Forms.TextBox();
            this.lblSnif = new System.Windows.Forms.Label();
            this.lblVersion = new System.Windows.Forms.Label();
            this.btnClearAppLogFile = new System.Windows.Forms.Button();
            this.txtVersionABS = new System.Windows.Forms.TextBox();
            this.lblVersionABS = new System.Windows.Forms.Label();
            this.grpBox_OperationData = new System.Windows.Forms.GroupBox();
            this.chkEditSum = new System.Windows.Forms.CheckBox();
            this.chkPinpadCheck = new System.Windows.Forms.CheckBox();
            this.chkInitialization = new System.Windows.Forms.CheckBox();
            this.chkStartBatchEMV = new System.Windows.Forms.CheckBox();
            this.txtCurrency = new System.Windows.Forms.TextBox();
            this.lblCurrency = new System.Windows.Forms.Label();
            this.lblWarning = new System.Windows.Forms.Label();
            this.txtAmount = new System.Windows.Forms.TextBox();
            this.lblAmount = new System.Windows.Forms.Label();
            this.cmbTranType = new System.Windows.Forms.ComboBox();
            this.lblTranType = new System.Windows.Forms.Label();
            this.cmbCreditTerms = new System.Windows.Forms.ComboBox();
            this.lblCreditTerms = new System.Windows.Forms.Label();
            this.cmbClientInputPan = new System.Windows.Forms.ComboBox();
            this.lblClientInputPan = new System.Windows.Forms.Label();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnInit = new System.Windows.Forms.Button();
            this.btnPerformQuery = new System.Windows.Forms.Button();
            this.optBasicOperation = new System.Windows.Forms.RadioButton();
            this.optExtendedOperation = new System.Windows.Forms.RadioButton();
            this.grpBox_Query = new System.Windows.Forms.GroupBox();
            this.btnStartBatch = new System.Windows.Forms.Button();
            this.grpBox_Payments = new System.Windows.Forms.GroupBox();
            this.txtNotFirstPayment = new System.Windows.Forms.TextBox();
            this.lblNotFirstPayment = new System.Windows.Forms.Label();
            this.txtFirstPayment = new System.Windows.Forms.TextBox();
            this.lblFirstPayment = new System.Windows.Forms.Label();
            this.txtNoPayment = new System.Windows.Forms.TextBox();
            this.lblNoPayment = new System.Windows.Forms.Label();
            this.btnDownloadPinPad = new System.Windows.Forms.Button();
            this.btnStatView = new System.Windows.Forms.Button();
            this.grpBox_PrintResult = new System.Windows.Forms.GroupBox();
            this.chkPrintReceiptDealer = new System.Windows.Forms.CheckBox();
            this.chkPrintReceiptClient = new System.Windows.Forms.CheckBox();
            this.grpBox_TelAuth = new System.Windows.Forms.GroupBox();
            this.txtTelAuthNumber = new System.Windows.Forms.TextBox();
            this.lblTelAuthNumber = new System.Windows.Forms.Label();
            this.grpBox_NumberUid = new System.Windows.Forms.GroupBox();
            this.btnSearchUID = new System.Windows.Forms.Button();
            this.txtNumberUid = new System.Windows.Forms.TextBox();
            this.grpBox_Telephonit = new System.Windows.Forms.GroupBox();
            this.lblHint = new System.Windows.Forms.Label();
            this.txtID = new System.Windows.Forms.TextBox();
            this.lblCustID = new System.Windows.Forms.Label();
            this.txtCVV2 = new System.Windows.Forms.TextBox();
            this.lblCVV2 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.txtYear = new System.Windows.Forms.TextBox();
            this.txtMonth = new System.Windows.Forms.TextBox();
            this.lblExpired = new System.Windows.Forms.Label();
            this.txtCardNumber = new System.Windows.Forms.TextBox();
            this.lblCardNum = new System.Windows.Forms.Label();
            this.btnCheckPinPadDevice = new System.Windows.Forms.Button();
            this.btnInfo = new System.Windows.Forms.Button();
            this.lblAshrait = new System.Windows.Forms.Label();
            this.grpBox_CommonData.SuspendLayout();
            this.grpBox_OperationData.SuspendLayout();
            this.grpBox_Query.SuspendLayout();
            this.grpBox_Payments.SuspendLayout();
            this.grpBox_PrintResult.SuspendLayout();
            this.grpBox_TelAuth.SuspendLayout();
            this.grpBox_NumberUid.SuspendLayout();
            this.grpBox_Telephonit.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblRetailerNum
            // 
            this.lblRetailerNum.AutoSize = true;
            this.lblRetailerNum.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.lblRetailerNum.Location = new System.Drawing.Point(698, 42);
            this.lblRetailerNum.Name = "lblRetailerNum";
            this.lblRetailerNum.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblRetailerNum.Size = new System.Drawing.Size(80, 16);
            this.lblRetailerNum.TabIndex = 0;
            this.lblRetailerNum.Text = "מספר מסוף";
            // 
            // txtRetailerNum
            // 
            this.txtRetailerNum.Enabled = false;
            this.txtRetailerNum.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.txtRetailerNum.ForeColor = System.Drawing.Color.Red;
            this.txtRetailerNum.Location = new System.Drawing.Point(561, 37);
            this.txtRetailerNum.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtRetailerNum.MaxLength = 10;
            this.txtRetailerNum.Name = "txtRetailerNum";
            this.txtRetailerNum.ReadOnly = true;
            this.txtRetailerNum.Size = new System.Drawing.Size(125, 27);
            this.txtRetailerNum.TabIndex = 1;
            // 
            // lblTerminal
            // 
            this.lblTerminal.AutoSize = true;
            this.lblTerminal.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.lblTerminal.Location = new System.Drawing.Point(427, 55);
            this.lblTerminal.Name = "lblTerminal";
            this.lblTerminal.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblTerminal.Size = new System.Drawing.Size(79, 16);
            this.lblTerminal.TabIndex = 2;
            this.lblTerminal.Text = "מספר קופה";
            // 
            // txtTerminal
            // 
            this.txtTerminal.Enabled = false;
            this.txtTerminal.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.txtTerminal.Location = new System.Drawing.Point(378, 50);
            this.txtTerminal.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtTerminal.MaxLength = 3;
            this.txtTerminal.Name = "txtTerminal";
            this.txtTerminal.Size = new System.Drawing.Size(46, 27);
            this.txtTerminal.TabIndex = 3;
            // 
            // lblTranCategory
            // 
            this.lblTranCategory.AutoSize = true;
            this.lblTranCategory.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.lblTranCategory.Location = new System.Drawing.Point(426, 94);
            this.lblTranCategory.Name = "lblTranCategory";
            this.lblTranCategory.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblTranCategory.Size = new System.Drawing.Size(80, 16);
            this.lblTranCategory.TabIndex = 4;
            this.lblTranCategory.Text = "אפיון עסקה";
            // 
            // cmbTranCategory
            // 
            this.cmbTranCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTranCategory.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.cmbTranCategory.FormattingEnabled = true;
            this.cmbTranCategory.Items.AddRange(new object[] {
            "עסקה רגילה",
            "עסקת ביטול",
            "reversal"});
            this.cmbTranCategory.Location = new System.Drawing.Point(284, 89);
            this.cmbTranCategory.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cmbTranCategory.Name = "cmbTranCategory";
            this.cmbTranCategory.Size = new System.Drawing.Size(140, 27);
            this.cmbTranCategory.TabIndex = 5;
            this.cmbTranCategory.SelectedIndexChanged += new System.EventHandler(this.cmbTranCategory_SelectedIndexChanged);
            // 
            // lblSerialCommPort
            // 
            this.lblSerialCommPort.AutoSize = true;
            this.lblSerialCommPort.Location = new System.Drawing.Point(144, 42);
            this.lblSerialCommPort.Name = "lblSerialCommPort";
            this.lblSerialCommPort.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblSerialCommPort.Size = new System.Drawing.Size(97, 16);
            this.lblSerialCommPort.TabIndex = 6;
            this.lblSerialCommPort.Text = "חיבור ל-PinPad";
            // 
            // cmbSerialCommPort
            // 
            this.cmbSerialCommPort.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSerialCommPort.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.cmbSerialCommPort.FormattingEnabled = true;
            this.cmbSerialCommPort.Items.AddRange(new object[] {
            "COM1",
            "COM2",
            "COM3",
            "COM4",
            "COM5",
            "COM6",
            "COM7",
            "COM8",
            "COM9",
            "COM10",
            "COM11",
            "COM12",
            "COM13"});
            this.cmbSerialCommPort.Location = new System.Drawing.Point(20, 37);
            this.cmbSerialCommPort.Name = "cmbSerialCommPort";
            this.cmbSerialCommPort.Size = new System.Drawing.Size(121, 27);
            this.cmbSerialCommPort.TabIndex = 7;
            this.cmbSerialCommPort.SelectedIndexChanged += new System.EventHandler(this.cmbSerialCommPort_SelectedIndexChanged);
            // 
            // lblDeviceType
            // 
            this.lblDeviceType.AutoSize = true;
            this.lblDeviceType.Location = new System.Drawing.Point(169, 88);
            this.lblDeviceType.Name = "lblDeviceType";
            this.lblDeviceType.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblDeviceType.Size = new System.Drawing.Size(72, 16);
            this.lblDeviceType.TabIndex = 8;
            this.lblDeviceType.Text = "סוג מכשיר";
            // 
            // cmbDeviceType
            // 
            this.cmbDeviceType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDeviceType.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.cmbDeviceType.FormattingEnabled = true;
            this.cmbDeviceType.Items.AddRange(new object[] {
            "Verifone",
            "Caspit",
            "UICpp791",
            "XACpp8006",
            "PAXs300",
            "VerifoneVx805"});
            this.cmbDeviceType.Location = new System.Drawing.Point(20, 83);
            this.cmbDeviceType.Name = "cmbDeviceType";
            this.cmbDeviceType.Size = new System.Drawing.Size(130, 27);
            this.cmbDeviceType.TabIndex = 9;
            this.cmbDeviceType.SelectedIndexChanged += new System.EventHandler(this.cmbDeviceType_SelectedIndexChanged);
            // 
            // grpBox_CommonData
            // 
            this.grpBox_CommonData.Controls.Add(this.lblAshrait);
            this.grpBox_CommonData.Controls.Add(this.txtSnif);
            this.grpBox_CommonData.Controls.Add(this.lblSnif);
            this.grpBox_CommonData.Controls.Add(this.lblVersion);
            this.grpBox_CommonData.Controls.Add(this.btnClearAppLogFile);
            this.grpBox_CommonData.Controls.Add(this.txtVersionABS);
            this.grpBox_CommonData.Controls.Add(this.lblVersionABS);
            this.grpBox_CommonData.Location = new System.Drawing.Point(9, 3);
            this.grpBox_CommonData.Name = "grpBox_CommonData";
            this.grpBox_CommonData.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.grpBox_CommonData.Size = new System.Drawing.Size(796, 125);
            this.grpBox_CommonData.TabIndex = 10;
            this.grpBox_CommonData.TabStop = false;
            this.grpBox_CommonData.Text = "נתונים כלליים";
            // 
            // txtSnif
            // 
            this.txtSnif.Enabled = false;
            this.txtSnif.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.txtSnif.ForeColor = System.Drawing.Color.Blue;
            this.txtSnif.Location = new System.Drawing.Point(369, 12);
            this.txtSnif.Name = "txtSnif";
            this.txtSnif.ReadOnly = true;
            this.txtSnif.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtSnif.Size = new System.Drawing.Size(46, 27);
            this.txtSnif.TabIndex = 27;
            // 
            // lblSnif
            // 
            this.lblSnif.AutoSize = true;
            this.lblSnif.ForeColor = System.Drawing.Color.Blue;
            this.lblSnif.Location = new System.Drawing.Point(420, 15);
            this.lblSnif.Name = "lblSnif";
            this.lblSnif.Size = new System.Drawing.Size(76, 16);
            this.lblSnif.TabIndex = 26;
            this.lblSnif.Text = "מספר סניף";
            // 
            // lblVersion
            // 
            this.lblVersion.AutoSize = true;
            this.lblVersion.ForeColor = System.Drawing.Color.Red;
            this.lblVersion.Location = new System.Drawing.Point(12, 0);
            this.lblVersion.Name = "lblVersion";
            this.lblVersion.Size = new System.Drawing.Size(41, 16);
            this.lblVersion.TabIndex = 25;
            this.lblVersion.Text = "גרסה";
            this.lblVersion.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // btnClearAppLogFile
            // 
            this.btnClearAppLogFile.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.btnClearAppLogFile.Location = new System.Drawing.Point(278, 47);
            this.btnClearAppLogFile.Name = "btnClearAppLogFile";
            this.btnClearAppLogFile.Size = new System.Drawing.Size(82, 32);
            this.btnClearAppLogFile.TabIndex = 16;
            this.btnClearAppLogFile.Text = "רוקן קובץ היומן";
            this.btnClearAppLogFile.UseVisualStyleBackColor = true;
            this.btnClearAppLogFile.Visible = false;
            this.btnClearAppLogFile.Click += new System.EventHandler(this.lblCurrency_Click);
            // 
            // txtVersionABS
            // 
            this.txtVersionABS.Enabled = false;
            this.txtVersionABS.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.txtVersionABS.ForeColor = System.Drawing.Color.Brown;
            this.txtVersionABS.Location = new System.Drawing.Point(552, 83);
            this.txtVersionABS.Name = "txtVersionABS";
            this.txtVersionABS.ReadOnly = true;
            this.txtVersionABS.Size = new System.Drawing.Size(125, 27);
            this.txtVersionABS.TabIndex = 1;
            // 
            // lblVersionABS
            // 
            this.lblVersionABS.AutoSize = true;
            this.lblVersionABS.ForeColor = System.Drawing.Color.Brown;
            this.lblVersionABS.Location = new System.Drawing.Point(685, 89);
            this.lblVersionABS.Name = "lblVersionABS";
            this.lblVersionABS.Size = new System.Drawing.Size(81, 16);
            this.lblVersionABS.TabIndex = 0;
            this.lblVersionABS.Text = "גרסת שב\'\'א";
            // 
            // grpBox_OperationData
            // 
            this.grpBox_OperationData.Controls.Add(this.chkEditSum);
            this.grpBox_OperationData.Controls.Add(this.chkPinpadCheck);
            this.grpBox_OperationData.Controls.Add(this.chkInitialization);
            this.grpBox_OperationData.Controls.Add(this.chkStartBatchEMV);
            this.grpBox_OperationData.Controls.Add(this.txtCurrency);
            this.grpBox_OperationData.Controls.Add(this.lblCurrency);
            this.grpBox_OperationData.Controls.Add(this.lblWarning);
            this.grpBox_OperationData.Controls.Add(this.txtAmount);
            this.grpBox_OperationData.Controls.Add(this.lblAmount);
            this.grpBox_OperationData.Controls.Add(this.cmbTranType);
            this.grpBox_OperationData.Controls.Add(this.lblTranType);
            this.grpBox_OperationData.Controls.Add(this.cmbCreditTerms);
            this.grpBox_OperationData.Controls.Add(this.lblCreditTerms);
            this.grpBox_OperationData.Controls.Add(this.cmbClientInputPan);
            this.grpBox_OperationData.Controls.Add(this.lblClientInputPan);
            this.grpBox_OperationData.Location = new System.Drawing.Point(9, 130);
            this.grpBox_OperationData.Name = "grpBox_OperationData";
            this.grpBox_OperationData.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.grpBox_OperationData.Size = new System.Drawing.Size(796, 138);
            this.grpBox_OperationData.TabIndex = 11;
            this.grpBox_OperationData.TabStop = false;
            this.grpBox_OperationData.Text = "נתוני עסקה";
            // 
            // chkEditSum
            // 
            this.chkEditSum.AutoSize = true;
            this.chkEditSum.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.chkEditSum.ForeColor = System.Drawing.Color.Red;
            this.chkEditSum.Location = new System.Drawing.Point(8, 29);
            this.chkEditSum.Name = "chkEditSum";
            this.chkEditSum.Size = new System.Drawing.Size(100, 20);
            this.chkEditSum.TabIndex = 17;
            this.chkEditSum.Text = "שינוי בסכום";
            this.chkEditSum.UseVisualStyleBackColor = true;
            this.chkEditSum.CheckedChanged += new System.EventHandler(this.chkEditSum_CheckedChanged);
            // 
            // chkPinpadCheck
            // 
            this.chkPinpadCheck.AutoSize = true;
            this.chkPinpadCheck.Location = new System.Drawing.Point(6, 66);
            this.chkPinpadCheck.Name = "chkPinpadCheck";
            this.chkPinpadCheck.Size = new System.Drawing.Size(145, 20);
            this.chkPinpadCheck.TabIndex = 16;
            this.chkPinpadCheck.Text = "בדיקת סוג המכשיר";
            this.chkPinpadCheck.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.chkPinpadCheck.UseVisualStyleBackColor = true;
            // 
            // chkInitialization
            // 
            this.chkInitialization.AutoSize = true;
            this.chkInitialization.Location = new System.Drawing.Point(36, 104);
            this.chkInitialization.Name = "chkInitialization";
            this.chkInitialization.Size = new System.Drawing.Size(115, 20);
            this.chkInitialization.TabIndex = 15;
            this.chkInitialization.Text = "איתחול מכשיר";
            this.chkInitialization.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.chkInitialization.UseVisualStyleBackColor = true;
            // 
            // chkStartBatchEMV
            // 
            this.chkStartBatchEMV.AutoSize = true;
            this.chkStartBatchEMV.Location = new System.Drawing.Point(222, 104);
            this.chkStartBatchEMV.Name = "chkStartBatchEMV";
            this.chkStartBatchEMV.Size = new System.Drawing.Size(167, 20);
            this.chkStartBatchEMV.TabIndex = 11;
            this.chkStartBatchEMV.Text = "הקמת תקשורת לשב\'\'א";
            this.chkStartBatchEMV.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.chkStartBatchEMV.UseVisualStyleBackColor = true;
            // 
            // txtCurrency
            // 
            this.txtCurrency.Enabled = false;
            this.txtCurrency.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.txtCurrency.Location = new System.Drawing.Point(223, 63);
            this.txtCurrency.Name = "txtCurrency";
            this.txtCurrency.ReadOnly = true;
            this.txtCurrency.Size = new System.Drawing.Size(70, 27);
            this.txtCurrency.TabIndex = 10;
            // 
            // lblCurrency
            // 
            this.lblCurrency.AutoSize = true;
            this.lblCurrency.Location = new System.Drawing.Point(343, 68);
            this.lblCurrency.Name = "lblCurrency";
            this.lblCurrency.Size = new System.Drawing.Size(70, 16);
            this.lblCurrency.TabIndex = 9;
            this.lblCurrency.Text = "קוד מטבע";
            this.lblCurrency.Click += new System.EventHandler(this.lblCurrency_Click);
            // 
            // lblWarning
            // 
            this.lblWarning.AutoSize = true;
            this.lblWarning.BackColor = System.Drawing.SystemColors.Window;
            this.lblWarning.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.lblWarning.ForeColor = System.Drawing.Color.Red;
            this.lblWarning.Location = new System.Drawing.Point(162, 31);
            this.lblWarning.Name = "lblWarning";
            this.lblWarning.Size = new System.Drawing.Size(84, 16);
            this.lblWarning.TabIndex = 8;
            this.lblWarning.Text = "* שדה חובה";
            this.lblWarning.Visible = false;
            // 
            // txtAmount
            // 
            this.txtAmount.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.txtAmount.Location = new System.Drawing.Point(146, 25);
            this.txtAmount.Name = "txtAmount";
            this.txtAmount.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtAmount.Size = new System.Drawing.Size(147, 27);
            this.txtAmount.TabIndex = 7;
            this.txtAmount.WordWrap = false;
            this.txtAmount.TextChanged += new System.EventHandler(this.txtAmount_TextChanged);
            this.txtAmount.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtAmount_KeyDown);
            this.txtAmount.Leave += new System.EventHandler(this.txtAmount_Leave);
            // 
            // lblAmount
            // 
            this.lblAmount.AutoSize = true;
            this.lblAmount.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.lblAmount.Location = new System.Drawing.Point(298, 31);
            this.lblAmount.Name = "lblAmount";
            this.lblAmount.Size = new System.Drawing.Size(93, 16);
            this.lblAmount.TabIndex = 6;
            this.lblAmount.Text = "סכום בשקלים";
            // 
            // cmbTranType
            // 
            this.cmbTranType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTranType.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.cmbTranType.FormattingEnabled = true;
            this.cmbTranType.Items.AddRange(new object[] {
            "חובה רגילה",
            "פריקה",
            "חובה מאולצת",
            "CashBack",
            "מזומן",
            "הוראת קבע",
            "בירור יתרה",
            "זכות",
            "טעינה"});
            this.cmbTranType.Location = new System.Drawing.Point(435, 100);
            this.cmbTranType.Name = "cmbTranType";
            this.cmbTranType.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.cmbTranType.Size = new System.Drawing.Size(200, 27);
            this.cmbTranType.TabIndex = 5;
            this.cmbTranType.SelectedIndexChanged += new System.EventHandler(this.cmbTranType_SelectedIndexChanged);
            // 
            // lblTranType
            // 
            this.lblTranType.AutoSize = true;
            this.lblTranType.Location = new System.Drawing.Point(694, 105);
            this.lblTranType.Name = "lblTranType";
            this.lblTranType.Size = new System.Drawing.Size(69, 16);
            this.lblTranType.TabIndex = 4;
            this.lblTranType.Text = "סוג עסקה";
            // 
            // cmbCreditTerms
            // 
            this.cmbCreditTerms.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCreditTerms.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.cmbCreditTerms.FormattingEnabled = true;
            this.cmbCreditTerms.Items.AddRange(new object[] {
            "רגיל",
            "עדיף/+30 /ישראקרדיט",
            "חיוב מיידי",
            "קרדיט",
            "תשלומים"});
            this.cmbCreditTerms.Location = new System.Drawing.Point(435, 63);
            this.cmbCreditTerms.Name = "cmbCreditTerms";
            this.cmbCreditTerms.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.cmbCreditTerms.Size = new System.Drawing.Size(200, 27);
            this.cmbCreditTerms.TabIndex = 3;
            this.cmbCreditTerms.SelectedIndexChanged += new System.EventHandler(this.cmbCreditTerms_SelectedIndexChanged);
            // 
            // lblCreditTerms
            // 
            this.lblCreditTerms.AutoSize = true;
            this.lblCreditTerms.Location = new System.Drawing.Point(690, 68);
            this.lblCreditTerms.Name = "lblCreditTerms";
            this.lblCreditTerms.Size = new System.Drawing.Size(73, 16);
            this.lblCreditTerms.TabIndex = 2;
            this.lblCreditTerms.Text = "סוג אשראי";
            // 
            // cmbClientInputPan
            // 
            this.cmbClientInputPan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbClientInputPan.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.cmbClientInputPan.FormattingEnabled = true;
            this.cmbClientInputPan.Items.AddRange(new object[] {
            "PinPad",
            "טלפונית"});
            this.cmbClientInputPan.Location = new System.Drawing.Point(435, 26);
            this.cmbClientInputPan.Name = "cmbClientInputPan";
            this.cmbClientInputPan.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.cmbClientInputPan.Size = new System.Drawing.Size(200, 27);
            this.cmbClientInputPan.TabIndex = 1;
            this.cmbClientInputPan.SelectedIndexChanged += new System.EventHandler(this.cmbClientInputPan_SelectedIndexChanged);
            // 
            // lblClientInputPan
            // 
            this.lblClientInputPan.AutoSize = true;
            this.lblClientInputPan.Location = new System.Drawing.Point(641, 31);
            this.lblClientInputPan.Name = "lblClientInputPan";
            this.lblClientInputPan.Size = new System.Drawing.Size(122, 16);
            this.lblClientInputPan.TabIndex = 0;
            this.lblClientInputPan.Text = "מקור נתוני הכרטיס";
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.LightGray;
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.btnCancel.Location = new System.Drawing.Point(12, 541);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btnCancel.Size = new System.Drawing.Size(105, 25);
            this.btnCancel.TabIndex = 12;
            this.btnCancel.Text = "יציאה";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnInit
            // 
            this.btnInit.BackColor = System.Drawing.Color.LightSkyBlue;
            this.btnInit.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.btnInit.ForeColor = System.Drawing.Color.Red;
            this.btnInit.Location = new System.Drawing.Point(132, 541);
            this.btnInit.Name = "btnInit";
            this.btnInit.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btnInit.Size = new System.Drawing.Size(105, 25);
            this.btnInit.TabIndex = 13;
            this.btnInit.Text = "איתחול מכשיר";
            this.btnInit.UseVisualStyleBackColor = false;
            this.btnInit.Click += new System.EventHandler(this.btnInit_Click);
            // 
            // btnPerformQuery
            // 
            this.btnPerformQuery.BackColor = System.Drawing.Color.LightGreen;
            this.btnPerformQuery.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.btnPerformQuery.Location = new System.Drawing.Point(276, 27);
            this.btnPerformQuery.Name = "btnPerformQuery";
            this.btnPerformQuery.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btnPerformQuery.Size = new System.Drawing.Size(130, 25);
            this.btnPerformQuery.TabIndex = 14;
            this.btnPerformQuery.Text = "בצע שאילתא";
            this.btnPerformQuery.UseVisualStyleBackColor = false;
            this.btnPerformQuery.Click += new System.EventHandler(this.btnPerformQuery_Click);
            // 
            // optBasicOperation
            // 
            this.optBasicOperation.AutoSize = true;
            this.optBasicOperation.Checked = true;
            this.optBasicOperation.Location = new System.Drawing.Point(115, 12);
            this.optBasicOperation.Name = "optBasicOperation";
            this.optBasicOperation.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.optBasicOperation.Size = new System.Drawing.Size(114, 20);
            this.optBasicOperation.TabIndex = 15;
            this.optBasicOperation.TabStop = true;
            this.optBasicOperation.Text = "עסקה בסיסית";
            this.optBasicOperation.UseVisualStyleBackColor = true;
            // 
            // optExtendedOperation
            // 
            this.optExtendedOperation.AutoSize = true;
            this.optExtendedOperation.Location = new System.Drawing.Point(17, 36);
            this.optExtendedOperation.Name = "optExtendedOperation";
            this.optExtendedOperation.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.optExtendedOperation.Size = new System.Drawing.Size(213, 20);
            this.optExtendedOperation.TabIndex = 16;
            this.optExtendedOperation.TabStop = true;
            this.optExtendedOperation.Text = "עסקה עם קבלת פרטים נוספים";
            this.optExtendedOperation.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.optExtendedOperation.UseVisualStyleBackColor = true;
            // 
            // grpBox_Query
            // 
            this.grpBox_Query.Controls.Add(this.optExtendedOperation);
            this.grpBox_Query.Controls.Add(this.optBasicOperation);
            this.grpBox_Query.Controls.Add(this.btnPerformQuery);
            this.grpBox_Query.Location = new System.Drawing.Point(394, 497);
            this.grpBox_Query.Name = "grpBox_Query";
            this.grpBox_Query.Size = new System.Drawing.Size(411, 67);
            this.grpBox_Query.TabIndex = 17;
            this.grpBox_Query.TabStop = false;
            // 
            // btnStartBatch
            // 
            this.btnStartBatch.BackColor = System.Drawing.Color.Yellow;
            this.btnStartBatch.ForeColor = System.Drawing.Color.Black;
            this.btnStartBatch.Location = new System.Drawing.Point(248, 541);
            this.btnStartBatch.Name = "btnStartBatch";
            this.btnStartBatch.Size = new System.Drawing.Size(105, 25);
            this.btnStartBatch.TabIndex = 18;
            this.btnStartBatch.Text = "שידור לשב\'\'א";
            this.btnStartBatch.UseVisualStyleBackColor = false;
            this.btnStartBatch.Click += new System.EventHandler(this.btnStartBatch_Click);
            // 
            // grpBox_Payments
            // 
            this.grpBox_Payments.Controls.Add(this.txtNotFirstPayment);
            this.grpBox_Payments.Controls.Add(this.lblNotFirstPayment);
            this.grpBox_Payments.Controls.Add(this.txtFirstPayment);
            this.grpBox_Payments.Controls.Add(this.lblFirstPayment);
            this.grpBox_Payments.Controls.Add(this.txtNoPayment);
            this.grpBox_Payments.Controls.Add(this.lblNoPayment);
            this.grpBox_Payments.Enabled = false;
            this.grpBox_Payments.ForeColor = System.Drawing.Color.Blue;
            this.grpBox_Payments.Location = new System.Drawing.Point(9, 270);
            this.grpBox_Payments.Name = "grpBox_Payments";
            this.grpBox_Payments.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.grpBox_Payments.Size = new System.Drawing.Size(796, 61);
            this.grpBox_Payments.TabIndex = 19;
            this.grpBox_Payments.TabStop = false;
            this.grpBox_Payments.Text = "עסקת תשלומים";
            this.grpBox_Payments.Visible = false;
            // 
            // txtNotFirstPayment
            // 
            this.txtNotFirstPayment.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.txtNotFirstPayment.Location = new System.Drawing.Point(13, 24);
            this.txtNotFirstPayment.Name = "txtNotFirstPayment";
            this.txtNotFirstPayment.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtNotFirstPayment.Size = new System.Drawing.Size(100, 27);
            this.txtNotFirstPayment.TabIndex = 5;
            this.txtNotFirstPayment.WordWrap = false;
            this.txtNotFirstPayment.TextChanged += new System.EventHandler(this.txtNotFirstPayment_TextChanged);
            // 
            // lblNotFirstPayment
            // 
            this.lblNotFirstPayment.AutoSize = true;
            this.lblNotFirstPayment.Location = new System.Drawing.Point(119, 29);
            this.lblNotFirstPayment.Name = "lblNotFirstPayment";
            this.lblNotFirstPayment.Size = new System.Drawing.Size(120, 16);
            this.lblNotFirstPayment.TabIndex = 4;
            this.lblNotFirstPayment.Text = "סכום תשלום קבוע";
            this.lblNotFirstPayment.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtFirstPayment
            // 
            this.txtFirstPayment.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.txtFirstPayment.Location = new System.Drawing.Point(286, 24);
            this.txtFirstPayment.Name = "txtFirstPayment";
            this.txtFirstPayment.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtFirstPayment.Size = new System.Drawing.Size(100, 27);
            this.txtFirstPayment.TabIndex = 3;
            this.txtFirstPayment.WordWrap = false;
            this.txtFirstPayment.TextChanged += new System.EventHandler(this.txtFirstPayment_TextChanged);
            this.txtFirstPayment.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtFirstPayment_KeyDown);
            this.txtFirstPayment.Leave += new System.EventHandler(this.txtFirstPayment_Leave);
            // 
            // lblFirstPayment
            // 
            this.lblFirstPayment.AutoSize = true;
            this.lblFirstPayment.Location = new System.Drawing.Point(396, 29);
            this.lblFirstPayment.Name = "lblFirstPayment";
            this.lblFirstPayment.Size = new System.Drawing.Size(126, 16);
            this.lblFirstPayment.TabIndex = 2;
            this.lblFirstPayment.Text = "סכום תשלום ראשון";
            this.lblFirstPayment.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtNoPayment
            // 
            this.txtNoPayment.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.txtNoPayment.Location = new System.Drawing.Point(577, 24);
            this.txtNoPayment.Name = "txtNoPayment";
            this.txtNoPayment.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtNoPayment.Size = new System.Drawing.Size(50, 27);
            this.txtNoPayment.TabIndex = 1;
            this.txtNoPayment.WordWrap = false;
            this.txtNoPayment.TextChanged += new System.EventHandler(this.txtNoPayment_TextChanged);
            this.txtNoPayment.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtNoPayment_KeyDown);
            this.txtNoPayment.Leave += new System.EventHandler(this.txtNoPayment_Leave);
            // 
            // lblNoPayment
            // 
            this.lblNoPayment.AutoSize = true;
            this.lblNoPayment.Location = new System.Drawing.Point(639, 29);
            this.lblNoPayment.Name = "lblNoPayment";
            this.lblNoPayment.Size = new System.Drawing.Size(103, 16);
            this.lblNoPayment.TabIndex = 0;
            this.lblNoPayment.Text = "מספר תשלומים";
            this.lblNoPayment.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // btnDownloadPinPad
            // 
            this.btnDownloadPinPad.BackColor = System.Drawing.Color.Orange;
            this.btnDownloadPinPad.Location = new System.Drawing.Point(132, 504);
            this.btnDownloadPinPad.Name = "btnDownloadPinPad";
            this.btnDownloadPinPad.Size = new System.Drawing.Size(105, 25);
            this.btnDownloadPinPad.TabIndex = 6;
            this.btnDownloadPinPad.Text = "PinPad הורדת";
            this.btnDownloadPinPad.UseVisualStyleBackColor = false;
            this.btnDownloadPinPad.Click += new System.EventHandler(this.btnDownloadPinPad_Click);
            // 
            // btnStatView
            // 
            this.btnStatView.BackColor = System.Drawing.Color.DeepSkyBlue;
            this.btnStatView.Location = new System.Drawing.Point(248, 504);
            this.btnStatView.Name = "btnStatView";
            this.btnStatView.Size = new System.Drawing.Size(105, 25);
            this.btnStatView.TabIndex = 20;
            this.btnStatView.Text = " נתוני שידור";
            this.btnStatView.UseVisualStyleBackColor = false;
            this.btnStatView.Click += new System.EventHandler(this.btnStatView_Click);
            // 
            // grpBox_PrintResult
            // 
            this.grpBox_PrintResult.Controls.Add(this.chkPrintReceiptDealer);
            this.grpBox_PrintResult.Controls.Add(this.chkPrintReceiptClient);
            this.grpBox_PrintResult.Location = new System.Drawing.Point(511, 339);
            this.grpBox_PrintResult.Name = "grpBox_PrintResult";
            this.grpBox_PrintResult.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.grpBox_PrintResult.Size = new System.Drawing.Size(294, 61);
            this.grpBox_PrintResult.TabIndex = 21;
            this.grpBox_PrintResult.TabStop = false;
            this.grpBox_PrintResult.Text = "הדפסת פתקית ללקוח/לסוחר";
            // 
            // chkPrintReceiptDealer
            // 
            this.chkPrintReceiptDealer.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.chkPrintReceiptDealer.AutoSize = true;
            this.chkPrintReceiptDealer.Location = new System.Drawing.Point(30, 24);
            this.chkPrintReceiptDealer.Name = "chkPrintReceiptDealer";
            this.chkPrintReceiptDealer.Size = new System.Drawing.Size(127, 20);
            this.chkPrintReceiptDealer.TabIndex = 1;
            this.chkPrintReceiptDealer.Text = "עותק בית העסק";
            this.chkPrintReceiptDealer.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.chkPrintReceiptDealer.UseVisualStyleBackColor = true;
            // 
            // chkPrintReceiptClient
            // 
            this.chkPrintReceiptClient.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.chkPrintReceiptClient.AutoSize = true;
            this.chkPrintReceiptClient.Location = new System.Drawing.Point(184, 24);
            this.chkPrintReceiptClient.Name = "chkPrintReceiptClient";
            this.chkPrintReceiptClient.Size = new System.Drawing.Size(102, 20);
            this.chkPrintReceiptClient.TabIndex = 0;
            this.chkPrintReceiptClient.Text = "עותק הלקוח";
            this.chkPrintReceiptClient.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.chkPrintReceiptClient.UseVisualStyleBackColor = true;
            // 
            // grpBox_TelAuth
            // 
            this.grpBox_TelAuth.Controls.Add(this.txtTelAuthNumber);
            this.grpBox_TelAuth.Controls.Add(this.lblTelAuthNumber);
            this.grpBox_TelAuth.Location = new System.Drawing.Point(9, 339);
            this.grpBox_TelAuth.Name = "grpBox_TelAuth";
            this.grpBox_TelAuth.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.grpBox_TelAuth.Size = new System.Drawing.Size(204, 61);
            this.grpBox_TelAuth.TabIndex = 22;
            this.grpBox_TelAuth.TabStop = false;
            this.grpBox_TelAuth.Text = "אישור ממענה קולי";
            // 
            // txtTelAuthNumber
            // 
            this.txtTelAuthNumber.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTelAuthNumber.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.txtTelAuthNumber.Location = new System.Drawing.Point(12, 24);
            this.txtTelAuthNumber.MaxLength = 7;
            this.txtTelAuthNumber.Name = "txtTelAuthNumber";
            this.txtTelAuthNumber.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtTelAuthNumber.Size = new System.Drawing.Size(76, 27);
            this.txtTelAuthNumber.TabIndex = 1;
            this.txtTelAuthNumber.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblTelAuthNumber
            // 
            this.lblTelAuthNumber.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTelAuthNumber.AutoSize = true;
            this.lblTelAuthNumber.Location = new System.Drawing.Point(90, 29);
            this.lblTelAuthNumber.Name = "lblTelAuthNumber";
            this.lblTelAuthNumber.Size = new System.Drawing.Size(93, 16);
            this.lblTelAuthNumber.TabIndex = 0;
            this.lblTelAuthNumber.Text = "מספר האישור";
            // 
            // grpBox_NumberUid
            // 
            this.grpBox_NumberUid.Controls.Add(this.btnSearchUID);
            this.grpBox_NumberUid.Controls.Add(this.txtNumberUid);
            this.grpBox_NumberUid.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.grpBox_NumberUid.Location = new System.Drawing.Point(225, 339);
            this.grpBox_NumberUid.Name = "grpBox_NumberUid";
            this.grpBox_NumberUid.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.grpBox_NumberUid.Size = new System.Drawing.Size(274, 61);
            this.grpBox_NumberUid.TabIndex = 23;
            this.grpBox_NumberUid.TabStop = false;
            this.grpBox_NumberUid.Text = "מספר מזהה עסקה מקורי (UID)";
            this.grpBox_NumberUid.Visible = false;
            // 
            // btnSearchUID
            // 
            this.btnSearchUID.BackColor = System.Drawing.Color.LightGreen;
            this.btnSearchUID.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.btnSearchUID.Location = new System.Drawing.Point(6, 21);
            this.btnSearchUID.Name = "btnSearchUID";
            this.btnSearchUID.Size = new System.Drawing.Size(41, 30);
            this.btnSearchUID.TabIndex = 12;
            this.btnSearchUID.Text = "חפש";
            this.btnSearchUID.UseVisualStyleBackColor = false;
            this.btnSearchUID.Click += new System.EventHandler(this.btnSearchUID_Click);
            // 
            // txtNumberUid
            // 
            this.txtNumberUid.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.txtNumberUid.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.txtNumberUid.Location = new System.Drawing.Point(49, 22);
            this.txtNumberUid.MaxLength = 23;
            this.txtNumberUid.Name = "txtNumberUid";
            this.txtNumberUid.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtNumberUid.Size = new System.Drawing.Size(218, 27);
            this.txtNumberUid.TabIndex = 0;
            // 
            // grpBox_Telephonit
            // 
            this.grpBox_Telephonit.Controls.Add(this.lblHint);
            this.grpBox_Telephonit.Controls.Add(this.txtID);
            this.grpBox_Telephonit.Controls.Add(this.lblCustID);
            this.grpBox_Telephonit.Controls.Add(this.txtCVV2);
            this.grpBox_Telephonit.Controls.Add(this.lblCVV2);
            this.grpBox_Telephonit.Controls.Add(this.textBox1);
            this.grpBox_Telephonit.Controls.Add(this.txtYear);
            this.grpBox_Telephonit.Controls.Add(this.txtMonth);
            this.grpBox_Telephonit.Controls.Add(this.lblExpired);
            this.grpBox_Telephonit.Controls.Add(this.txtCardNumber);
            this.grpBox_Telephonit.Controls.Add(this.lblCardNum);
            this.grpBox_Telephonit.ForeColor = System.Drawing.Color.DarkRed;
            this.grpBox_Telephonit.Location = new System.Drawing.Point(9, 407);
            this.grpBox_Telephonit.Name = "grpBox_Telephonit";
            this.grpBox_Telephonit.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.grpBox_Telephonit.Size = new System.Drawing.Size(796, 88);
            this.grpBox_Telephonit.TabIndex = 24;
            this.grpBox_Telephonit.TabStop = false;
            this.grpBox_Telephonit.Text = "עסקה טלפונית";
            // 
            // lblHint
            // 
            this.lblHint.AutoSize = true;
            this.lblHint.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.lblHint.Location = new System.Drawing.Point(287, 25);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(91, 16);
            this.lblHint.TabIndex = 11;
            this.lblHint.Text = "(MM)   /   (YY)";
            this.lblHint.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtID
            // 
            this.txtID.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.txtID.Location = new System.Drawing.Point(10, 48);
            this.txtID.MaxLength = 9;
            this.txtID.Name = "txtID";
            this.txtID.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtID.Size = new System.Drawing.Size(100, 27);
            this.txtID.TabIndex = 10;
            this.txtID.WordWrap = false;
            // 
            // lblCustID
            // 
            this.lblCustID.AutoSize = true;
            this.lblCustID.Location = new System.Drawing.Point(88, 25);
            this.lblCustID.Name = "lblCustID";
            this.lblCustID.Size = new System.Drawing.Size(87, 16);
            this.lblCustID.TabIndex = 9;
            this.lblCustID.Text = "תעודת זהות:";
            this.lblCustID.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtCVV2
            // 
            this.txtCVV2.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.txtCVV2.Location = new System.Drawing.Point(203, 48);
            this.txtCVV2.MaxLength = 4;
            this.txtCVV2.Name = "txtCVV2";
            this.txtCVV2.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtCVV2.Size = new System.Drawing.Size(55, 27);
            this.txtCVV2.TabIndex = 8;
            this.txtCVV2.WordWrap = false;
            // 
            // lblCVV2
            // 
            this.lblCVV2.AutoSize = true;
            this.lblCVV2.Location = new System.Drawing.Point(214, 25);
            this.lblCVV2.Name = "lblCVV2";
            this.lblCVV2.Size = new System.Drawing.Size(32, 16);
            this.lblCVV2.TabIndex = 7;
            this.lblCVV2.Text = "CVV";
            this.lblCVV2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // textBox1
            // 
            this.textBox1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox1.Enabled = false;
            this.textBox1.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.textBox1.Location = new System.Drawing.Point(326, 51);
            this.textBox1.MaxLength = 1;
            this.textBox1.Name = "textBox1";
            this.textBox1.ReadOnly = true;
            this.textBox1.Size = new System.Drawing.Size(12, 20);
            this.textBox1.TabIndex = 6;
            this.textBox1.Text = "/";
            this.textBox1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtYear
            // 
            this.txtYear.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.txtYear.Location = new System.Drawing.Point(338, 48);
            this.txtYear.MaxLength = 2;
            this.txtYear.Name = "txtYear";
            this.txtYear.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtYear.Size = new System.Drawing.Size(40, 27);
            this.txtYear.TabIndex = 4;
            this.txtYear.Tag = "";
            this.txtYear.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtYear.WordWrap = false;
            // 
            // txtMonth
            // 
            this.txtMonth.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.txtMonth.Location = new System.Drawing.Point(286, 48);
            this.txtMonth.MaxLength = 2;
            this.txtMonth.Name = "txtMonth";
            this.txtMonth.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtMonth.Size = new System.Drawing.Size(40, 27);
            this.txtMonth.TabIndex = 3;
            this.txtMonth.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtMonth.WordWrap = false;
            this.txtMonth.TextChanged += new System.EventHandler(this.txtMonth_TextChanged);
            // 
            // lblExpired
            // 
            this.lblExpired.AutoSize = true;
            this.lblExpired.Location = new System.Drawing.Point(377, 25);
            this.lblExpired.Name = "lblExpired";
            this.lblExpired.Size = new System.Drawing.Size(88, 16);
            this.lblExpired.TabIndex = 2;
            this.lblExpired.Text = "תאריך תוקף:";
            this.lblExpired.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtCardNumber
            // 
            this.txtCardNumber.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.txtCardNumber.Location = new System.Drawing.Point(496, 48);
            this.txtCardNumber.MaxLength = 19;
            this.txtCardNumber.Name = "txtCardNumber";
            this.txtCardNumber.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtCardNumber.Size = new System.Drawing.Size(185, 27);
            this.txtCardNumber.TabIndex = 1;
            this.txtCardNumber.WordWrap = false;
            // 
            // lblCardNum
            // 
            this.lblCardNum.AutoSize = true;
            this.lblCardNum.Location = new System.Drawing.Point(654, 25);
            this.lblCardNum.Name = "lblCardNum";
            this.lblCardNum.Size = new System.Drawing.Size(92, 16);
            this.lblCardNum.TabIndex = 0;
            this.lblCardNum.Text = "מספר כרטיס:";
            this.lblCardNum.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnCheckPinPadDevice
            // 
            this.btnCheckPinPadDevice.BackColor = System.Drawing.Color.Turquoise;
            this.btnCheckPinPadDevice.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.btnCheckPinPadDevice.ForeColor = System.Drawing.Color.DarkRed;
            this.btnCheckPinPadDevice.Location = new System.Drawing.Point(12, 504);
            this.btnCheckPinPadDevice.Name = "btnCheckPinPadDevice";
            this.btnCheckPinPadDevice.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btnCheckPinPadDevice.Size = new System.Drawing.Size(105, 25);
            this.btnCheckPinPadDevice.TabIndex = 12;
            this.btnCheckPinPadDevice.Text = "נתוני מכשיר";
            this.btnCheckPinPadDevice.UseVisualStyleBackColor = false;
            this.btnCheckPinPadDevice.Click += new System.EventHandler(this.btnCheckPinPadDevice_Click);
            // 
            // btnInfo
            // 
            this.btnInfo.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.btnInfo.Font = new System.Drawing.Font("Arial", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.btnInfo.Location = new System.Drawing.Point(361, 521);
            this.btnInfo.Name = "btnInfo";
            this.btnInfo.Size = new System.Drawing.Size(24, 25);
            this.btnInfo.TabIndex = 25;
            this.btnInfo.Text = "i";
            this.btnInfo.UseVisualStyleBackColor = false;
            this.btnInfo.Click += new System.EventHandler(this.btnInfo_Click);
            // 
            // lblAshrait
            // 
            this.lblAshrait.AutoSize = true;
            this.lblAshrait.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.lblAshrait.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblAshrait.Location = new System.Drawing.Point(255, 17);
            this.lblAshrait.Name = "lblAshrait";
            this.lblAshrait.Size = new System.Drawing.Size(105, 16);
            this.lblAshrait.TabIndex = 28;
            this.lblAshrait.Text = "אשראית ראשית";
            this.lblAshrait.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // EMV_InputForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(812, 573);
            this.ControlBox = false;
            this.Controls.Add(this.btnInfo);
            this.Controls.Add(this.btnCheckPinPadDevice);
            this.Controls.Add(this.grpBox_Telephonit);
            this.Controls.Add(this.grpBox_NumberUid);
            this.Controls.Add(this.grpBox_TelAuth);
            this.Controls.Add(this.grpBox_PrintResult);
            this.Controls.Add(this.btnStatView);
            this.Controls.Add(this.btnDownloadPinPad);
            this.Controls.Add(this.grpBox_Payments);
            this.Controls.Add(this.btnStartBatch);
            this.Controls.Add(this.btnInit);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.grpBox_OperationData);
            this.Controls.Add(this.cmbDeviceType);
            this.Controls.Add(this.lblDeviceType);
            this.Controls.Add(this.cmbSerialCommPort);
            this.Controls.Add(this.lblSerialCommPort);
            this.Controls.Add(this.cmbTranCategory);
            this.Controls.Add(this.lblTranCategory);
            this.Controls.Add(this.txtTerminal);
            this.Controls.Add(this.lblTerminal);
            this.Controls.Add(this.txtRetailerNum);
            this.Controls.Add(this.lblRetailerNum);
            this.Controls.Add(this.grpBox_CommonData);
            this.Controls.Add(this.grpBox_Query);
            this.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "EMV_InputForm";
            this.Text = "Ashrait EMV - Transaction data";
            this.grpBox_CommonData.ResumeLayout(false);
            this.grpBox_CommonData.PerformLayout();
            this.grpBox_OperationData.ResumeLayout(false);
            this.grpBox_OperationData.PerformLayout();
            this.grpBox_Query.ResumeLayout(false);
            this.grpBox_Query.PerformLayout();
            this.grpBox_Payments.ResumeLayout(false);
            this.grpBox_Payments.PerformLayout();
            this.grpBox_PrintResult.ResumeLayout(false);
            this.grpBox_PrintResult.PerformLayout();
            this.grpBox_TelAuth.ResumeLayout(false);
            this.grpBox_TelAuth.PerformLayout();
            this.grpBox_NumberUid.ResumeLayout(false);
            this.grpBox_NumberUid.PerformLayout();
            this.grpBox_Telephonit.ResumeLayout(false);
            this.grpBox_Telephonit.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblRetailerNum;
        private System.Windows.Forms.TextBox txtRetailerNum;
        private System.Windows.Forms.Label lblTerminal;
        private System.Windows.Forms.TextBox txtTerminal;
        private System.Windows.Forms.Label lblTranCategory;
        private System.Windows.Forms.ComboBox cmbTranCategory;
        private System.Windows.Forms.Label lblSerialCommPort;
        private System.Windows.Forms.ComboBox cmbSerialCommPort;
        private System.Windows.Forms.Label lblDeviceType;
        private System.Windows.Forms.ComboBox cmbDeviceType;
        private System.Windows.Forms.GroupBox grpBox_CommonData;
        private System.Windows.Forms.GroupBox grpBox_OperationData;
        private System.Windows.Forms.Label lblClientInputPan;
        private System.Windows.Forms.ComboBox cmbCreditTerms;
        private System.Windows.Forms.Label lblCreditTerms;
        private System.Windows.Forms.ComboBox cmbClientInputPan;
        private System.Windows.Forms.Label lblTranType;
        private System.Windows.Forms.ComboBox cmbTranType;
        private System.Windows.Forms.Label lblAmount;
        private System.Windows.Forms.TextBox txtAmount;
        private System.Windows.Forms.Label lblCurrency;
        private System.Windows.Forms.Label lblWarning;
        private System.Windows.Forms.TextBox txtCurrency;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnInit;
        private System.Windows.Forms.Button btnPerformQuery;
        private System.Windows.Forms.CheckBox chkInitialization;
        private System.Windows.Forms.CheckBox chkStartBatchEMV;
        private System.Windows.Forms.RadioButton optBasicOperation;
        private System.Windows.Forms.RadioButton optExtendedOperation;
        private System.Windows.Forms.GroupBox grpBox_Query;
        private System.Windows.Forms.Button btnStartBatch;
        private System.Windows.Forms.Button btnClearAppLogFile;
        private System.Windows.Forms.GroupBox grpBox_Payments;
        private System.Windows.Forms.TextBox txtNotFirstPayment;
        private System.Windows.Forms.Label lblNotFirstPayment;
        private System.Windows.Forms.TextBox txtFirstPayment;
        private System.Windows.Forms.Label lblFirstPayment;
        private System.Windows.Forms.TextBox txtNoPayment;
        private System.Windows.Forms.Label lblNoPayment;
        private System.Windows.Forms.Button btnDownloadPinPad;
        private System.Windows.Forms.Button btnStatView;
        private System.Windows.Forms.TextBox txtVersionABS;
        private System.Windows.Forms.Label lblVersionABS;
        private System.Windows.Forms.GroupBox grpBox_PrintResult;
        private System.Windows.Forms.CheckBox chkPrintReceiptDealer;
        private System.Windows.Forms.CheckBox chkPrintReceiptClient;
        private System.Windows.Forms.GroupBox grpBox_TelAuth;
        private System.Windows.Forms.TextBox txtTelAuthNumber;
        private System.Windows.Forms.Label lblTelAuthNumber;
        private System.Windows.Forms.GroupBox grpBox_NumberUid;
        private System.Windows.Forms.TextBox txtNumberUid;
        private System.Windows.Forms.GroupBox grpBox_Telephonit;
        private System.Windows.Forms.TextBox txtCardNumber;
        private System.Windows.Forms.Label lblCardNum;
        private System.Windows.Forms.TextBox txtYear;
        private System.Windows.Forms.TextBox txtMonth;
        private System.Windows.Forms.Label lblExpired;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox txtCVV2;
        private System.Windows.Forms.Label lblCVV2;
        private System.Windows.Forms.TextBox txtID;
        private System.Windows.Forms.Label lblCustID;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.Button btnSearchUID;
        private System.Windows.Forms.Button btnCheckPinPadDevice;
        private System.Windows.Forms.CheckBox chkPinpadCheck;
        private System.Windows.Forms.Label lblVersion;
        private System.Windows.Forms.CheckBox chkEditSum;
        private System.Windows.Forms.Button btnInfo;
        private System.Windows.Forms.Label lblSnif;
        private System.Windows.Forms.TextBox txtSnif;
        private System.Windows.Forms.Label lblAshrait;
    }
}