namespace AshraitEMV_test
{
    partial class EMV_DealFinder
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
            this.ashraitDataGridView = new System.Windows.Forms.DataGridView();
            this.toDateTimePicker = new System.Windows.Forms.DateTimePicker();
            this.fromDateTimePicker = new System.Windows.Forms.DateTimePicker();
            this.btnCancel = new System.Windows.Forms.Button();
            this.cmbCompanies = new System.Windows.Forms.ComboBox();
            this.cmbTerminals = new System.Windows.Forms.ComboBox();
            this.txt4LastPanDigits = new System.Windows.Forms.TextBox();
            this.cmbClientInputPan = new System.Windows.Forms.ComboBox();
            this.btnOK = new System.Windows.Forms.Button();
            this.txtSum = new System.Windows.Forms.TextBox();
            this.lblFromDate = new System.Windows.Forms.Label();
            this.lblToDate = new System.Windows.Forms.Label();
            this.lblCardName = new System.Windows.Forms.Label();
            this.lblTerminalName = new System.Windows.Forms.Label();
            this.lblCardNo = new System.Windows.Forms.Label();
            this.lbl4LastDigits = new System.Windows.Forms.Label();
            this.lblSum = new System.Windows.Forms.Label();
            this.btnShowAll = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.ashraitDataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // ashraitDataGridView
            // 
            this.ashraitDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.ashraitDataGridView.Location = new System.Drawing.Point(3, 3);
            this.ashraitDataGridView.Name = "ashraitDataGridView";
            this.ashraitDataGridView.Size = new System.Drawing.Size(960, 280);
            this.ashraitDataGridView.TabIndex = 0;
            this.ashraitDataGridView.ColumnHeaderMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.ashraitDataGridView_ColumnHeaderMouseClick);
            this.ashraitDataGridView.SelectionChanged += new System.EventHandler(this.ashraitDataGridView_SelectionChanged);
            // 
            // toDateTimePicker
            // 
            this.toDateTimePicker.CalendarFont = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.toDateTimePicker.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.toDateTimePicker.Location = new System.Drawing.Point(6, 312);
            this.toDateTimePicker.Name = "toDateTimePicker";
            this.toDateTimePicker.Size = new System.Drawing.Size(200, 25);
            this.toDateTimePicker.TabIndex = 1;
            this.toDateTimePicker.CloseUp += new System.EventHandler(this.toDateTimePicker_CloseUp);
            this.toDateTimePicker.ValueChanged += new System.EventHandler(this.toDateTimePicker_ValueChanged);
            // 
            // fromDateTimePicker
            // 
            this.fromDateTimePicker.CalendarFont = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.fromDateTimePicker.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.fromDateTimePicker.Location = new System.Drawing.Point(234, 312);
            this.fromDateTimePicker.Name = "fromDateTimePicker";
            this.fromDateTimePicker.Size = new System.Drawing.Size(200, 25);
            this.fromDateTimePicker.TabIndex = 2;
            this.fromDateTimePicker.CloseUp += new System.EventHandler(this.fromDateTimePicker_CloseUp);
            this.fromDateTimePicker.ValueChanged += new System.EventHandler(this.fromDateTimePicker_ValueChanged);
            // 
            // btnCancel
            // 
            this.btnCancel.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.btnCancel.Location = new System.Drawing.Point(6, 360);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(140, 32);
            this.btnCancel.TabIndex = 3;
            this.btnCancel.Text = "יציאה ללא בחירה";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // cmbCompanies
            // 
            this.cmbCompanies.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCompanies.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.cmbCompanies.FormattingEnabled = true;
            this.cmbCompanies.Location = new System.Drawing.Point(630, 312);
            this.cmbCompanies.Name = "cmbCompanies";
            this.cmbCompanies.Size = new System.Drawing.Size(150, 25);
            this.cmbCompanies.TabIndex = 6;
            this.cmbCompanies.SelectedIndexChanged += new System.EventHandler(this.cmbCompanies_SelectedIndexChanged);
            // 
            // cmbTerminals
            // 
            this.cmbTerminals.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTerminals.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.cmbTerminals.FormattingEnabled = true;
            this.cmbTerminals.Location = new System.Drawing.Point(462, 312);
            this.cmbTerminals.Name = "cmbTerminals";
            this.cmbTerminals.Size = new System.Drawing.Size(150, 25);
            this.cmbTerminals.TabIndex = 7;
            this.cmbTerminals.SelectedIndexChanged += new System.EventHandler(this.cmbTerminals_SelectedIndexChanged);
            // 
            // txt4LastPanDigits
            // 
            this.txt4LastPanDigits.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.txt4LastPanDigits.Location = new System.Drawing.Point(224, 352);
            this.txt4LastPanDigits.MaxLength = 4;
            this.txt4LastPanDigits.Name = "txt4LastPanDigits";
            this.txt4LastPanDigits.Size = new System.Drawing.Size(52, 24);
            this.txt4LastPanDigits.TabIndex = 8;
            this.txt4LastPanDigits.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txt4LastPanDigits.TextChanged += new System.EventHandler(this.txt4LastPanDigits_TextChanged);
            // 
            // cmbClientInputPan
            // 
            this.cmbClientInputPan.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.cmbClientInputPan.FormattingEnabled = true;
            this.cmbClientInputPan.Location = new System.Drawing.Point(798, 312);
            this.cmbClientInputPan.MaxLength = 19;
            this.cmbClientInputPan.Name = "cmbClientInputPan";
            this.cmbClientInputPan.Size = new System.Drawing.Size(160, 25);
            this.cmbClientInputPan.TabIndex = 9;
            this.cmbClientInputPan.SelectedIndexChanged += new System.EventHandler(this.cmbClientInputPan_SelectedIndexChanged);
            // 
            // btnOK
            // 
            this.btnOK.BackColor = System.Drawing.Color.LightGreen;
            this.btnOK.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.btnOK.Location = new System.Drawing.Point(6, 415);
            this.btnOK.Name = "btnOK";
            this.btnOK.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btnOK.Size = new System.Drawing.Size(140, 32);
            this.btnOK.TabIndex = 10;
            this.btnOK.Text = "יציאה עם UID נבחר";
            this.btnOK.UseVisualStyleBackColor = false;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // txtSum
            // 
            this.txtSum.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.txtSum.Location = new System.Drawing.Point(224, 388);
            this.txtSum.MaxLength = 12;
            this.txtSum.Name = "txtSum";
            this.txtSum.Size = new System.Drawing.Size(142, 25);
            this.txtSum.TabIndex = 11;
            this.txtSum.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtSum_KeyDown);
            // 
            // lblFromDate
            // 
            this.lblFromDate.AutoSize = true;
            this.lblFromDate.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.lblFromDate.Location = new System.Drawing.Point(375, 291);
            this.lblFromDate.Name = "lblFromDate";
            this.lblFromDate.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblFromDate.Size = new System.Drawing.Size(56, 18);
            this.lblFromDate.TabIndex = 12;
            this.lblFromDate.Text = "מתאריך";
            this.lblFromDate.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblToDate
            // 
            this.lblToDate.AutoSize = true;
            this.lblToDate.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.lblToDate.Location = new System.Drawing.Point(138, 291);
            this.lblToDate.Name = "lblToDate";
            this.lblToDate.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblToDate.Size = new System.Drawing.Size(66, 18);
            this.lblToDate.TabIndex = 13;
            this.lblToDate.Text = "עד תאריך";
            this.lblToDate.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblCardName
            // 
            this.lblCardName.AutoSize = true;
            this.lblCardName.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.lblCardName.Location = new System.Drawing.Point(708, 291);
            this.lblCardName.Name = "lblCardName";
            this.lblCardName.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblCardName.Size = new System.Drawing.Size(69, 18);
            this.lblCardName.TabIndex = 14;
            this.lblCardName.Text = "שם כרטיס";
            this.lblCardName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTerminalName
            // 
            this.lblTerminalName.AutoSize = true;
            this.lblTerminalName.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.lblTerminalName.Location = new System.Drawing.Point(545, 291);
            this.lblTerminalName.Name = "lblTerminalName";
            this.lblTerminalName.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblTerminalName.Size = new System.Drawing.Size(64, 18);
            this.lblTerminalName.TabIndex = 15;
            this.lblTerminalName.Text = "שם מסוף";
            // 
            // lblCardNo
            // 
            this.lblCardNo.AutoSize = true;
            this.lblCardNo.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.lblCardNo.Location = new System.Drawing.Point(871, 291);
            this.lblCardNo.Name = "lblCardNo";
            this.lblCardNo.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblCardNo.Size = new System.Drawing.Size(84, 18);
            this.lblCardNo.TabIndex = 16;
            this.lblCardNo.Text = "מספר כרטיס";
            // 
            // lbl4LastDigits
            // 
            this.lbl4LastDigits.AutoSize = true;
            this.lbl4LastDigits.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.lbl4LastDigits.Location = new System.Drawing.Point(279, 355);
            this.lbl4LastDigits.Name = "lbl4LastDigits";
            this.lbl4LastDigits.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lbl4LastDigits.Size = new System.Drawing.Size(179, 18);
            this.lbl4LastDigits.TabIndex = 17;
            this.lbl4LastDigits.Text = "4 ספרות אחרונות של כרטיס:";
            this.lbl4LastDigits.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblSum
            // 
            this.lblSum.AutoSize = true;
            this.lblSum.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.lblSum.Location = new System.Drawing.Point(367, 391);
            this.lblSum.Name = "lblSum";
            this.lblSum.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblSum.Size = new System.Drawing.Size(91, 18);
            this.lblSum.TabIndex = 18;
            this.lblSum.Text = "סכום העסקה:";
            this.lblSum.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnShowAll
            // 
            this.btnShowAll.BackColor = System.Drawing.Color.Yellow;
            this.btnShowAll.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.btnShowAll.Location = new System.Drawing.Point(224, 425);
            this.btnShowAll.Name = "btnShowAll";
            this.btnShowAll.Size = new System.Drawing.Size(118, 28);
            this.btnShowAll.TabIndex = 19;
            this.btnShowAll.Text = "הצג כל הרשימות";
            this.btnShowAll.UseVisualStyleBackColor = false;
            this.btnShowAll.Click += new System.EventHandler(this.btnShowAll_Click);
            // 
            // EMV_DealFinder
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(964, 461);
            this.ControlBox = false;
            this.Controls.Add(this.btnShowAll);
            this.Controls.Add(this.lblSum);
            this.Controls.Add(this.lbl4LastDigits);
            this.Controls.Add(this.lblCardNo);
            this.Controls.Add(this.lblTerminalName);
            this.Controls.Add(this.lblCardName);
            this.Controls.Add(this.lblToDate);
            this.Controls.Add(this.lblFromDate);
            this.Controls.Add(this.txtSum);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.cmbClientInputPan);
            this.Controls.Add(this.txt4LastPanDigits);
            this.Controls.Add(this.cmbTerminals);
            this.Controls.Add(this.cmbCompanies);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.fromDateTimePicker);
            this.Controls.Add(this.toDateTimePicker);
            this.Controls.Add(this.ashraitDataGridView);
            this.Name = "EMV_DealFinder";
            this.Text = "רשימת עסקאות";
            this.Load += new System.EventHandler(this.EMV_DealFinder_Load);
            ((System.ComponentModel.ISupportInitialize)(this.ashraitDataGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView ashraitDataGridView;
        private System.Windows.Forms.DateTimePicker toDateTimePicker;
        private System.Windows.Forms.DateTimePicker fromDateTimePicker;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.ComboBox cmbCompanies;
        private System.Windows.Forms.ComboBox cmbTerminals;
        private System.Windows.Forms.TextBox txt4LastPanDigits;
        private System.Windows.Forms.ComboBox cmbClientInputPan;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.TextBox txtSum;
        private System.Windows.Forms.Label lblFromDate;
        private System.Windows.Forms.Label lblToDate;
        private System.Windows.Forms.Label lblCardName;
        private System.Windows.Forms.Label lblTerminalName;
        private System.Windows.Forms.Label lblCardNo;
        private System.Windows.Forms.Label lbl4LastDigits;
        private System.Windows.Forms.Label lblSum;
        private System.Windows.Forms.Button btnShowAll;
    }
}