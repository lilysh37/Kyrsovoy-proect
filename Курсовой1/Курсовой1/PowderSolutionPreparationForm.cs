using System;
using System.Windows.Forms;

namespace DrugDosageCalculator
{
    public partial class PowderSolutionPreparationForm : BaseCalculationForm
    {
        public PowderSolutionPreparationForm()
        {
            InitializeComponent();
            this.Text = "Порошок - Приготовление раствора";
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidateInputs(txtPowderAmount, txtTargetConcentration, txtSolutionVolume))
                    return;

                double powderAmount = ParseDouble(txtPowderAmount);
                double targetConc = ParseDouble(txtTargetConcentration);
                double solutionVolume = ParseDouble(txtSolutionVolume);

                if (powderAmount <= 0 || targetConc <= 0 || solutionVolume <= 0)
                {
                    MessageBox.Show("Все значения должны быть больше нуля!", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                double resultingConc = powderAmount / solutionVolume;
                double requiredPowderForThisVolume = targetConc * solutionVolume;
                double requiredVolume = powderAmount / targetConc;

                string result;

                if (Math.Abs(resultingConc - targetConc) < 0.01)
                {
                    result = $@"
     ПРИГОТОВЛЕНИЕ РАСТВОРА ИЗ ПОРОШКА

📊 ИСХОДНЫЕ ДАННЫЕ:
   • Количество порошка:      {powderAmount,6:F0} мг
   • Требуемая концентрация:  {targetConc,6:F2} мг/мл
   • Объем раствора:          {solutionVolume,6:F2} мл

✅ ПАРАМЕТРЫ ИДЕАЛЬНЫ!
   При растворении всего порошка в {solutionVolume} мл
   получается точно требуемая концентрация {targetConc} мг/мл.
";
                }
                else if (resultingConc > targetConc)
                {
                    double excessPowder = powderAmount - requiredPowderForThisVolume;
                    result = $@"
     ПРИГОТОВЛЕНИЕ РАСТВОРА ИЗ ПОРОШКА

📊 ИСХОДНЫЕ ДАННЫЕ:
   • Количество порошка:      {powderAmount,6:F0} мг
   • Требуемая концентрация:  {targetConc,6:F2} мг/мл
   • Объем раствора:          {solutionVolume,6:F2} мл

⚠️ КОНЦЕНТРАЦИЯ БУДЕТ ВЫШЕ ТРЕБУЕМОЙ:
   • Получаемая концентрация: {resultingConc,6:F2} мг/мл

💡 ВАРИАНТЫ РЕШЕНИЯ:

   1. Увеличить объем растворителя до {requiredVolume:F2} мл
   2. Использовать только {requiredPowderForThisVolume:F2} мг порошка
      (останется {excessPowder:F2} мг)
";
                }
                else
                {
                    double additionalPowder = requiredPowderForThisVolume - powderAmount;
                    result = $@"
     ПРИГОТОВЛЕНИЕ РАСТВОРА ИЗ ПОРОШКА

📊 ИСХОДНЫЕ ДАННЫЕ:
   • Количество порошка:      {powderAmount,6:F0} мг
   • Требуемая концентрация:  {targetConc,6:F2} мг/мл
   • Объем раствора:          {solutionVolume,6:F2} мл

⚠️ КОНЦЕНТРАЦИЯ БУДЕТ НИЖЕ ТРЕБУЕМОЙ:
   • Получаемая концентрация: {resultingConc,6:F2} мг/мл

💡 ВАРИАНТЫ РЕШЕНИЯ:

   1. Уменьшить объем растворителя до {requiredVolume:F2} мл
   2. Добавить еще {additionalPowder:F2} мг порошка
";
                }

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
            txtPowderAmount.Clear();
            txtTargetConcentration.Clear();
            txtSolutionVolume.Clear();
        }

        private void BaseForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }
    }
}