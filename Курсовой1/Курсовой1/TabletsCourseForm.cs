using System;
using System.Windows.Forms;

namespace DrugDosageCalculator
{
    public partial class TabletsCourseForm : BaseCalculationForm
    {
        public TabletsCourseForm()
        {
            InitializeComponent();
            this.Text = "Таблетки - Расчет на курс";
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidateInputs(txtCourseDays, txtTabletsPerDay, txtTabletsPerPackage))
                    return;

                double days = ParseDouble(txtCourseDays);
                double tabletsPerDay = ParseDouble(txtTabletsPerDay);
                double tabletsPerPackage = ParseDouble(txtTabletsPerPackage);

                if (days <= 0 || tabletsPerDay <= 0 || tabletsPerPackage <= 0)
                {
                    MessageBox.Show("Все значения должны быть больше нуля!", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                double totalTablets = days * tabletsPerDay;
                double packagesNeeded = Math.Ceiling(totalTablets / tabletsPerPackage);
                double remainingTablets = (packagesNeeded * tabletsPerPackage) - totalTablets;

                string result = $@"
     РАСЧЕТ КУРСА ТАБЛЕТОК

📊 ИСХОДНЫЕ ДАННЫЕ:
   • Длительность курса:     {days,6:F0} дней
   • Таблеток в день:        {tabletsPerDay,6:F1} шт
   • Таблеток в упаковке:    {tabletsPerPackage,6:F0} шт

📦 РЕЗУЛЬТАТ:
   • Всего таблеток на курс: {totalTablets,6:F1} шт
   • Необходимо упаковок:    {packagesNeeded,6:F0} шт
   • Останется таблеток:     {remainingTablets,6:F1} шт

✓ РЕКОМЕНДАЦИЯ:
   • Приобрести {packagesNeeded:F0} упаковок
";
                ShowResult(result);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void ClearAllFields()
        {
            txtCourseDays.Clear();
            txtTabletsPerDay.Clear();
            txtTabletsPerPackage.Clear();
        }

        private void BaseForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }
    }
}