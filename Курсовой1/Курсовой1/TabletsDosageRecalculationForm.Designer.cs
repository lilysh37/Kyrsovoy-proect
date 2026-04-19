namespace DrugDosageCalculator
{
    partial class TabletsDosageRecalculationForm
    {
        private System.ComponentModel.IContainer components = null;

        // Объявление компонентов
        private System.Windows.Forms.Label lblPrescribedDosage;
        private System.Windows.Forms.TextBox txtPrescribedDosage;
        private System.Windows.Forms.Label lblAvailableDosage;
        private System.Windows.Forms.TextBox txtAvailableDosage;
        private System.Windows.Forms.Label lblPrescribedUnit;
        private System.Windows.Forms.Label lblAvailableUnit;
        private System.Windows.Forms.Button btnCalculate;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.Panel pnlInputs;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblPrescribedDosage = new System.Windows.Forms.Label();
            this.txtPrescribedDosage = new System.Windows.Forms.TextBox();
            this.lblAvailableDosage = new System.Windows.Forms.Label();
            this.txtAvailableDosage = new System.Windows.Forms.TextBox();
            this.lblPrescribedUnit = new System.Windows.Forms.Label();
            this.lblAvailableUnit = new System.Windows.Forms.Label();
            this.btnCalculate = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblDescription = new System.Windows.Forms.Label();
            this.pnlInputs = new System.Windows.Forms.Panel();
            this.pnlInputs.SuspendLayout();
            this.SuspendLayout();

            // Form settings
            this.ClientSize = new System.Drawing.Size(800, 650);
            this.Text = "Таблетки - Перерасчет дозировки";
            this.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.BaseForm_FormClosing);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);

            // lblTitle
            this.lblTitle.Text = "💊 ПЕРЕРАСЧЕТ ДОЗИРОВКИ ТАБЛЕТОК";
            this.lblTitle.Location = new System.Drawing.Point(30, 70);
            this.lblTitle.Size = new System.Drawing.Size(740, 40);
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(0, 120, 215);
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // lblDescription
            this.lblDescription.Text = "Если препарат с прописанной дозировкой отсутствует в аптеке,\n" +
                                      "а есть только с другой дозировкой, рассчитайте новое количество таблеток.";
            this.lblDescription.Location = new System.Drawing.Point(30, 120);
            this.lblDescription.Size = new System.Drawing.Size(740, 50);
            this.lblDescription.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblDescription.ForeColor = System.Drawing.Color.FromArgb(80, 80, 80);
            this.lblDescription.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // pnlInputs
            this.pnlInputs.Location = new System.Drawing.Point(150, 180);
            this.pnlInputs.Size = new System.Drawing.Size(500, 120);
            this.pnlInputs.BackColor = System.Drawing.Color.White;
            this.pnlInputs.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            // lblPrescribedDosage
            this.lblPrescribedDosage.Text = "Прописанная дозировка (мг):";
            this.lblPrescribedDosage.Location = new System.Drawing.Point(30, 20);
            this.lblPrescribedDosage.Size = new System.Drawing.Size(200, 25);
            this.lblPrescribedDosage.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);

            // txtPrescribedDosage
            this.txtPrescribedDosage.Location = new System.Drawing.Point(240, 17);
            this.txtPrescribedDosage.Size = new System.Drawing.Size(150, 27);
            this.txtPrescribedDosage.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtPrescribedDosage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            // lblPrescribedUnit
            this.lblPrescribedUnit.Text = "мг";
            this.lblPrescribedUnit.Location = new System.Drawing.Point(400, 20);
            this.lblPrescribedUnit.Size = new System.Drawing.Size(40, 25);
            this.lblPrescribedUnit.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblPrescribedUnit.ForeColor = System.Drawing.Color.FromArgb(0, 120, 215);

            // lblAvailableDosage
            this.lblAvailableDosage.Text = "Доступная дозировка (мг):";
            this.lblAvailableDosage.Location = new System.Drawing.Point(30, 60);
            this.lblAvailableDosage.Size = new System.Drawing.Size(200, 25);
            this.lblAvailableDosage.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);

            // txtAvailableDosage
            this.txtAvailableDosage.Location = new System.Drawing.Point(240, 57);
            this.txtAvailableDosage.Size = new System.Drawing.Size(150, 27);
            this.txtAvailableDosage.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtAvailableDosage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            // lblAvailableUnit
            this.lblAvailableUnit.Text = "мг";
            this.lblAvailableUnit.Location = new System.Drawing.Point(400, 60);
            this.lblAvailableUnit.Size = new System.Drawing.Size(40, 25);
            this.lblAvailableUnit.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblAvailableUnit.ForeColor = System.Drawing.Color.FromArgb(0, 120, 215);

            // Добавление элементов на панель
            this.pnlInputs.Controls.Add(this.lblPrescribedDosage);
            this.pnlInputs.Controls.Add(this.txtPrescribedDosage);
            this.pnlInputs.Controls.Add(this.lblPrescribedUnit);
            this.pnlInputs.Controls.Add(this.lblAvailableDosage);
            this.pnlInputs.Controls.Add(this.txtAvailableDosage);
            this.pnlInputs.Controls.Add(this.lblAvailableUnit);

            // btnCalculate
            this.btnCalculate.Text = "Рассчитать новую дозировку";
            this.btnCalculate.Location = new System.Drawing.Point(150, 320);
            this.btnCalculate.Size = new System.Drawing.Size(500, 50);
            this.btnCalculate.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnCalculate.BackColor = System.Drawing.Color.FromArgb(0, 120, 215);
            this.btnCalculate.ForeColor = System.Drawing.Color.White;
            this.btnCalculate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCalculate.FlatAppearance.BorderSize = 0;
            this.btnCalculate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCalculate.Click += new System.EventHandler(this.btnCalculate_Click);

            // Добавление элементов на форму
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblDescription);
            this.Controls.Add(this.pnlInputs);
            this.Controls.Add(this.btnCalculate);

            // Базовые элементы добавляются в BaseCalculationForm
            // Они будут добавлены через base.InitializeBaseComponents()

            this.pnlInputs.ResumeLayout(false);
            this.pnlInputs.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}