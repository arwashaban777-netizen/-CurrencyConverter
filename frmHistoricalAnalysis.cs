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
using System.Windows.Forms.DataVisualization.Charting;

namespace CurrencyConverter
{
    public partial class frmHistoricalAnalysis : Form

    {
        private SortedList<DateTime, string> sortedFiles = new SortedList<DateTime, string>();
        public frmHistoricalAnalysis()
        {
            InitializeComponent();
            LoadDates();
        }
        private void LoadDates()
        {
            string dataFolder = Path.Combine(
                Application.StartupPath, "Data");

            if (!Directory.Exists(dataFolder))
            {
                MessageBox.Show("مجلد البيانات غير موجود");
                return;
            }

            string[] files = Directory.GetFiles(dataFolder, "*.json");
            sortedFiles.Clear();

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
                    sortedFiles[date] = file;
                }
            }

            comboBox1.Items.Clear();
            comboBox2.Items.Clear();

            foreach (var item in sortedFiles)
            {
                DateTime date = item.Key;

                string displayDate = date.ToString("dd-MM-yyyy");

                comboBox1.Items.Add(displayDate);
                comboBox2.Items.Add(displayDate);
            }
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

        private void button2_Click(object sender, EventArgs e)
        {
            frmConvert convert = new frmConvert();
            convert.Owner = this.Owner;
            convert.Show();
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            frmFavorites favorites = new frmFavorites();
            favorites.Owner = this.Owner;
            favorites.Show();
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

        private void btnShowChart_Click(object sender, EventArgs e)
        {
            if (cmbCurrency.SelectedItem == null)
            {
                MessageBox.Show("الرجاء اختيار العملة");
                return;
            }

            string currency = cmbCurrency.SelectedItem.ToString();

            DateTime fromDate;

            if (!DateTime.TryParseExact(
                comboBox1.Text,
                "dd-MM-yyyy",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out fromDate))
            {
                MessageBox.Show("الرجاء اختيار تاريخ البداية");
                return;
            }
            DateTime toDate;

            if (!DateTime.TryParseExact(
                comboBox2.Text,
                "dd-MM-yyyy",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out toDate))
            {
                MessageBox.Show("الرجاء اختيار تاريخ النهاية");
                return;
            }
            if (fromDate > toDate)
            {
                MessageBox.Show("تاريخ البداية يجب أن يكون قبل تاريخ النهاية");
                return;
            }

            string dataFolder = Path.Combine(
                Application.StartupPath, "Data");

            JavaScriptSerializer serializer = new JavaScriptSerializer();

            Series series = new Series("");
            series.ChartType = SeriesChartType.Line;
            series.BorderWidth = 2;
            series.MarkerStyle = MarkerStyle.Circle;

            for (DateTime date = fromDate;
                 date <= toDate;
                 date = date.AddDays(1))
            {
                string fileName = date.ToString("yyyy-MM-dd") + ".json";
                string filePath = Path.Combine(dataFolder, fileName);

                if (!File.Exists(filePath))
                    continue;

                string json = File.ReadAllText(filePath);

                Dictionary<string, object> data =
                    serializer.Deserialize<Dictionary<string, object>>(json);

                Dictionary<string, object> rates =
                    (Dictionary<string, object>)data["rates"];

                if (rates.ContainsKey(currency))
                {
                    double rate = Convert.ToDouble(
                        rates[currency], CultureInfo.InvariantCulture);

                    series.XValueType = ChartValueType.DateTime;

                    series.Points.AddXY(date.ToOADate(), rate);
                    series.Points[series.Points.Count - 1].AxisLabel =
                    date.ToString("dd-MM-yyyy");
                }
            }

            if (series.Points.Count == 0)
            {
                MessageBox.Show("لا توجد بيانات لهذه العملة في الفترة المحددة");
                return;
            }

            chartHistory.Series.Clear();
            chartHistory.Series.Add(series);
            chartHistory.Legends.Clear();
            chartHistory.ChartAreas[0].AxisX.IsMarginVisible = true;
            double minRate = series.Points.Min(p => p.YValues[0]);
            double maxRate = series.Points.Max(p => p.YValues[0]);
            double averageRate = series.Points.Average(p => p.YValues[0]);

            double range = maxRate - minRate;

           
            if (range <= 0)
            {
                range = Math.Max(Math.Abs(maxRate) * 0.1, 0.01);
            }

            double padding = range * 0.1;

            chartHistory.ChartAreas[0].AxisY.Minimum =
                minRate - padding;

            chartHistory.ChartAreas[0].AxisY.Maximum =
                maxRate + padding;

            chartHistory.ChartAreas[0].AxisY.Interval =
                (range + (2 * padding)) / 5;

   
            chartHistory.ChartAreas[0].AxisX.Minimum =
                fromDate.ToOADate() - 0.5;

            chartHistory.ChartAreas[0].AxisX.Maximum =
                toDate.ToOADate() + 0.5;

            chartHistory.ChartAreas[0].AxisX.IntervalType =
                DateTimeIntervalType.Days;

            chartHistory.ChartAreas[0].AxisX.Interval =
                Math.Max(1, Math.Ceiling(
                    (toDate - fromDate).TotalDays / 6.0));

            chartHistory.ChartAreas[0].AxisX.LabelStyle.Format =
                "dd-MM-yyyy";

            chartHistory.ChartAreas[0].AxisX.Title = "";

            chartHistory.ChartAreas[0].AxisY.Title =
                "";
            int daysCount = series.Points.Count;
            lblDaysCount.Text = "عدد الأيام: " + daysCount;
            lblMaxRate.Text = "أعلى: " + maxRate.ToString("0.####");
            lblMinRate.Text = "أدنى: " + minRate.ToString("0.####");
            lblAverageRate.Text = "المتوسط: " + averageRate.ToString("0.####");
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void dateTimePicker2_ValueChanged(object sender, EventArgs e)
        {

        }

        private void cmbCurrency_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_DrawItem(object sender, DrawItemEventArgs e)
        {
            e.DrawBackground();

            if (e.Index >= 0)
            {
                using (StringFormat sf = new StringFormat())
                {
                    sf.Alignment = StringAlignment.Far;
                    sf.LineAlignment = StringAlignment.Center;

                    e.Graphics.DrawString(
                        comboBox1.Items[e.Index].ToString(),
                        e.Font,
                        SystemBrushes.ControlText,
                        e.Bounds,
                        sf);
                }
            }
            else if (comboBox1.Text != "")
            {
                TextRenderer.DrawText(
                    e.Graphics,
                    comboBox1.Text,
                    e.Font,
                    e.Bounds,
                    SystemColors.ControlText,
                    TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
            }

            e.DrawFocusRectangle();
        }
        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBox2_DrawItem(object sender, DrawItemEventArgs e)
        {
            e.DrawBackground();

            if (e.Index >= 0)
            {
                string text = comboBox2.Items[e.Index].ToString();

                e.Graphics.DrawString(
                    text,
                    e.Font,
                    new SolidBrush(e.ForeColor),
                    e.Bounds,
                    new StringFormat
                    {
                        Alignment = StringAlignment.Far,
                        LineAlignment = StringAlignment.Center
                    });
            }

            e.DrawFocusRectangle();
        }

        private void cmbCurrency_DrawItem(object sender, DrawItemEventArgs e)
        {
            e.DrawBackground();

            string text = e.Index >= 0
                ? cmbCurrency.Items[e.Index].ToString()
                : cmbCurrency.Text;

            if (!string.IsNullOrEmpty(text))
            {
                TextRenderer.DrawText(
                    e.Graphics,
                    text,
                    e.Font,
                    e.Bounds,
                    SystemColors.ControlText,
                    TextFormatFlags.Right |
                    TextFormatFlags.VerticalCenter |
                    TextFormatFlags.RightToLeft);
            }

            e.DrawFocusRectangle();
        }

        private void lblAverageRate_Click(object sender, EventArgs e)
        {

        }

        private void chartHistory_Click(object sender, EventArgs e)
        {

        }

        private void frmHistoricalAnalysis_Load(object sender, EventArgs e)
        {

        }
    }
}
