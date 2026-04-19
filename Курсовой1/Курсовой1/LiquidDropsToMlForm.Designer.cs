namespace DrugDosageCalculator
{
    partial class LiquidDropsToMlForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.Panel pnlInputs;
        private System.Windows.Forms.Label lblDrops;
        private System.Windows.Forms.TextBox txtDrops;
        private System.Windows.Forms.Label lblDropsUnit;
        private System.Windows.Forms.Button btnCalculate;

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
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblDescription = new System.Windows.Forms.Label();
            this.pnlInputs = new System.Windows.Forms.Panel();
            this.lblDrops = new System.Windows.Forms.Label();
            this.txtDrops = new System.Windows.Forms.TextBox();
            this.lblDropsUnit = new System.Windows.Forms.Label();
            this.btnCalculate = new System.Windows.Forms.Button();
            this.pnlInputs.SuspendLayout();
            this.SuspendLayout();

            // Form settings
            this.ClientSize = new System.Drawing.Size(800, 650);
            this.Text = "Жидкость - Капли в мл";
            this.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.BaseForm_FormClosing);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);

            // lblTitle
            this.lblTitle.Text = "💧 ПЕРЕВОД КАПЕЛЬ В МИЛЛИЛИТРЫ";
            this.lblTitle.Location = new System.Drawing.Point(30, 70);
            this.lblTitle.Size = new System.Drawing.Size(740, 40);
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(255, 152, 0);
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // lblDescription
            this.lblDescription.Text = "Узнайте, сколько миллилитров содержится в указанном количестве капель\n" +
                                      "для разных типов жидкостей.";
            this.lblDescription.Location = new System.Drawing.Point(30, 120);
            this.lblDescription.Size = new System.Drawing.Size(740, 50);
            this.lblDescription.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblDescription.ForeColor = System.Drawing.Color.FromArgb(80, 80, 80);
            this.lblDescription.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // pnlInputs
            this.pnlInputs.Location = new System.Drawing.Point(150, 180);
            this.pnlInputs.Size = new System.Drawing.Size(500, 100);
            this.pnlInputs.BackColor = System.Drawing.Color.White;
            this.pnlInputs.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            // lblDrops
            this.lblDrops.Text = "Количество капель:";
            this.lblDrops.Location = new System.Drawing.Point(100, 35);
            this.lblDrops.Size = new System.Drawing.Size(150, 25);
            this.lblDrops.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);

            // txtDrops
            this.txtDrops.Location = new System.Drawing.Point(260, 32);
            this.txtDrops.Size = new System.Drawing.Size(100, 27);
            this.txtDrops.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtDrops.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            // lblDropsUnit
            this.lblDropsUnit.Text = "кап";
            this.lblDropsUnit.Location = new System.Drawing.Point(370, 35);
            this.lblDropsUnit.Size = new System.Drawing.Size(40, 25);
            this.lblDropsUnit.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblDropsUnit.ForeColor = System.Drawing.Color.FromArgb(255, 152, 0);

            // Добавление элементов на панель
            this.pnlInputs.Controls.Add(this.lblDrops);
            this.pnlInputs.Controls.Add(this.txtDrops);
            this.pnlInputs.Controls.Add(this.lblDropsUnit);

            // btnCalculate
            this.btnCalculate.Text = "Перевести в миллилитры";
            this.btnCalculate.Location = new System.Drawing.Point(150, 300);
            this.btnCalculate.Size = new System.Drawing.Size(500, 50);
            this.btnCalculate.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnCalculate.BackColor = System.Drawing.Color.FromArgb(255, 152, 0);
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

            this.pnlInputs.ResumeLayout(false);
            this.pnlInputs.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}