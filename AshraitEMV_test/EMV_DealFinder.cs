using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AshraitEMV_test
{
    public partial class EMV_DealFinder : Form
    {
        private DateTime FromDate { get; set; }
        private DateTime ToDate { get; set; }
        private string CardName { get; set; }
        private string Terminal { get; set; }
        private string CardNumber { get; set; }
        private string Last4Digits { get; set; }
        private string Sum { get; set; }
        private string Uid { get; set; }

        private DataSet InitDataSet { get; set; }   // added on 26/02/2018

        enum ColumnSet : int
        {
            TerminalName, CompanyName, TransDate, AccountNo, LastFourNum, TransSum, Uid 
        }

        public EMV_DealFinder()
        {
            InitializeComponent();
            OnInitControlsData();
        }

        private void EMV_DealFinder_Load(object sender, EventArgs e)
        {
            //DataSet compSet = null;
            List<string> companyList = null;
            List<string> terminalList = null;
            List<string> accountList = null;

            DataSet ds = DataLayer.GetAshraitDataSet(ref companyList, ref terminalList, ref accountList);
            InitDataSet = ds;   // added on 26/02/2018
            ashraitDataGridView.DataSource = ds;    // DataLayer.GetAshraitDataSet();
            ashraitDataGridView.DataMember = "t_ck";
            SetColStyle();
            SetRowStyle();
            ashraitDataGridView.Show();
            //foreach (DataRow _dr in compSet.Tables[0].Rows)
            //{
            //    string item = _dr.ItemArray[0].ToString();
            //    cmbCompanies.Items.Add(item);
            //}

            if (companyList != null && companyList.Count > 0)
                cmbCompanies.DataSource = companyList;
            if (terminalList != null && terminalList.Count > 0)
                cmbTerminals.DataSource = terminalList;
            if (accountList != null && accountList.Count > 0)
                cmbClientInputPan.DataSource = accountList;

            cmbCompanies.DisplayMember = "company";
            cmbTerminals.DisplayMember = "terminal";
            cmbClientInputPan.DisplayMember = "[client pan]";
        }

        private void SetColStyle()
        {
            int nCols = ashraitDataGridView.Columns.Count;
            ashraitDataGridView.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            ashraitDataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            ashraitDataGridView.ColumnHeadersHeight = 60;
            ashraitDataGridView.DefaultCellStyle.Font = new Font("Arial", 10);
            ashraitDataGridView.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 10, FontStyle.Bold);
            ashraitDataGridView.EnableHeadersVisualStyles = false;
            ashraitDataGridView.ColumnHeadersDefaultCellStyle.BackColor = Color.LightGray;

            if (nCols > 0)
            {
                for (int index = 0; index < nCols; index++)
                {
                    ashraitDataGridView.Columns[index].ReadOnly = true;
                    switch (index)
                    {
                        case (int)ColumnSet.TerminalName:   // 0:
                        case (int)ColumnSet.CompanyName:    // 1:
                            ashraitDataGridView.Columns[index].Width = 125;
                            break;
                        case (int)ColumnSet.AccountNo:      // 3:
                            ashraitDataGridView.Columns[index].Width = 165;
                            break;
                        case (int)ColumnSet.TransDate:      // 2:
                        case (int)ColumnSet.LastFourNum:    // 4:
                            ashraitDataGridView.Columns[index].Width = 90;
                            break;
                        case (int)ColumnSet.TransSum:       // 5:
                            ashraitDataGridView.Columns[index].Width = 100;
                            break;
                        case (int)ColumnSet.Uid:            // 6:
                            ashraitDataGridView.Columns[index].Width = 200;
                            ashraitDataGridView.Columns[index].ReadOnly = false;
                            break;
                    }
                }
                ashraitDataGridView.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
        }

        private void SetRowStyle()
        {
            int nRows = ashraitDataGridView.Rows.Count;
            ashraitDataGridView.RowsDefaultCellStyle.BackColor = Color.White;
            DataGridViewCellStyle style = new DataGridViewCellStyle();
            //style.BackColor = Color.Yellow;
            style.ForeColor = Color.Red;
            

            if (nRows > 0)
            {
                for (int index = 0; index < nRows; index++)
                {
                    ashraitDataGridView.Rows[index].DefaultCellStyle.BackColor = (index % 2 != 0) ? Color.Turquoise : Color.White;
                    DataGridViewRow row = ashraitDataGridView.Rows[index];
                    row.Cells[(int) ColumnSet.Uid].Style = style;
                }
            }
        }

        private void OnInitControlsData()
        {
            FromDate    = DateTime.Now;
            ToDate      = DateTime.Now;
            CardName    = InputData.SELECTION_HEADER;   // "";
            Terminal    = InputData.SELECTION_HEADER;   // "";
            CardNumber  = InputData.SELECTION_HEADER;   // "";
            Last4Digits = "";
            Sum         = "";
            Uid         = "";
        }

        private void GetFilteredDataGridData()
        {
            DataSet ds = DataLayer.GetFilteredDataGridData(FromDate, ToDate, Terminal, CardName, CardNumber, Last4Digits, Sum);
            ashraitDataGridView.DataSource = ds;
            ashraitDataGridView.DataMember = "t_ck";
            SetColStyle();
            SetRowStyle();
          //ashraitDataGridView.Refresh();
        }

        private void ashraitDataGridView_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            SetRowStyle();
        }

        private void fromDateTimePicker_ValueChanged(object sender, EventArgs e)
        {
        }

        private void toDateTimePicker_ValueChanged(object sender, EventArgs e)
        {
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            InputData.OriginalUid = Uid;
            Close();
        }

        private void cmbCompanies_SelectedIndexChanged(object sender, EventArgs e)
        {
            if ((sender as ComboBox).Text != CardName)
            {
                CardName = (sender as ComboBox).Text;
                GetFilteredDataGridData();
            }
        }

        private void cmbTerminals_SelectedIndexChanged(object sender, EventArgs e)
        {
            if ((sender as ComboBox).Text != Terminal)
            {
                Terminal = (sender as ComboBox).Text;
                GetFilteredDataGridData();
            }
        }

        private void cmbClientInputPan_SelectedIndexChanged(object sender, EventArgs e)
        {
            if ((sender as ComboBox).Text != CardNumber)
            {
                CardNumber = (sender as ComboBox).Text;
                GetFilteredDataGridData();
            }
        }

        private void txt4LastPanDigits_TextChanged(object sender, EventArgs e)
        {
            if ((sender as TextBox).Text != null && ((sender as TextBox).Text.Length == 4 || (sender as TextBox).Text.Length == 0) && (sender as TextBox).Text != Last4Digits)
            {
                Last4Digits = (sender as TextBox).Text;
                GetFilteredDataGridData();
            }
        }

        private void txtSum_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if ((sender as TextBox).Text != null && (sender as TextBox).Text != Sum)
                {
                    Sum = (sender as TextBox).Text;
                    GetFilteredDataGridData();
                }
            }
        }

        private void fromDateTimePicker_CloseUp(object sender, EventArgs e)
        {
            if ((sender as DateTimePicker).Value > toDateTimePicker.Value)
            {
                MessageBox.Show("'ערך 'מתאריך' גדול מערך 'עד תאריך", this.Text + " - שגיאה", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            FromDate = (sender as DateTimePicker).Value;
            GetFilteredDataGridData();
        }

        private void toDateTimePicker_CloseUp(object sender, EventArgs e)
        {
            if ((sender as DateTimePicker).Value < fromDateTimePicker.Value)
            {
                MessageBox.Show("'ערך 'עד תאריך' פחות מערך 'מתאריך", this.Text + " - שגיאה", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            ToDate = (sender as DateTimePicker).Value;
            GetFilteredDataGridData();
        }

        private void ashraitDataGridView_SelectionChanged(object sender, EventArgs e)
        {
            DataGridViewCell currentCell = (sender as DataGridView).CurrentCell;
            if (currentCell != null)
            {
                int currentRow = currentCell.RowIndex;
                int currentCol = currentCell.ColumnIndex;
                if (currentCol != (int)ColumnSet.Uid)
                {
                    currentCol = (int)ColumnSet.Uid;
                }
                Uid = ashraitDataGridView.Rows[currentRow].Cells[currentCol].Value.ToString();
            }
            
        }

        private void btnShowAll_Click(object sender, EventArgs e)
        {
            ashraitDataGridView.DataSource = InitDataSet;
            ashraitDataGridView.DataMember = "t_ck";
            SetColStyle();
            SetRowStyle();
            //ashraitDataGridView.Refresh();
            ashraitDataGridView.Show();
        }
    }
}
