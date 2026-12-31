using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CurrencyConverter
{
    public partial class frmMain : Form
    {
        private bool isCollapsed = false;
        public frmMain()
        {
            InitializeComponent();
        }

        private void btnHome_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            frmRates rates = new frmRates();
            rates.Owner = this;
            rates.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            frmConvert convert = new frmConvert();
            convert.Owner = this;
            convert.Show();
            this.Hide();

        }

        private void button3_Click(object sender, EventArgs e)
        {
            frmFavorites favorites = new frmFavorites();
            favorites.Owner = this;
            favorites.Show();
            this.Hide();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            frmHistoricalAnalysis analysis = new frmHistoricalAnalysis();
            analysis.Owner = this;
            analysis.Show();
            this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (this.Owner != null)
            {
                this.Owner.Show();
                this.Close();
            }

        }

        private void frmMain_Load(object sender, EventArgs e)
        {

        }

        private void button6_Click_1(object sender, EventArgs e)
        {
            if (isCollapsed == false)
            {
                pnlMenu.Width = 55;
                isCollapsed = true;
            }
            else
            {
                pnlMenu.Width = 220;
                isCollapsed = false;
            }
        }

        private void btnToggleMenu_Click(object sender, EventArgs e)
        {
            if (isCollapsed == false)
            {
                pnlMenu.Width = 55;
                isCollapsed = true;
            }
            else
            {
                pnlMenu.Width = 220;
                isCollapsed = false;
            }
        }
    }
}
