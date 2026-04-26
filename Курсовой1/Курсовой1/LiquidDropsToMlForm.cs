using System;
using System.Windows.Forms;

namespace DrugDosageCalculator
{
    public partial class LiquidDropsToMlForm : BaseCalculationForm
    {
        public LiquidDropsToMlForm()
        {
            InitializeComponent();
            this.Text = "Жидкость - Капли в мл";
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidateInputs(txtDrops))
                    return;

                double drops = ParseDouble(txtDrops);

                if (drops <= 0)
                {
                    MessageBox.Show("Количество капель должно быть больше нуля!", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                double ml = drops / 20;
                double mlForOil = drops / 30;
                double mlForAlcohol = drops / 50;

                string result = $@"
     ПЕРЕВОД КАПЕЛЬ В МИЛЛИЛИТРЫ

📊 ИСХОДНЫЕ ДАННЫЕ:
   • Количество капель: {drops,6:F0} кап

💧 РЕЗУЛЬТАТ ДЛЯ РАЗНЫХ ТИПОВ ЖИДКОСТЕЙ:

   💧 Водный раствор (1 мл = 20 кап):
      • {drops:F0} кап = {ml,6:F2} мл

   🫒 Масляный раствор (1 мл = 30 кап):
      • {drops:F0} кап = {mlForOil,6:F2} мл

   🍸 Спиртовой раствор (1 мл = 50 кап):
      • {drops:F0} кап = {mlForAlcohol,6:F2} мл

✓ СПРАВОЧНАЯ ИНФОРМАЦИЯ:
   • 1 чайная ложка    = 5 мл
   • 1 десертная ложка = 10 мл
   • 1 столовая ложка  = 15 мл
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
            txtDrops.Clear();
        }

        private void BaseForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        private void btnClear_Click_1(object sender, EventArgs e)
        {

        }
    }
}