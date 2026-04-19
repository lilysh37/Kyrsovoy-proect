using System;
using System.Windows.Forms;

namespace DrugDosageCalculator
{
    public partial class LiquidConcentrationRecalculationForm : BaseCalculationForm
    {
        public LiquidConcentrationRecalculationForm()
        {
            InitializeComponent();
            this.Text = "Жидкость - Перерасчет концентрации";
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidateInputs(txtRequiredConcentration, txtRequiredVolume, txtAvailableConcentration))
                    return;

                double requiredConc = ParseDouble(txtRequiredConcentration);
                double requiredVol = ParseDouble(txtRequiredVolume);
                double availableConc = ParseDouble(txtAvailableConcentration);

                if (requiredConc <= 0 || requiredVol <= 0 || availableConc <= 0)
                {
                    MessageBox.Show("Все значения должны быть больше нуля!", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (availableConc < requiredConc)
                {
                    MessageBox.Show("Исходная концентрация меньше требуемой!\nНевозможно получить раствор с большей концентрацией путем разбавления.",
                        "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                double stockVolume = (requiredConc * requiredVol) / availableConc;
                double diluentVolume = requiredVol - stockVolume;

                string result = $@"
     ПЕРЕРАСЧЕТ КОНЦЕНТРАЦИИ

📊 ИСХОДНЫЕ ДАННЫЕ:
   • Требуемая концентрация: {requiredConc,6:F2} %
   • Требуемый объем:        {requiredVol,6:F2} мл
   • Исходная концентрация:  {availableConc,6:F2} %

💧 РЕЗУЛЬТАТ:
   • Взять исходного раствора:  {stockVolume,6:F2} мл
   • Добавить растворителя:     {diluentVolume,6:F2} мл
   • Итоговый объем:            {requiredVol,6:F2} мл

✓ ПРОВЕРКА: ({stockVolume:F1} мл × {availableConc}%) ÷ {requiredVol} мл = {requiredConc}%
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
            txtRequiredConcentration.Clear();
            txtRequiredVolume.Clear();
            txtAvailableConcentration.Clear();
        }

        private void BaseForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }
    }
}