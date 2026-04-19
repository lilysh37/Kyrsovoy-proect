using System;
using System.Windows.Forms;

namespace DrugDosageCalculator
{
    public partial class TabletsWeightBasedForm : BaseCalculationForm
    {
        public TabletsWeightBasedForm()
        {
            InitializeComponent();
            this.Text = "Таблетки - Расчет по весу пациента";
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidateInputs(txtPatientWeight, txtDosagePerKg, txtTabletDosage))
                    return;

                double weight = ParseDouble(txtPatientWeight);
                double dosagePerKg = ParseDouble(txtDosagePerKg);
                double tabletDosage = ParseDouble(txtTabletDosage);

                if (weight <= 0 || dosagePerKg <= 0 || tabletDosage <= 0)
                {
                    MessageBox.Show("Все значения должны быть больше нуля!", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                double totalDailyDosage = weight * dosagePerKg;
                double tabletsPerDay = totalDailyDosage / tabletDosage;
                double tabletsPerDose = tabletsPerDay / 3;

                string result = $@"
     РАСЧЕТ ДОЗИРОВКИ ПО ВЕСУ ПАЦИЕНТА

📊 ИСХОДНЫЕ ДАННЫЕ:
   • Вес пациента:           {weight,6:F1} кг
   • Дозировка на кг:        {dosagePerKg,6:F2} мг/кг
   • Дозировка таблетки:     {tabletDosage,6:F2} мг

💊 РЕЗУЛЬТАТ:
   • Суточная дозировка:     {totalDailyDosage,6:F2} мг
   • Таблеток в сутки:       {tabletsPerDay,6:F2} шт
   • Таблеток на прием:      {tabletsPerDose,6:F2} шт

✓ РЕКОМЕНДАЦИИ ПО ПРИЕМУ:
   • Утром:   {Math.Round(tabletsPerDose, 1):F1} таблетки
   • Днем:    {Math.Round(tabletsPerDose, 1):F1} таблетки
   • Вечером: {Math.Round(tabletsPerDose, 1):F1} таблетки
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
            txtTabletDosage.Clear();
        }

        private void BaseForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }
    }
}