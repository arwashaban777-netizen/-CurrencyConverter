using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Globalization;
using System.Web.Script.Serialization;

namespace CurrencyConverter
{
    public partial class frmConvert : Form



    {
        private Dictionary<string, decimal> exchangeRates = new Dictionary<string, decimal>();
        private CurrencyConverterBase converter = new StandardCurrencyConverter();
        public frmConvert()
        {
            InitializeComponent();
            txtAmount.KeyPress += txtAmount_KeyPress;
            LoadLatestRates();

            cmbFromCurrency.SelectedIndex = 0;
            cmbToCurrency.SelectedIndex = 1;
        }
        private void LoadLatestRates()
        {
            string folderPath = Path.Combine(Application.StartupPath, "Data");

            string[] files = Directory.GetFiles(folderPath, "*.json");

            string latestFile = "";
            DateTime latestDate = DateTime.MinValue;

            foreach (string file in files)
            {
                string fileName = Path.GetFileNameWithoutExtension(file);
                DateTime fileDate;

                if (DateTime.TryParseExact(fileName, "yyyy-MM-dd",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out fileDate))
                {
                    if (fileDate > latestDate)
                    {
                        latestDate = fileDate;
                        latestFile = file;
                    }
                }
            }

            if (latestFile == "")
            {
                MessageBox.Show("لم يتم العثور على ملف أسعار.");
                return;
            }

            try
            {
                string json = File.ReadAllText(latestFile);

                JavaScriptSerializer serializer = new JavaScriptSerializer();

                Dictionary<string, object> data =
                    serializer.Deserialize<Dictionary<string, object>>(json);

                Dictionary<string, object> rates =
                    (Dictionary<string, object>)data["rates"];

                exchangeRates.Clear();

                foreach (var rate in rates)
                {
                    exchangeRates[rate.Key] =
                    Convert.ToDecimal(rate.Value, CultureInfo.InvariantCulture);
                }

                lblRateDate.Text = latestDate.ToString("yyyy-MM-dd");
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء قراءة الأسعار: " + ex.Message);
            }
        }
        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void txtResult_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            if (this.Owner != null)
            {
                this.Owner.Show();
                this.Close();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            frmRates rates = new frmRates();
            rates.Owner = this.Owner;
            rates.Show();
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            frmFavorites favorites = new frmFavorites();
            favorites.Owner = this.Owner;
            favorites.Show();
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
            if (this.Owner != null && this.Owner.Owner != null)
            {
                Form login = this.Owner.Owner;
                login.Show();
                this.Owner.Close();
                this.Close();
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnSwapCurrency_Click(object sender, EventArgs e)
        {
            int fromIndex = cmbFromCurrency.SelectedIndex;

            cmbFromCurrency.SelectedIndex = cmbToCurrency.SelectedIndex;

            cmbToCurrency.SelectedIndex = fromIndex;
        }

        private void btnAddFavorite_Click(object sender, EventArgs e)
        {
            if (cmbFromCurrency.SelectedItem == null ||
             cmbToCurrency.SelectedItem == null)
            {
                MessageBox.Show("الرجاء اختيار العملات");
                return;
            }

            string fromCurrency = cmbFromCurrency.SelectedItem.ToString();
            string toCurrency = cmbToCurrency.SelectedItem.ToString();

            foreach (var favorite in frmFavorites.FavoritePairs)
            {
                if (favorite.Item1 == fromCurrency &&
                    favorite.Item2 == toCurrency)
                {
                    MessageBox.Show("هذا الزوج موجود في المفضلة مسبقاً");
                    return;
                }
            }

            frmFavorites.FavoritePairs.Add(
                new Tuple<string, string>(fromCurrency, toCurrency)
            );

            MessageBox.Show("تمت إضافة زوج العملات إلى المفضلة");
        }

        private void btnConvert_Click(object sender, EventArgs e)
        {
            decimal amount;

            if (!decimal.TryParse(txtAmount.Text, out amount))
            {
                MessageBox.Show("الرجاء إدخال مبلغ صحيح");
                return;
            }

            if (amount <= 0)
            {
                MessageBox.Show("الرجاء إدخال مبلغ أكبر من صفر");
                return;
            }

            if (cmbFromCurrency.SelectedItem == null ||
                cmbToCurrency.SelectedItem == null)
            {
                MessageBox.Show("الرجاء اختيار العملات");
                return;
            }

            string fromCurrency = cmbFromCurrency.SelectedItem.ToString();
            string toCurrency = cmbToCurrency.SelectedItem.ToString();

            if (!exchangeRates.ContainsKey(fromCurrency) ||
                !exchangeRates.ContainsKey(toCurrency))
            {
                MessageBox.Show("أسعار العملات غير متوفرة");
                return;
            }

            decimal result = converter.Convert( amount, exchangeRates[fromCurrency], exchangeRates[toCurrency]);

            txtResult.Text = result.ToString("F4") + " " + toCurrency;

            decimal rate = exchangeRates[toCurrency] /
               exchangeRates[fromCurrency];

            lblRate.Text = "1 " + fromCurrency + " = " +
                           rate.ToString("F6") + " " + toCurrency;

        }
        private void UpdateConversionPreview()
        {
            decimal amount;

            if (!decimal.TryParse(txtAmount.Text, out amount) ||
            amount <= 0 ||
                
                cmbFromCurrency.SelectedItem == null ||
                cmbToCurrency.SelectedItem == null)
            {
                txtResult.Clear();
                lblRate.Text = "";
                return;
            }

            string fromCurrency = cmbFromCurrency.SelectedItem.ToString();
            string toCurrency = cmbToCurrency.SelectedItem.ToString();

            if (!exchangeRates.ContainsKey(fromCurrency) ||
                !exchangeRates.ContainsKey(toCurrency))
            {
                txtResult.Clear();
                lblRate.Text = "";
                return;
            }

            decimal rate = exchangeRates[toCurrency] /
               exchangeRates[fromCurrency];

            decimal result = converter.Convert(
    amount,
    exchangeRates[fromCurrency],
    exchangeRates[toCurrency]
);

            txtResult.Text = result.ToString("F4") + " " + toCurrency;

            lblRate.Text = "1 " + fromCurrency + " = " +
                           rate.ToString("F6") + " " + toCurrency;
        }
        public void SetCurrencyPair(string fromCurrency, string toCurrency)
        {
            cmbFromCurrency.SelectedItem = fromCurrency;
            cmbToCurrency.SelectedItem = toCurrency;
            if (exchangeRates.ContainsKey(fromCurrency) &&
                exchangeRates.ContainsKey(toCurrency))
            {
                decimal rate = exchangeRates[toCurrency] /
               exchangeRates[fromCurrency];

                lblRate.Text = "1 " + fromCurrency + " = " +
                               rate.ToString("F6") + " " + toCurrency;
            }
        }

        private void txtAmount_TextChanged(object sender, EventArgs e)
        {
            UpdateConversionPreview();
        }

        private void cmbFromCurrency_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateConversionPreview();
        }

        private void cmbToCurrency_DrawItem(object sender, DrawItemEventArgs e)
        {
            

            e.DrawBackground();

            if (e.Index < 0)
                return;

            string currency = cmbToCurrency.Items[e.Index].ToString();

            using (SolidBrush brush = new SolidBrush(e.ForeColor))
            using (StringFormat format = new StringFormat())
            {
                format.Alignment = StringAlignment.Far;
                format.LineAlignment = StringAlignment.Center;

                e.Graphics.DrawString(
                    currency,
                    e.Font,
                    brush,
                    new RectangleF(e.Bounds.X, e.Bounds.Y,
                    e.Bounds.Width - 8, e.Bounds.Height),
                    format);
            }

            e.DrawFocusRectangle();
        }

        private void cmbFromCurrency_DrawItem(object sender, DrawItemEventArgs e)
        {
            e.DrawBackground();

            if (e.Index < 0)
                return;

            string currency = cmbFromCurrency.Items[e.Index].ToString();

            using (SolidBrush brush = new SolidBrush(e.ForeColor))
            using (StringFormat format = new StringFormat())
            {
                format.Alignment = StringAlignment.Far;
                format.LineAlignment = StringAlignment.Center;

                e.Graphics.DrawString(
                    currency,
                    e.Font,
                    brush,
                    new RectangleF(e.Bounds.X, e.Bounds.Y,
                    e.Bounds.Width - 8, e.Bounds.Height),
                    format);
            }

            e.DrawFocusRectangle();
        }
        private void cmbToCurrency_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateConversionPreview();
        }
        private void frmConvert_Load(object sender, EventArgs e)
        {
            txtAmount.RightToLeft = RightToLeft.No;
            txtAmount.TextAlign = HorizontalAlignment.Right;
            txtResult.RightToLeft = RightToLeft.No;
            txtResult.TextAlign = HorizontalAlignment.Right;
        }

        private void txtAmount_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) &&
                !char.IsDigit(e.KeyChar) &&
                e.KeyChar != '.' &&
                e.KeyChar != ',')
            {
                e.Handled = true;
            }

            if ((e.KeyChar == '.' || e.KeyChar == ',') &&
                (txtAmount.Text.Contains(".") || txtAmount.Text.Contains(",")))
            {
                e.Handled = true;
            }
        }
    }




}
