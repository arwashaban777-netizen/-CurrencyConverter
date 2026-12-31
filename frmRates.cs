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
using System.Web.Script.Serialization;
using System.Globalization;

namespace CurrencyConverter
{
    public partial class frmRates : Form
    {
        public frmRates()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void frmRates_Load(object sender, EventArgs e)
        {
            string folderPath = Path.Combine(
                Application.StartupPath, "Data");

            cmbDate.Items.Clear();
            cmbDate.RightToLeft = RightToLeft.No;
           

            if (!Directory.Exists(folderPath))
            {
                MessageBox.Show("مجلد البيانات غير موجود.");
                return;
            }

            string[] files = Directory.GetFiles(folderPath, "*.json");

            List<DateTime> dates = new List<DateTime>();

            foreach (string file in files)
            {
                string fileName = Path.GetFileNameWithoutExtension(file);

                DateTime date;

                if (DateTime.TryParseExact(
                    fileName,
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out date))
                {
                    dates.Add(date);
                }
            }

            dates = dates.OrderBy(d => d).ToList();

            foreach (DateTime date in dates)
            {
                cmbDate.Items.Add(date.ToString( "dd-MM-yyyy", CultureInfo.InvariantCulture));
            }

            if (cmbDate.Items.Count > 0)
            {
                cmbDate.SelectedIndex = cmbDate.Items.Count - 1;
            }
            else
            {
                dataGridView1.Rows.Clear();
                lblCount.Text = "عدد العملات: 0";
                MessageBox.Show("لا توجد ملفات أسعار متاحة.");
            }
        }

        private void cmbDate_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadRates();
        }
        private string GetCurrencyName(string code)
        {
            switch (code)
            {
                case "USD": return "دولار أمريكي";
                case "ILS": return "شيكل";
                case "JOD": return "دينار أردني";
                case "EGP": return "جنيه مصري";
                case "SAR": return "ريال سعودي";
                case "AED": return "درهم إماراتي";
                case "KWD": return "دينار كويتي";
                case "QAR": return "ريال قطري";
                case "BHD": return "دينار بحريني";
                case "OMR": return "ريال عماني";
                case "TRY": return "ليرة تركية";
                default: return code;
            }
        }
        private void LoadRates()
        {
            if (cmbDate.SelectedIndex == -1)
                return;

            string folderPath = Path.Combine(
                Application.StartupPath, "Data");

            string selectedDate = DateTime.ParseExact(
                cmbDate.SelectedItem.ToString(),
                "dd-MM-yyyy",
                CultureInfo.InvariantCulture
            ).ToString("yyyy-MM-dd");

            string filePath = Path.Combine(
                folderPath, selectedDate + ".json");

            dataGridView1.Rows.Clear();
            dataGridView1.DefaultCellStyle.ForeColor =
    Color.FromArgb(23, 70, 111);

            dataGridView1.AlternatingRowsDefaultCellStyle.ForeColor =
                Color.FromArgb(23, 70, 111);

            foreach (DataGridViewColumn column in dataGridView1.Columns)
            {
                column.DefaultCellStyle.ForeColor =
                    Color.FromArgb(23, 70, 111);

                column.DefaultCellStyle.SelectionForeColor = Color.White;
            }

            try
            {
                string json = File.ReadAllText(filePath);

                JavaScriptSerializer serializer =
                    new JavaScriptSerializer();

                Dictionary<string, object> data =
                    serializer.Deserialize<Dictionary<string, object>>(json);

                Dictionary<string, object> rates =
                    (Dictionary<string, object>)data["rates"];

                foreach (var rate in rates)
                {
                    decimal price = Convert.ToDecimal(
                        rate.Value,
                        CultureInfo.InvariantCulture);
                    CurrencyInfo currency = new CurrencyInfo
                    {
                        Code = rate.Key,
                        Name = GetCurrencyName(rate.Key),
                        Rate = price
                    };

                    dataGridView1.Rows.Add(
                        currency.Code,
                        currency.Name,
                        currency.Rate.ToString("F4", CultureInfo.InvariantCulture)
                    );
                }

                lblCount.Text = "عدد العملات: " + rates.Count;
            }
            catch (Exception)
            {
                dataGridView1.Rows.Clear();
                lblCount.Text = "عدد العملات: 0";

                MessageBox.Show("حدث خطأ أثناء قراءة ملف الأسعار.");
            }
        }
        private void button2_Click(object sender, EventArgs e)
        {
            frmConvert convert = new frmConvert();
            convert.Owner = this.Owner;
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

        private void cmbDate_DrawItem(object sender, DrawItemEventArgs e)
        {
            e.DrawBackground();

            if (e.Index < 0)
                return;

            string date = cmbDate.Items[e.Index].ToString();

            using (SolidBrush brush = new SolidBrush(e.ForeColor))
            using (StringFormat format = new StringFormat())
            {
                format.Alignment = StringAlignment.Far;
                format.LineAlignment = StringAlignment.Center;

                e.Graphics.DrawString(
                    date,
                    e.Font,
                    brush,
                    new RectangleF(
                        e.Bounds.X,
                        e.Bounds.Y,
                        e.Bounds.Width - 8,
                        e.Bounds.Height),
                    format);
            }

            e.DrawFocusRectangle();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFile = new OpenFileDialog();

            openFile.Title = "اختاري ملفات أسعار العملات";
            openFile.Filter = "JSON Files (*.json)|*.json";
            openFile.Multiselect = true;

            if (openFile.ShowDialog() == DialogResult.OK)
            {
                string folderPath = Path.Combine(
                    Application.StartupPath, "Data");

                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                int importedCount = 0;

                foreach (string file in openFile.FileNames)
                {
                    string fileName = Path.GetFileName(file);
                    string destination = Path.Combine(folderPath, fileName);

                    File.Copy(file, destination, true);
                    importedCount++;
                }

                MessageBox.Show(
                    "تم استيراد " + importedCount + " ملف بنجاح.");

                frmRates_Load(sender, e);
            }
        }
    }
}
