namespace DrugDosageCalculator
{
    partial class LiquidConcentrationRecalculationForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.Panel pnlInputs;
        private System.Windows.Forms.Label lblRequiredConcentration;
        private System.Windows.Forms.TextBox txtRequiredConcentration;
        private System.Windows.Forms.Label lblRequiredConcUnit;
        private System.Windows.Forms.Label lblRequiredVolume;
        private System.Windows.Forms.TextBox txtRequiredVolume;
        private System.Windows.Forms.Label lblRequiredVolUnit;
        private System.Windows.Forms.Label lblAvailableConcentration;
        private System.Windows.Forms.TextBox txtAvailableConcentration;
        private System.Windows.Forms.Label lblAvailableConcUnit;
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
            this.lblRequiredConcentration = new System.Windows.Forms.Label();
            this.txtRequiredConcentration = new System.Windows.Forms.TextBox();
            this.lblRequiredConcUnit = new System.Windows.Forms.Label();
            this.lblRequiredVolume = new System.Windows.Forms.Label();
            this.txtRequiredVolume = new System.Windows.Forms.TextBox();
            this.lblRequiredVolUnit = new System.Windows.Forms.Label();
            this.lblAvailableConcentration = new System.Windows.Forms.Label();
            this.txtAvailableConcentration = new System.Windows.Forms.TextBox();
            this.lblAvailableConcUnit = new System.Windows.Forms.Label();
            this.btnCalculate = new System.Windows.Forms.Button();
            this.pnlInputs.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnClear
            // 
            this.btnClear.FlatAppearance.BorderSize = 0;
            this.btnClear.Location = new System.Drawing.Point(246, 621);
            this.btnClear.Size = new System.Drawing.Size(194, 40);
            // 
            // btnBack
            // 
            this.btnBack.FlatAppearance.BorderSize = 0;
            // 
            // btnSave
            // 
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.Location = new System.Drawing.Point(20, 621);
            this.btnSave.Size = new System.Drawing.Size(220, 40);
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
            this.lblTitle.Text = "🧪 ПЕРЕРАСЧЕТ КОНЦЕНТРАЦИИ ЖИДКОСТИ";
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
            this.lblDescription.Text = "Рассчитайте, сколько исходного раствора и растворителя нужно для получения\nтребуе" +
    "мой концентрации и объема.";
            this.lblDescription.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlInputs
            // 
            this.pnlInputs.BackColor = System.Drawing.Color.White;
            this.pnlInputs.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlInputs.Controls.Add(this.lblRequiredConcentration);
            this.pnlInputs.Controls.Add(this.txtRequiredConcentration);
            this.pnlInputs.Controls.Add(this.lblRequiredConcUnit);
            this.pnlInputs.Controls.Add(this.lblRequiredVolume);
            this.pnlInputs.Controls.Add(this.txtRequiredVolume);
            this.pnlInputs.Controls.Add(this.lblRequiredVolUnit);
            this.pnlInputs.Controls.Add(this.lblAvailableConcentration);
            this.pnlInputs.Controls.Add(this.txtAvailableConcentration);
            this.pnlInputs.Controls.Add(this.lblAvailableConcUnit);
            this.pnlInputs.Location = new System.Drawing.Point(150, 180);
            this.pnlInputs.Name = "pnlInputs";
            this.pnlInputs.Size = new System.Drawing.Size(500, 180);
            this.pnlInputs.TabIndex = 7;
            // 
            // lblRequiredConcentration
            // 
            this.lblRequiredConcentration.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblRequiredConcentration.Location = new System.Drawing.Point(30, 25);
            this.lblRequiredConcentration.Name = "lblRequiredConcentration";
            this.lblRequiredConcentration.Size = new System.Drawing.Size(180, 25);
            this.lblRequiredConcentration.TabIndex = 0;
            this.lblRequiredConcentration.Text = "Требуемая концентрация:";
            // 
            // txtRequiredConcentration
            // 
            this.txtRequiredConcentration.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtRequiredConcentration.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtRequiredConcentration.Location = new System.Drawing.Point(220, 22);
            this.txtRequiredConcentration.Name = "txtRequiredConcentration";
            this.txtRequiredConcentration.Size = new System.Drawing.Size(150, 30);
            this.txtRequiredConcentration.TabIndex = 1;
            // 
            // lblRequiredConcUnit
            // 
            this.lblRequiredConcUnit.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblRequiredConcUnit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(136)))));
            this.lblRequiredConcUnit.Location = new System.Drawing.Point(380, 25);
            this.lblRequiredConcUnit.Name = "lblRequiredConcUnit";
            this.lblRequiredConcUnit.Size = new System.Drawing.Size(40, 25);
            this.lblRequiredConcUnit.TabIndex = 2;
            this.lblRequiredConcUnit.Text = "%";
            // 
            // lblRequiredVolume
            // 
            this.lblRequiredVolume.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblRequiredVolume.Location = new System.Drawing.Point(30, 65);
            this.lblRequiredVolume.Name = "lblRequiredVolume";
            this.lblRequiredVolume.Size = new System.Drawing.Size(150, 25);
            this.lblRequiredVolume.TabIndex = 3;
            this.lblRequiredVolume.Text = "Требуемый объем:";
            // 
            // txtRequiredVolume
            // 
            this.txtRequiredVolume.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtRequiredVolume.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtRequiredVolume.Location = new System.Drawing.Point(220, 62);
            this.txtRequiredVolume.Name = "txtRequiredVolume";
            this.txtRequiredVolume.Size = new System.Drawing.Size(150, 30);
            this.txtRequiredVolume.TabIndex = 4;
            // 
            // lblRequiredVolUnit
            // 
            this.lblRequiredVolUnit.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblRequiredVolUnit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(136)))));
            this.lblRequiredVolUnit.Location = new System.Drawing.Point(380, 65);
            this.lblRequiredVolUnit.Name = "lblRequiredVolUnit";
            this.lblRequiredVolUnit.Size = new System.Drawing.Size(40, 25);
            this.lblRequiredVolUnit.TabIndex = 5;
            this.lblRequiredVolUnit.Text = "мл";
            // 
            // lblAvailableConcentration
            // 
            this.lblAvailableConcentration.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblAvailableConcentration.Location = new System.Drawing.Point(30, 105);
            this.lblAvailableConcentration.Name = "lblAvailableConcentration";
            this.lblAvailableConcentration.Size = new System.Drawing.Size(180, 25);
            this.lblAvailableConcentration.TabIndex = 6;
            this.lblAvailableConcentration.Text = "Исходная концентрация:";
            // 
            // txtAvailableConcentration
            // 
            this.txtAvailableConcentration.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAvailableConcentration.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtAvailableConcentration.Location = new System.Drawing.Point(220, 102);
            this.txtAvailableConcentration.Name = "txtAvailableConcentration";
            this.txtAvailableConcentration.Size = new System.Drawing.Size(150, 30);
            this.txtAvailableConcentration.TabIndex = 7;
            // 
            // lblAvailableConcUnit
            // 
            this.lblAvailableConcUnit.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblAvailableConcUnit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(136)))));
            this.lblAvailableConcUnit.Location = new System.Drawing.Point(380, 105);
            this.lblAvailableConcUnit.Name = "lblAvailableConcUnit";
            this.lblAvailableConcUnit.Size = new System.Drawing.Size(40, 25);
            this.lblAvailableConcUnit.TabIndex = 8;
            this.lblAvailableConcUnit.Text = "%";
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
            this.btnCalculate.Text = "Рассчитать разведение";
            this.btnCalculate.UseVisualStyleBackColor = false;
            this.btnCalculate.Click += new System.EventHandler(this.btnCalculate_Click);
            // 
            // LiquidConcentrationRecalculationForm
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.ClientSize = new System.Drawing.Size(800, 676);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblDescription);
            this.Controls.Add(this.pnlInputs);
            this.Controls.Add(this.btnCalculate);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "LiquidConcentrationRecalculationForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Жидкость - Перерасчет концентрации";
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