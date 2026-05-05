namespace DrugDosageCalculator
{
    partial class LiquidWeightBasedForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.Panel pnlInputs;
        private System.Windows.Forms.Label lblPatientWeight;
        private System.Windows.Forms.TextBox txtPatientWeight;
        private System.Windows.Forms.Label lblWeightUnit;
        private System.Windows.Forms.Label lblDosagePerKg;
        private System.Windows.Forms.TextBox txtDosagePerKg;
        private System.Windows.Forms.Label lblDosageUnit;
        private System.Windows.Forms.Label lblConcentration;
        private System.Windows.Forms.TextBox txtConcentration;
        private System.Windows.Forms.Label lblConcentrationUnit;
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LiquidWeightBasedForm));
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblDescription = new System.Windows.Forms.Label();
            this.pnlInputs = new System.Windows.Forms.Panel();
            this.lblPatientWeight = new System.Windows.Forms.Label();
            this.txtPatientWeight = new System.Windows.Forms.TextBox();
            this.lblWeightUnit = new System.Windows.Forms.Label();
            this.lblDosagePerKg = new System.Windows.Forms.Label();
            this.txtDosagePerKg = new System.Windows.Forms.TextBox();
            this.lblDosageUnit = new System.Windows.Forms.Label();
            this.lblConcentration = new System.Windows.Forms.Label();
            this.txtConcentration = new System.Windows.Forms.TextBox();
            this.lblConcentrationUnit = new System.Windows.Forms.Label();
            this.btnCalculate = new System.Windows.Forms.Button();
            this.pnlInputs.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnBack
            // 
            this.btnBack.FlatAppearance.BorderSize = 0;
            // 
            // btnSave
            // 
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.Location = new System.Drawing.Point(20, 621);
            // 
            // btnClear
            // 
            this.btnClear.FlatAppearance.BorderSize = 0;
            this.btnClear.Location = new System.Drawing.Point(246, 621);
            this.btnClear.Size = new System.Drawing.Size(174, 40);
            // 
            // txtResult
            // 
            this.txtResult.Location = new System.Drawing.Point(20, 481);
            // 
            // lblResult
            // 
            this.lblResult.Location = new System.Drawing.Point(20, 441);
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(81)))), ((int)(((byte)(181)))));
            this.lblTitle.Location = new System.Drawing.Point(30, 70);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(740, 40);
            this.lblTitle.TabIndex = 5;
            this.lblTitle.Text = "⚖️ РАСЧЕТ ДОЗИРОВКИ ЖИДКОСТИ ПО ВЕСУ ПАЦИЕНТА";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblDescription
            // 
            this.lblDescription.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblDescription.Location = new System.Drawing.Point(30, 120);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(740, 50);
            this.lblDescription.TabIndex = 6;
            this.lblDescription.Text = "Рассчитайте необходимый объем жидкого препарата в мл\nс учетом веса пациента и кон" +
    "центрации действующего вещества.";
            this.lblDescription.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlInputs
            // 
            this.pnlInputs.BackColor = System.Drawing.Color.White;
            this.pnlInputs.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlInputs.Controls.Add(this.lblPatientWeight);
            this.pnlInputs.Controls.Add(this.txtPatientWeight);
            this.pnlInputs.Controls.Add(this.lblWeightUnit);
            this.pnlInputs.Controls.Add(this.lblDosagePerKg);
            this.pnlInputs.Controls.Add(this.txtDosagePerKg);
            this.pnlInputs.Controls.Add(this.lblDosageUnit);
            this.pnlInputs.Controls.Add(this.lblConcentration);
            this.pnlInputs.Controls.Add(this.txtConcentration);
            this.pnlInputs.Controls.Add(this.lblConcentrationUnit);
            this.pnlInputs.Location = new System.Drawing.Point(150, 180);
            this.pnlInputs.Name = "pnlInputs";
            this.pnlInputs.Size = new System.Drawing.Size(500, 180);
            this.pnlInputs.TabIndex = 7;
            // 
            // lblPatientWeight
            // 
            this.lblPatientWeight.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblPatientWeight.Location = new System.Drawing.Point(30, 25);
            this.lblPatientWeight.Name = "lblPatientWeight";
            this.lblPatientWeight.Size = new System.Drawing.Size(150, 25);
            this.lblPatientWeight.TabIndex = 0;
            this.lblPatientWeight.Text = "Вес пациента:";
            // 
            // txtPatientWeight
            // 
            this.txtPatientWeight.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPatientWeight.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtPatientWeight.Location = new System.Drawing.Point(190, 22);
            this.txtPatientWeight.Name = "txtPatientWeight";
            this.txtPatientWeight.Size = new System.Drawing.Size(150, 30);
            this.txtPatientWeight.TabIndex = 1;
            // 
            // lblWeightUnit
            // 
            this.lblWeightUnit.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblWeightUnit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(81)))), ((int)(((byte)(181)))));
            this.lblWeightUnit.Location = new System.Drawing.Point(350, 25);
            this.lblWeightUnit.Name = "lblWeightUnit";
            this.lblWeightUnit.Size = new System.Drawing.Size(40, 25);
            this.lblWeightUnit.TabIndex = 2;
            this.lblWeightUnit.Text = "кг";
            // 
            // lblDosagePerKg
            // 
            this.lblDosagePerKg.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDosagePerKg.Location = new System.Drawing.Point(30, 65);
            this.lblDosagePerKg.Name = "lblDosagePerKg";
            this.lblDosagePerKg.Size = new System.Drawing.Size(150, 25);
            this.lblDosagePerKg.TabIndex = 3;
            this.lblDosagePerKg.Text = "Дозировка на кг (мг):";
            // 
            // txtDosagePerKg
            // 
            this.txtDosagePerKg.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDosagePerKg.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtDosagePerKg.Location = new System.Drawing.Point(190, 62);
            this.txtDosagePerKg.Name = "txtDosagePerKg";
            this.txtDosagePerKg.Size = new System.Drawing.Size(150, 30);
            this.txtDosagePerKg.TabIndex = 4;
            // 
            // lblDosageUnit
            // 
            this.lblDosageUnit.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblDosageUnit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(81)))), ((int)(((byte)(181)))));
            this.lblDosageUnit.Location = new System.Drawing.Point(350, 65);
            this.lblDosageUnit.Name = "lblDosageUnit";
            this.lblDosageUnit.Size = new System.Drawing.Size(63, 25);
            this.lblDosageUnit.TabIndex = 5;
            this.lblDosageUnit.Text = "мг/кг";
            // 
            // lblConcentration
            // 
            this.lblConcentration.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblConcentration.Location = new System.Drawing.Point(30, 105);
            this.lblConcentration.Name = "lblConcentration";
            this.lblConcentration.Size = new System.Drawing.Size(150, 25);
            this.lblConcentration.TabIndex = 6;
            this.lblConcentration.Text = "Концентрация препарата:";
            // 
            // txtConcentration
            // 
            this.txtConcentration.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtConcentration.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtConcentration.Location = new System.Drawing.Point(190, 102);
            this.txtConcentration.Name = "txtConcentration";
            this.txtConcentration.Size = new System.Drawing.Size(150, 30);
            this.txtConcentration.TabIndex = 7;
            // 
            // lblConcentrationUnit
            // 
            this.lblConcentrationUnit.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblConcentrationUnit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(81)))), ((int)(((byte)(181)))));
            this.lblConcentrationUnit.Location = new System.Drawing.Point(350, 105);
            this.lblConcentrationUnit.Name = "lblConcentrationUnit";
            this.lblConcentrationUnit.Size = new System.Drawing.Size(78, 25);
            this.lblConcentrationUnit.TabIndex = 8;
            this.lblConcentrationUnit.Text = "мг/мл";
            // 
            // btnCalculate
            // 
            this.btnCalculate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(81)))), ((int)(((byte)(181)))));
            this.btnCalculate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCalculate.FlatAppearance.BorderSize = 0;
            this.btnCalculate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCalculate.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnCalculate.ForeColor = System.Drawing.Color.White;
            this.btnCalculate.Location = new System.Drawing.Point(150, 380);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(500, 50);
            this.btnCalculate.TabIndex = 8;
            this.btnCalculate.Text = "Рассчитать объем препарата";
            this.btnCalculate.UseVisualStyleBackColor = false;
            this.btnCalculate.Click += new System.EventHandler(this.btnCalculate_Click);
            // 
            // LiquidWeightBasedForm
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.ClientSize = new System.Drawing.Size(800, 675);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblDescription);
            this.Controls.Add(this.pnlInputs);
            this.Controls.Add(this.btnCalculate);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "LiquidWeightBasedForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Жидкость - Расчет по весу пациента";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.BaseForm_FormClosing);
            this.Load += new System.EventHandler(this.LiquidWeightBasedForm_Load);
            this.Controls.SetChildIndex(this.btnCalculate, 0);
            this.Controls.SetChildIndex(this.pnlInputs, 0);
            this.Controls.SetChildIndex(this.lblDescription, 0);
            this.Controls.SetChildIndex(this.lblTitle, 0);
            this.Controls.SetChildIndex(this.btnClear, 0);
            this.Controls.SetChildIndex(this.btnSave, 0);
            this.Controls.SetChildIndex(this.txtResult, 0);
            this.Controls.SetChildIndex(this.lblResult, 0);
            this.Controls.SetChildIndex(this.btnBack, 0);
            this.pnlInputs.ResumeLayout(false);
            this.pnlInputs.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}