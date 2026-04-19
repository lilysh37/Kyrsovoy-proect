using System;
using System.Windows.Forms;

namespace DrugDosageCalculator
{
    public partial class MainMenuForm : Form
    {
        public MainMenuForm()
        {
            InitializeComponent();
        }

        // Обработчики для кнопок Таблетки
        private void btnTabletsDosageRecalculation_Click(object sender, EventArgs e)
        {
            TabletsDosageRecalculationForm form = new TabletsDosageRecalculationForm();
            form.Show();
            this.Hide();
        }

        private void btnTabletsWeightBased_Click(object sender, EventArgs e)
        {
            TabletsWeightBasedForm form = new TabletsWeightBasedForm();
            form.Show();
            this.Hide();
        }

        private void btnTabletsCourse_Click(object sender, EventArgs e)
        {
             TabletsCourseForm form = new TabletsCourseForm();
            form.Show();
            this.Hide();
        }

        // Обработчики для кнопок Жидкость
        private void btnLiquidConcentrationRecalculation_Click(object sender, EventArgs e)
        {
            LiquidConcentrationRecalculationForm form = new LiquidConcentrationRecalculationForm();
            form.Show();
            this.Hide();
        }

        private void btnLiquidWeightBased_Click(object sender, EventArgs e)
        {
            LiquidWeightBasedForm form = new LiquidWeightBasedForm();
            form.Show();
            this.Hide();
        }

        private void btnLiquidDropsToMl_Click(object sender, EventArgs e)
        {
            LiquidDropsToMlForm form = new LiquidDropsToMlForm();
            form.Show();
            this.Hide();
        }

        // Обработчики для кнопок Порошок
        private void btnPowderDilutionRecalculation_Click(object sender, EventArgs e)
        {
            PowderDilutionRecalculationForm form = new PowderDilutionRecalculationForm();
            form.Show();
            this.Hide();
        }

        private void btnPowderSolutionPreparation_Click(object sender, EventArgs e)
        {
            PowderSolutionPreparationForm form = new PowderSolutionPreparationForm();
            form.Show();
            this.Hide();
        }

        private void btnPowderReadySolutionDose_Click(object sender, EventArgs e)
        {
            PowderReadySolutionDoseForm form = new PowderReadySolutionDoseForm();
            form.Show();
            this.Hide();
        }
    }
}