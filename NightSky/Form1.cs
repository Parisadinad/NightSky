using System.IO;
using System.Drawing;
namespace NightSky

{
    // تعریف کلاس اصلی فرم برنامه؛ partial یعنی بخشی از کلاس در فایل دیگری قرار دارد.
    public partial class MainForm : Form
    {
        // سازندهٔ فرم؛ هنگام ساخته‌شدن فرم اجرا می‌شود.
        public MainForm()


        {
            // ساخت و آماده‌سازی کنترل‌هایی که در بخش طراحی فرم اضافه کرده‌ایم.
            InitializeComponent();
        }

        // این متد برای رویداد Load فرم است؛
        // یعنی زمانی که فرم در حال بارگذاری است اجرا می‌شود، اگر به رویداد Load وصل شده باشد
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        // این متد مربوط به کلیک روی Label دانستنی‌هاست.
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void lblFact_Click(object sender, EventArgs e)
        {

        }
        // این متد با کلیک روی دکمهٔ نمایش اطلاعات آسمان اجرا می‌شود،
        // به شرط اینکه رویداد Click دکمه به آن متصل شده باشد.

        private void btnShowSky_Click(object sender, EventArgs e)
        {
            {

                {
                    // دریافت تاریخ انتخاب‌شده
                    DateTime selectedDate = dtpDate.Value;

                    string moonImageName = GetMoonImageName(selectedDate);

                    string moonImagePath = Path.Combine(
                        Application.StartupPath,
                        "Images",
                        moonImageName
                    );

                    if (picMoon.Image != null)
                    {
                        picMoon.Image.Dispose();
                    }

                    picMoon.Image = Image.FromFile(moonImagePath);

                    // نمایش تاریخ در زیرعنوان
                    lblSubtitle.Text = "Sky guide for " +
                        selectedDate.ToString("dd MMMM yyyy");

                    // نمایش پیام اطلاعات ماه
                    lblMoon.Text = "Moon information: See the night sky!";

                    // نمایش نام صورت فلکی نمونه
                    string constellationName = GetConstellationName(selectedDate.Month);

                    lblConstellation.Text = "Constellation: " + constellationName;

                    string constellationImagePath = Path.Combine(
                     Application.StartupPath, "Images", constellationName + ".png");

                    if (picConstellation.Image != null)
                    {
                        picConstellation.Image.Dispose();
                    }

                    picConstellation.Image = Image.FromFile(constellationImagePath);

                        // نمایش توضیح نجومی
                        lblFact.Text =
                        "Orion is one of the best-known constellations.";
                }

            }

            {
                // دریافت تاریخ انتخاب‌شده از کاربر
                DateTime selectedDate = dtpDate.Value;

                // نمایش تاریخ انتخاب‌شده در زیرعنوان
                lblSubtitle.Text = "Sky guide for " +
                selectedDate.ToString("dd MMMM yyyy");

                // نمایش اطلاعات نمونه درباره ماه
                lblMoon.Text = "Moon information for " +
                selectedDate.ToString("dd MMMM yyyy");

                // دریافت ماه تاریخ انتخاب‌شده
                int month = selectedDate.Month;

                // انتخاب صورت فلکی نمونه بر اساس ماه
                if (month >= 3 && month <= 5)
                {
                    lblConstellation.Text = "Constellation: Leo";
                }
                else if (month >= 6 && month <= 8)
                {
                    lblConstellation.Text = "Constellation: Scorpius";
                }
                else if (month >= 9 && month <= 11)
                {
                    lblConstellation.Text = "Constellation: Pegasus";
                }
                else
                {
                    lblConstellation.Text = "Constellation: Orion";
                }


            }
        }


        // این متد با کلیک روی دکمهٔ دانستنی نجومی اجرا می‌شود،
        // به شرط اینکه رویداد Click دکمه به آن متصل شده باشد.

        private void btnFact_Click(object sender, EventArgs e)
        {
            // فهرست دانستنی‌های نجومی
            string[] facts =
            {
        "A light-year measures distance, not time!",
        "The Moon reflects sunlight.",
        "Stars can have different colors.",
        "The Sun is a star.",
        "Neutron stars are extremely dense.",
        "Saturn has a beautiful ring system.",
        "Space is almost a vacuum."
            };

            // انتخاب یک دانستنی تصادفی
            Random random = new Random();
            int index = random.Next(facts.Length);

            // نمایش دانستنی در برنامه
            lblFact.Text = facts[index];
        }


        private string GetConstellationName(int month)
        {
            if (month >= 3 && month <= 5)
            {
                return "Leo";
            }
            else if (month >= 6 && month <= 8)
            {
                return "Scorpius";
            }
            else if (month >= 9 && month <= 11)
            {
                return "Pegasus";
            }
            else
            {
                return "Orion";
            }

        }
    
    
private string GetMoonImageName(DateTime date)
        {
            double days = (date - new DateTime(2000, 1, 6, 18, 14, 0)).TotalDays;

            double phase = (days % 29.530588853) / 29.530588853;

            if (phase < 0)
                phase += 1;

            if (phase < 0.0625 || phase >= 0.9375)
                return "NewMoon.png";

            if (phase < 0.1875)
                return "WaxingCrescent.png";

            if (phase < 0.3125)
                return "FirstQuarter.png";

            if (phase < 0.4375)
                return "WaxingGibbous.png";

            if (phase < 0.5625)
                return "FullMoon.png";

            if (phase < 0.6875)
                return "WaningGibbous.png";

            if (phase < 0.8125)
                return "LastQuarter.png";

            return "WaningCrescent.png";
        }

    }
}
