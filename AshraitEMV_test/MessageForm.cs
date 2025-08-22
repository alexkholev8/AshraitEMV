using System;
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
    public partial class MessageForm : Form
    {
        public static string Message { get; set; }

        public MessageForm()
        {
            InitializeComponent();
            txtMessage.Text = Message;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            // added on 13/07/2021 : ////////////
            MessageBox.Show("יציאה מהתוכנה אשראית", CheckDLL.APPLICATION_NAME + " - Branch " + InputData.CompanyCode, MessageBoxButtons.OK, MessageBoxIcon.Information,
                MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
            // end added on 13/07/2021 //////////
            this.Close();
        }
    }
}
