using System;
using System.Windows.Forms;

namespace DrugDosageCalculator
{
    public partial class PowderReadySolutionDoseForm : BaseCalculationForm
    {
        public PowderReadySolutionDoseForm()
        {
            InitializeComponent();
            this.Text = "Порошок - Расчет дозы из готового раствора";
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidateInputs(txtSolutionConcentration, txtRequiredDose))
                    return;

                double concentration = ParseDouble(txtSolutionConcentration);
                double requiredDose = ParseDouble(txtRequiredDose);

                if (concentration <= 0 || requiredDose <= 0)
                {
                    MessageBox.Show("Все значения должны быть больше нуля!", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                double requiredVolume = requiredDose / concentration;
                double inDrops = requiredVolume * 20;
                double inTeaspoons = requiredVolume / 5;
                double inTablespoons = requiredVolume / 15;

                string result = $@"
     РАСЧЕТ ДОЗЫ ИЗ ГОТОВОГО РАСТВОРА

📊 ИСХОДНЫЕ ДАННЫЕ:
   • Концентрация раствора:   {concentration,6:F2} мг/мл
   • Требуемая доза:          {requiredDose,6:F2} мг

💧 НЕОБХОДИМЫЙ ОБЪЕМ РАСТВОРА:
   • В миллилитрах:           {requiredVolume,6:F2} мл
   • В каплях:                {inDrops,6:F0} кап
   • В чайных ложках:         {inTeaspoons,6:F2} ч.л.
   • В столовых ложках:       {inTablespoons,6:F2} ст.л.

📋 ТАБЛИЦА СООТВЕТСТВИЯ ДЛЯ РАЗНЫХ ДОЗ:

   ¼ дозы ({requiredDose / 4:F1} мг):  {(requiredDose / 4) / concentration:F2} мл | {(requiredDose / 4) / concentration * 20:F0} кап

   ½ дозы ({requiredDose / 2:F1} мг):  {(requiredDose / 2) / concentration:F2} мл | {(requiredDose / 2) / concentration * 20:F0} кап

   Полная доза ({requiredDose:F1} мг): {requiredVolume:F2} мл | {inDrops:F0} кап

   Двойная доза ({requiredDose * 2:F1} мг): {requiredVolume * 2:F2} мл | {inDrops * 2:F0} кап

✓ РЕКОМЕНДАЦИИ ПО ИЗМЕРЕНИЮ:
   • Используйте мерный шприц для точности
   • 1 мл = 1 кубик в шприце
   • Для объема менее 1 мл используйте инсулиновый шприц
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
            txtSolutionConcentration.Clear();
            txtRequiredDose.Clear();
        }

        private void BaseForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }
    }
}