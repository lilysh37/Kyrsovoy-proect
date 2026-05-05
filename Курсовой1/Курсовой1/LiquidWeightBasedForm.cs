using System;
using System.Windows.Forms;

namespace DrugDosageCalculator
{
    public partial class LiquidWeightBasedForm : BaseCalculationForm
    {
        public LiquidWeightBasedForm()
        {
            InitializeComponent();
            this.Text = "Жидкость - Расчет по весу пациента";
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidateInputs(txtPatientWeight, txtDosagePerKg, txtConcentration))
                    return;

                double weight = ParseDouble(txtPatientWeight);
                double dosagePerKg = ParseDouble(txtDosagePerKg);
                double concentration = ParseDouble(txtConcentration);

                if (weight <= 0 || dosagePerKg <= 0 || concentration <= 0)
                {
                    MessageBox.Show("Все значения должны быть больше нуля!", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                double totalDailyMg = weight * dosagePerKg;
                double totalDailyMl = totalDailyMg / concentration;
                double singleDoseMl = totalDailyMl / 3;

                string result = $@"
     РАСЧЕТ ДОЗИРОВКИ ЖИДКОСТИ ПО ВЕСУ

📊 ИСХОДНЫЕ ДАННЫЕ:
   • Вес пациента:           {weight,6:F1} кг
   • Дозировка на кг:        {dosagePerKg,6:F2} мг/кг
   • Концентрация:           {concentration,6:F2} мг/мл

💧 РЕЗУЛЬТАТ:
   • Суточная доза:          {totalDailyMg,6:F2} мг
   • Суточный объем:         {totalDailyMl,6:F2} мл
   • Объем на прием:         {singleDoseMl,6:F2} мл

✓ СООТВЕТСТВИЕ В КАПЛЯХ:
   • {singleDoseMl:F2} мл = {singleDoseMl * 20:F0} капель

✓ РЕКОМЕНДАЦИИ ПО ПРИЕМУ:
   • Утром:   {singleDoseMl:F1} мл
   • Днем:    {singleDoseMl:F1} мл
   • Вечером: {singleDoseMl:F1} мл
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
            txtPatientWeight.Clear();
            txtDosagePerKg.Clear();
            txtConcentration.Clear();
        }

        private void BaseForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        private void LiquidWeightBasedForm_Load(object sender, EventArgs e)
        {

        }
    }
}