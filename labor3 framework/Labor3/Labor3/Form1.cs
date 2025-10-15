using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Labor3
{
    public partial class Form1 : Form
    {
        private const string BLOCKED_WORDS_STRING = "facebook,youtube,porn,gambling,torrent";
        private bool IsUrlbloced(string url)
        {
        string lowerUrl = url.ToLower();
            string[] blockedWords = BLOCKED_WORDS_STRING.Split(',');
            foreach (string word in blockedWords)
            {
                if (lowerUrl.Contains(word))
                {
                    return true;
                }
            }
            return false;
        }
        string url;
        public Form1()
        {
            InitializeComponent();
            url = toolStripTextBox1.Text;

        }


        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            webBrowser1.GoForward();
        }

        private void toolStripButton4_Click(object sender, EventArgs e)
        {
            url = toolStripTextBox1.Text;
            if (IsUrlbloced(url))
            {
                MessageBox.Show("Access to this site is blocked.", "Blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            webBrowser1.Navigate(url);
        }

        private void back_Click(object sender, EventArgs e)
        {
            webBrowser1.GoBack();
        }

        private void home_Click(object sender, EventArgs e)
        {
            webBrowser1.GoHome();
        }

        private void toolStripTextBox1_Click(object sender, EventArgs e)
        {

        }

        private void toolStripTextBox1_Enter(object sender, EventArgs e)
        {

        }
        private void toolStripTextBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                url = toolStripTextBox1.Text;
                if (IsUrlbloced(url))
                {
                    MessageBox.Show("Access to this site is blocked.", "Blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                webBrowser1.Navigate(url);
            }

        }

        private void toolStripTextBox2_Click(object sender, EventArgs e)
        {

        }
        private void webBrowser1_DocumentCompleted(object sender, WebBrowserDocumentCompletedEventArgs e)
        {
            if (e.Url.Equals(webBrowser1.Url))
            {
                toolStripTextBox2.Text = webBrowser1.Url.AbsoluteUri;
            }
        }
    }
}



