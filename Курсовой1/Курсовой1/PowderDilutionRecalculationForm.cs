using System;
using System.Windows.Forms;

namespace DrugDosageCalculator
{
    public partial class PowderDilutionRecalculationForm : BaseCalculationForm
    {
        public PowderDilutionRecalculationForm()
        {
            InitializeComponent();
            this.Text = "Порошок - Перерасчет при разведении";
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidateInputs(txtPowderAmount, txtRequiredConcentration, txtDiluentVolume))
                    return;

                double powderAmount = ParseDouble(txtPowderAmount);
                double requiredConc = ParseDouble(txtRequiredConcentration);
                double diluentVolume = ParseDouble(txtDiluentVolume);

                if (powderAmount <= 0 || requiredConc <= 0 || diluentVolume <= 0)
                {
                    MessageBox.Show("Все значения должны быть больше нуля!", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                double resultingConc = powderAmount / diluentVolume;
                double requiredVolume = powderAmount / requiredConc;
                double requiredDiluent = powderAmount / requiredConc;

                // Рассчитываем количество порошка, необходимое для нужной концентрации в данном объеме
                double requiredPowderForThisVolume = requiredConc * diluentVolume;

                string result;

                if (Math.Abs(resultingConc - requiredConc) < 0.01)
                {
                    result = $@"
     ПЕРЕРАСЧЕТ ПРИ РАЗВЕДЕНИИ ПОРОШКА

📊 ИСХОДНЫЕ ДАННЫЕ:
   • Количество порошка:      {powderAmount,6:F0} мг
   • Требуемая концентрация:  {requiredConc,6:F2} мг/мл
   • Объем растворителя:      {diluentVolume,6:F2} мл

✅ РЕЗУЛЬТАТ:
   • Получаемая концентрация: {resultingConc,6:F2} мг/мл

✓ ПАРАМЕТРЫ ИДЕАЛЬНЫ!
   При растворении всего порошка в {diluentVolume} мл
   получается точно требуемая концентрация {requiredConc} мг/мл.
";
                }
                else if (resultingConc > requiredConc)
                {
                    double excessPowder = powderAmount - requiredPowderForThisVolume;
                    result = $@"
     ПЕРЕРАСЧЕТ ПРИ РАЗВЕДЕНИИ ПОРОШКА

📊 ИСХОДНЫЕ ДАННЫЕ:
   • Количество порошка:      {powderAmount,6:F0} мг
   • Требуемая концентрация:  {requiredConc,6:F2} мг/мл
   • Объем растворителя:      {diluentVolume,6:F2} мл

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
     ПЕРЕРАСЧЕТ ПРИ РАЗВЕДЕНИИ ПОРОШКА

📊 ИСХОДНЫЕ ДАННЫЕ:
   • Количество порошка:      {powderAmount,6:F0} мг
   • Требуемая концентрация:  {requiredConc,6:F2} мг/мл
   • Объем растворителя:      {diluentVolume,6:F2} мл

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
            txtRequiredConcentration.Clear();
            txtDiluentVolume.Clear();
        }

        private void BaseForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }
    }
}