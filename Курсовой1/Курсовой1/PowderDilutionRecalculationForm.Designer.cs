namespace DrugDosageCalculator
{
    partial class PowderDilutionRecalculationForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.Panel pnlInputs;
        private System.Windows.Forms.Label lblPowderAmount;
        private System.Windows.Forms.TextBox txtPowderAmount;
        private System.Windows.Forms.Label lblPowderUnit;
        private System.Windows.Forms.Label lblRequiredConcentration;
        private System.Windows.Forms.TextBox txtRequiredConcentration;
        private System.Windows.Forms.Label lblRequiredConcUnit;
        private System.Windows.Forms.Label lblDiluentVolume;
        private System.Windows.Forms.TextBox txtDiluentVolume;
        private System.Windows.Forms.Label lblDiluentUnit;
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
            this.lblPowderAmount = new System.Windows.Forms.Label();
            this.txtPowderAmount = new System.Windows.Forms.TextBox();
            this.lblPowderUnit = new System.Windows.Forms.Label();
            this.lblRequiredConcentration = new System.Windows.Forms.Label();
            this.txtRequiredConcentration = new System.Windows.Forms.TextBox();
            this.lblRequiredConcUnit = new System.Windows.Forms.Label();
            this.lblDiluentVolume = new System.Windows.Forms.Label();
            this.txtDiluentVolume = new System.Windows.Forms.TextBox();
            this.lblDiluentUnit = new System.Windows.Forms.Label();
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
            this.btnSave.Location = new System.Drawing.Point(20, 619);
            this.btnSave.Size = new System.Drawing.Size(220, 40);
            // 
            // btnClear
            // 
            this.btnClear.FlatAppearance.BorderSize = 0;
            this.btnClear.Location = new System.Drawing.Point(246, 618);
            this.btnClear.Size = new System.Drawing.Size(176, 41);
            // 
            // txtResult
            // 
            this.txtResult.Location = new System.Drawing.Point(20, 479);
            // 
            // lblResult
            // 
            this.lblResult.Location = new System.Drawing.Point(20, 439);
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(39)))), ((int)(((byte)(176)))));
            this.lblTitle.Location = new System.Drawing.Point(30, 70);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(740, 40);
            this.lblTitle.TabIndex = 5;
            this.lblTitle.Text = "🧪 ПЕРЕРАСЧЕТ ПРИ РАЗВЕДЕНИИ ПОРОШКА";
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
            this.lblDescription.Text = "Рассчитайте, как получить раствор нужной концентрации\nпри разведении порошка с из" +
    "вестным количеством действующего вещества.";
            this.lblDescription.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlInputs
            // 
            this.pnlInputs.BackColor = System.Drawing.Color.White;
            this.pnlInputs.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlInputs.Controls.Add(this.lblPowderAmount);
            this.pnlInputs.Controls.Add(this.txtPowderAmount);
            this.pnlInputs.Controls.Add(this.lblPowderUnit);
            this.pnlInputs.Controls.Add(this.lblRequiredConcentration);
            this.pnlInputs.Controls.Add(this.txtRequiredConcentration);
            this.pnlInputs.Controls.Add(this.lblRequiredConcUnit);
            this.pnlInputs.Controls.Add(this.lblDiluentVolume);
            this.pnlInputs.Controls.Add(this.txtDiluentVolume);
            this.pnlInputs.Controls.Add(this.lblDiluentUnit);
            this.pnlInputs.Location = new System.Drawing.Point(150, 180);
            this.pnlInputs.Name = "pnlInputs";
            this.pnlInputs.Size = new System.Drawing.Size(500, 180);
            this.pnlInputs.TabIndex = 7;
            // 
            // lblPowderAmount
            // 
            this.lblPowderAmount.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblPowderAmount.Location = new System.Drawing.Point(30, 25);
            this.lblPowderAmount.Name = "lblPowderAmount";
            this.lblPowderAmount.Size = new System.Drawing.Size(150, 25);
            this.lblPowderAmount.TabIndex = 0;
            this.lblPowderAmount.Text = "Количество порошка:";
            // 
            // txtPowderAmount
            // 
            this.txtPowderAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPowderAmount.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtPowderAmount.Location = new System.Drawing.Point(190, 22);
            this.txtPowderAmount.Name = "txtPowderAmount";
            this.txtPowderAmount.Size = new System.Drawing.Size(150, 30);
            this.txtPowderAmount.TabIndex = 1;
            // 
            // lblPowderUnit
            // 
            this.lblPowderUnit.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblPowderUnit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(39)))), ((int)(((byte)(176)))));
            this.lblPowderUnit.Location = new System.Drawing.Point(350, 25);
            this.lblPowderUnit.Name = "lblPowderUnit";
            this.lblPowderUnit.Size = new System.Drawing.Size(40, 25);
            this.lblPowderUnit.TabIndex = 2;
            this.lblPowderUnit.Text = "мг";
            // 
            // lblRequiredConcentration
            // 
            this.lblRequiredConcentration.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblRequiredConcentration.Location = new System.Drawing.Point(30, 65);
            this.lblRequiredConcentration.Name = "lblRequiredConcentration";
            this.lblRequiredConcentration.Size = new System.Drawing.Size(150, 25);
            this.lblRequiredConcentration.TabIndex = 3;
            this.lblRequiredConcentration.Text = "Требуемая концентрация:";
            // 
            // txtRequiredConcentration
            // 
            this.txtRequiredConcentration.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtRequiredConcentration.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtRequiredConcentration.Location = new System.Drawing.Point(190, 62);
            this.txtRequiredConcentration.Name = "txtRequiredConcentration";
            this.txtRequiredConcentration.Size = new System.Drawing.Size(150, 30);
            this.txtRequiredConcentration.TabIndex = 4;
            // 
            // lblRequiredConcUnit
            // 
            this.lblRequiredConcUnit.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblRequiredConcUnit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(39)))), ((int)(((byte)(176)))));
            this.lblRequiredConcUnit.Location = new System.Drawing.Point(350, 65);
            this.lblRequiredConcUnit.Name = "lblRequiredConcUnit";
            this.lblRequiredConcUnit.Size = new System.Drawing.Size(68, 25);
            this.lblRequiredConcUnit.TabIndex = 5;
            this.lblRequiredConcUnit.Text = "мг/мл";
            // 
            // lblDiluentVolume
            // 
            this.lblDiluentVolume.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDiluentVolume.Location = new System.Drawing.Point(30, 105);
            this.lblDiluentVolume.Name = "lblDiluentVolume";
            this.lblDiluentVolume.Size = new System.Drawing.Size(150, 25);
            this.lblDiluentVolume.TabIndex = 6;
            this.lblDiluentVolume.Text = "Объем растворителя:";
            // 
            // txtDiluentVolume
            // 
            this.txtDiluentVolume.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDiluentVolume.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtDiluentVolume.Location = new System.Drawing.Point(190, 102);
            this.txtDiluentVolume.Name = "txtDiluentVolume";
            this.txtDiluentVolume.Size = new System.Drawing.Size(150, 30);
            this.txtDiluentVolume.TabIndex = 7;
            // 
            // lblDiluentUnit
            // 
            this.lblDiluentUnit.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblDiluentUnit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(39)))), ((int)(((byte)(176)))));
            this.lblDiluentUnit.Location = new System.Drawing.Point(350, 105);
            this.lblDiluentUnit.Name = "lblDiluentUnit";
            this.lblDiluentUnit.Size = new System.Drawing.Size(40, 25);
            this.lblDiluentUnit.TabIndex = 8;
            this.lblDiluentUnit.Text = "мл";
            // 
            // btnCalculate
            // 
            this.btnCalculate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(39)))), ((int)(((byte)(176)))));
            this.btnCalculate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCalculate.FlatAppearance.BorderSize = 0;
            this.btnCalculate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCalculate.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnCalculate.ForeColor = System.Drawing.Color.White;
            this.btnCalculate.Location = new System.Drawing.Point(150, 380);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(500, 50);
            this.btnCalculate.TabIndex = 8;
            this.btnCalculate.Text = "Рассчитать разведение";
            this.btnCalculate.UseVisualStyleBackColor = false;
            this.btnCalculate.Click += new System.EventHandler(this.btnCalculate_Click);
            // 
            // PowderDilutionRecalculationForm
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.ClientSize = new System.Drawing.Size(800, 670);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblDescription);
            this.Controls.Add(this.pnlInputs);
            this.Controls.Add(this.btnCalculate);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "PowderDilutionRecalculationForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Порошок - Перерасчет при разведении";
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