using System;
using System.Windows.Forms;

namespace DrugDosageCalculator
{
    public partial class TabletsDosageRecalculationForm : BaseCalculationForm
    {
        public TabletsDosageRecalculationForm()
        {
            InitializeComponent();
            this.Text = "Таблетки - Перерасчет дозировки";
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidateInputs(txtPrescribedDosage, txtAvailableDosage))
                    return;

                double prescribed = ParseDouble(txtPrescribedDosage);
                double available = ParseDouble(txtAvailableDosage);

                if (prescribed <= 0 || available <= 0)
                {
                    MessageBox.Show("Все значения должны быть больше нуля!", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                double multiplier = prescribed / available;

                string result = $@"
     ПЕРЕРАСЧЕТ ДОЗИРОВКИ ТАБЛЕТОК

📊 ИСХОДНЫЕ ДАННЫЕ:
   • Прописанная дозировка: {prescribed,6:F2} мг
   • Доступная дозировка:   {available,6:F2} мг

💊 РЕЗУЛЬТАТ:
   • Необходимо принимать:  {multiplier,6:F2} таблетки
   • Коэффициент пересчета: {multiplier,6:F2}

✓ РЕКОМЕНДАЦИЯ:
   • {Math.Floor(multiplier):F0} целых и {multiplier - Math.Floor(multiplier):F2} части таблетки
   • Округление: {Math.Round(multiplier, 1):F1} таблетки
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
            txtPrescribedDosage.Clear();
            txtAvailableDosage.Clear();
        }

        private void BaseForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }
    }
}