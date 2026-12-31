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
    public partial class frmFavorites : Form
    {
        public static List<Tuple<string, string>> FavoritePairs =
        new List<Tuple<string, string>>();
        public frmFavorites()
        {
            InitializeComponent();
            LoadFavorites();
        }
        private void LoadFavorites()
        {
            dgvFavorites.Rows.Clear();

            foreach (var favorite in FavoritePairs)
            {
                dgvFavorites.Rows.Add(
                    favorite.Item1,
                    favorite.Item2
                );
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            if (dgvFavorites.SelectedRows.Count == 0)
            {
                MessageBox.Show("الرجاء تحديد زوج العملات من الجدول");
                return;
            }

            int index = dgvFavorites.SelectedRows[0].Index;

            string fromCurrency = FavoritePairs[index].Item1;
            string toCurrency = FavoritePairs[index].Item2;

            frmConvert convert = new frmConvert();
            convert.Owner = this.Owner;

            convert.SetCurrencyPair(fromCurrency, toCurrency);

            convert.Show();
            this.Close();
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            if (this.Owner != null)
            {
                this.Owner.Show();
                this.Close();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            frmConvert convert = new frmConvert();
            convert.Owner = this.Owner;
            convert.Show();
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            frmRates rates = new frmRates();
            rates.Owner = this.Owner;
            rates.Show();
            this.Close();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            frmHistoricalAnalysis analysis = new frmHistoricalAnalysis();
            analysis.Owner = this.Owner;
            analysis.Show();
            this.Close();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            FavoritePairs.Clear();
            if (this.Owner != null && this.Owner.Owner != null)
            {
                Form login = this.Owner.Owner;
                login.Show();
                this.Owner.Close();
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            if (dgvFavorites.SelectedRows.Count == 0)
            {
                MessageBox.Show("الرجاء تحديد زوج العملات المراد حذفه");
                return;
            }

            int index = dgvFavorites.SelectedRows[0].Index;

            FavoritePairs.RemoveAt(index);

            LoadFavorites();

            MessageBox.Show("تم حذف زوج العملات من المفضلة");
        }
        

        private void dgvFavorites_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            int index = e.RowIndex;

            if (index >= FavoritePairs.Count)
                return;

            string fromCurrency = FavoritePairs[index].Item1;
            string toCurrency = FavoritePairs[index].Item2;

            frmConvert convert = new frmConvert();
            convert.Owner = this.Owner;

            convert.SetCurrencyPair(fromCurrency, toCurrency);

            convert.Show();
            this.Close();

        }
    }
}
