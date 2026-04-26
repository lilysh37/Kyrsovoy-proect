namespace DrugDosageCalculator
{
    partial class TabletsWeightBasedForm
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
        private System.Windows.Forms.Label lblTabletDosage;
        private System.Windows.Forms.TextBox txtTabletDosage;
        private System.Windows.Forms.Label lblTabletUnit;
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
            this.lblPatientWeight = new System.Windows.Forms.Label();
            this.txtPatientWeight = new System.Windows.Forms.TextBox();
            this.lblWeightUnit = new System.Windows.Forms.Label();
            this.lblDosagePerKg = new System.Windows.Forms.Label();
            this.txtDosagePerKg = new System.Windows.Forms.TextBox();
            this.lblDosageUnit = new System.Windows.Forms.Label();
            this.lblTabletDosage = new System.Windows.Forms.Label();
            this.txtTabletDosage = new System.Windows.Forms.TextBox();
            this.lblTabletUnit = new System.Windows.Forms.Label();
            this.btnCalculate = new System.Windows.Forms.Button();
            this.pnlInputs.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnSave
            // 
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.Location = new System.Drawing.Point(20, 621);
            this.btnSave.Size = new System.Drawing.Size(220, 40);
            // 
            // btnClear
            // 
            this.btnClear.FlatAppearance.BorderSize = 0;
            this.btnClear.Location = new System.Drawing.Point(246, 621);
            this.btnClear.Size = new System.Drawing.Size(169, 40);
            // 
            // btnBack
            // 
            this.btnBack.FlatAppearance.BorderSize = 0;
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
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(136)))));
            this.lblTitle.Location = new System.Drawing.Point(30, 70);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(740, 40);
            this.lblTitle.TabIndex = 5;
            this.lblTitle.Text = "⚖️ РАСЧЕТ ДОЗИРОВКИ ТАБЛЕТОК ПО ВЕСУ ПАЦИЕНТА";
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
            this.lblDescription.Text = "Рассчитайте необходимое количество таблеток с учетом веса пациента\nи рекомендован" +
    "ной дозировки на килограмм веса.";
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
            this.pnlInputs.Controls.Add(this.lblTabletDosage);
            this.pnlInputs.Controls.Add(this.txtTabletDosage);
            this.pnlInputs.Controls.Add(this.lblTabletUnit);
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
            this.lblWeightUnit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(136)))));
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
            this.lblDosageUnit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(136)))));
            this.lblDosageUnit.Location = new System.Drawing.Point(350, 65);
            this.lblDosageUnit.Name = "lblDosageUnit";
            this.lblDosageUnit.Size = new System.Drawing.Size(66, 25);
            this.lblDosageUnit.TabIndex = 5;
            this.lblDosageUnit.Text = "мг/кг";
            // 
            // lblTabletDosage
            // 
            this.lblTabletDosage.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblTabletDosage.Location = new System.Drawing.Point(30, 105);
            this.lblTabletDosage.Name = "lblTabletDosage";
            this.lblTabletDosage.Size = new System.Drawing.Size(150, 25);
            this.lblTabletDosage.TabIndex = 6;
            this.lblTabletDosage.Text = "Дозировка таблетки (мг):";
            // 
            // txtTabletDosage
            // 
            this.txtTabletDosage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTabletDosage.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtTabletDosage.Location = new System.Drawing.Point(190, 102);
            this.txtTabletDosage.Name = "txtTabletDosage";
            this.txtTabletDosage.Size = new System.Drawing.Size(150, 30);
            this.txtTabletDosage.TabIndex = 7;
            // 
            // lblTabletUnit
            // 
            this.lblTabletUnit.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTabletUnit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(136)))));
            this.lblTabletUnit.Location = new System.Drawing.Point(350, 105);
            this.lblTabletUnit.Name = "lblTabletUnit";
            this.lblTabletUnit.Size = new System.Drawing.Size(40, 25);
            this.lblTabletUnit.TabIndex = 8;
            this.lblTabletUnit.Text = "мг";
            // 
            // btnCalculate
            // 
            this.btnCalculate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(136)))));
            this.btnCalculate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCalculate.FlatAppearance.BorderSize = 0;
            this.btnCalculate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCalculate.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnCalculate.ForeColor = System.Drawing.Color.White;
            this.btnCalculate.Location = new System.Drawing.Point(150, 380);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(500, 50);
            this.btnCalculate.TabIndex = 8;
            this.btnCalculate.Text = "Рассчитать дозировку";
            this.btnCalculate.UseVisualStyleBackColor = false;
            this.btnCalculate.Click += new System.EventHandler(this.btnCalculate_Click);
            // 
            // TabletsWeightBasedForm
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.ClientSize = new System.Drawing.Size(800, 676);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblDescription);
            this.Controls.Add(this.pnlInputs);
            this.Controls.Add(this.btnCalculate);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "TabletsWeightBasedForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Таблетки - Расчет по весу пациента";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.BaseForm_FormClosing);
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