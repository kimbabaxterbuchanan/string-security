using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace StringSecurity
{
    public partial class StringSecurity : Form
    {
        private string encryptionKey = "AnyStringText";
        public StringSecurity()
        {
            InitializeComponent();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btndecrypt_Click(object sender, EventArgs e)
        {
            try
            {
                var _cnn = SecurityUtil.Decrypt(txtBxWorkingString.Text, encryptionKey);
                txtBxResults.Text = _cnn;
            }
            catch (Exception ex)
            {
                txtBxResults.Text = "ERROR";
            }
        }

        private void btnEncrypt_Click(object sender, EventArgs e)
        {
            try
            {
                var etext = SecurityUtil.Encrypt(txtBxWorkingString.Text, encryptionKey);
                txtBxResults.Text = etext;
            }
            catch (Exception ex)
            {
                txtBxResults.Text = "ERROR";
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtBxResults.Text = "";
            txtBxWorkingString.Text = "";
        }

        private void btnCopyToClipBoard_Click(object sender, EventArgs e)
        {
            Clipboard.SetText(txtBxResults.Text);
        }

        private void btnDecrypeSQS_Click(object sender, EventArgs e)
        {
            try
            {
                var decodestr = SecurityUtil.DecryptStringAes(txtBxWorkingString.Text);
                txtBxResults.Text = decodestr;
            }
            catch (Exception ex)
            {
                txtBxResults.Text = "ERROR";
            }
        }
    }
}
