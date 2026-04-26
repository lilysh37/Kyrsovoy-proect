namespace DrugDosageCalculator
{
    partial class PowderSolutionPreparationForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.Panel pnlInputs;
        private System.Windows.Forms.Label lblPowderAmount;
        private System.Windows.Forms.TextBox txtPowderAmount;
        private System.Windows.Forms.Label lblPowderUnit;
        private System.Windows.Forms.Label lblTargetConcentration;
        private System.Windows.Forms.TextBox txtTargetConcentration;
        private System.Windows.Forms.Label lblTargetConcUnit;
        private System.Windows.Forms.Label lblSolutionVolume;
        private System.Windows.Forms.TextBox txtSolutionVolume;
        private System.Windows.Forms.Label lblSolutionUnit;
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
            this.lblTargetConcentration = new System.Windows.Forms.Label();
            this.txtTargetConcentration = new System.Windows.Forms.TextBox();
            this.lblTargetConcUnit = new System.Windows.Forms.Label();
            this.lblSolutionVolume = new System.Windows.Forms.Label();
            this.txtSolutionVolume = new System.Windows.Forms.TextBox();
            this.lblSolutionUnit = new System.Windows.Forms.Label();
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
            this.btnSave.Location = new System.Drawing.Point(20, 620);
            this.btnSave.Size = new System.Drawing.Size(216, 40);
            // 
            // btnClear
            // 
            this.btnClear.FlatAppearance.BorderSize = 0;
            this.btnClear.Location = new System.Drawing.Point(242, 620);
            this.btnClear.Size = new System.Drawing.Size(182, 40);
            // 
            // txtResult
            // 
            this.txtResult.Location = new System.Drawing.Point(20, 480);
            // 
            // lblResult
            // 
            this.lblResult.Location = new System.Drawing.Point(20, 440);
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(30)))), ((int)(((byte)(99)))));
            this.lblTitle.Location = new System.Drawing.Point(30, 70);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(740, 40);
            this.lblTitle.TabIndex = 5;
            this.lblTitle.Text = "⚗️ ПРИГОТОВЛЕНИЕ РАСТВОРА ИЗ ПОРОШКА";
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
            this.lblDescription.Text = "Рассчитайте, как правильно приготовить раствор из порошка\nдля получения нужной ко" +
    "нцентрации действующего вещества.";
            this.lblDescription.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlInputs
            // 
            this.pnlInputs.BackColor = System.Drawing.Color.White;
            this.pnlInputs.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlInputs.Controls.Add(this.lblPowderAmount);
            this.pnlInputs.Controls.Add(this.txtPowderAmount);
            this.pnlInputs.Controls.Add(this.lblPowderUnit);
            this.pnlInputs.Controls.Add(this.lblTargetConcentration);
            this.pnlInputs.Controls.Add(this.txtTargetConcentration);
            this.pnlInputs.Controls.Add(this.lblTargetConcUnit);
            this.pnlInputs.Controls.Add(this.lblSolutionVolume);
            this.pnlInputs.Controls.Add(this.txtSolutionVolume);
            this.pnlInputs.Controls.Add(this.lblSolutionUnit);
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
            this.lblPowderAmount.Size = new System.Drawing.Size(170, 25);
            this.lblPowderAmount.TabIndex = 0;
            this.lblPowderAmount.Text = "Количество порошка (мг):";
            // 
            // txtPowderAmount
            // 
            this.txtPowderAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPowderAmount.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtPowderAmount.Location = new System.Drawing.Point(210, 22);
            this.txtPowderAmount.Name = "txtPowderAmount";
            this.txtPowderAmount.Size = new System.Drawing.Size(150, 30);
            this.txtPowderAmount.TabIndex = 1;
            // 
            // lblPowderUnit
            // 
            this.lblPowderUnit.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblPowderUnit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(30)))), ((int)(((byte)(99)))));
            this.lblPowderUnit.Location = new System.Drawing.Point(370, 25);
            this.lblPowderUnit.Name = "lblPowderUnit";
            this.lblPowderUnit.Size = new System.Drawing.Size(40, 25);
            this.lblPowderUnit.TabIndex = 2;
            this.lblPowderUnit.Text = "мг";
            // 
            // lblTargetConcentration
            // 
            this.lblTargetConcentration.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblTargetConcentration.Location = new System.Drawing.Point(30, 65);
            this.lblTargetConcentration.Name = "lblTargetConcentration";
            this.lblTargetConcentration.Size = new System.Drawing.Size(170, 25);
            this.lblTargetConcentration.TabIndex = 3;
            this.lblTargetConcentration.Text = "Требуемая концентрация:";
            // 
            // txtTargetConcentration
            // 
            this.txtTargetConcentration.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTargetConcentration.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtTargetConcentration.Location = new System.Drawing.Point(210, 62);
            this.txtTargetConcentration.Name = "txtTargetConcentration";
            this.txtTargetConcentration.Size = new System.Drawing.Size(150, 30);
            this.txtTargetConcentration.TabIndex = 4;
            // 
            // lblTargetConcUnit
            // 
            this.lblTargetConcUnit.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTargetConcUnit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(30)))), ((int)(((byte)(99)))));
            this.lblTargetConcUnit.Location = new System.Drawing.Point(370, 65);
            this.lblTargetConcUnit.Name = "lblTargetConcUnit";
            this.lblTargetConcUnit.Size = new System.Drawing.Size(67, 25);
            this.lblTargetConcUnit.TabIndex = 5;
            this.lblTargetConcUnit.Text = "мг/мл";
            // 
            // lblSolutionVolume
            // 
            this.lblSolutionVolume.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSolutionVolume.Location = new System.Drawing.Point(30, 105);
            this.lblSolutionVolume.Name = "lblSolutionVolume";
            this.lblSolutionVolume.Size = new System.Drawing.Size(170, 25);
            this.lblSolutionVolume.TabIndex = 6;
            this.lblSolutionVolume.Text = "Объем готового раствора:";
            // 
            // txtSolutionVolume
            // 
            this.txtSolutionVolume.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSolutionVolume.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSolutionVolume.Location = new System.Drawing.Point(210, 102);
            this.txtSolutionVolume.Name = "txtSolutionVolume";
            this.txtSolutionVolume.Size = new System.Drawing.Size(150, 30);
            this.txtSolutionVolume.TabIndex = 7;
            // 
            // lblSolutionUnit
            // 
            this.lblSolutionUnit.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblSolutionUnit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(30)))), ((int)(((byte)(99)))));
            this.lblSolutionUnit.Location = new System.Drawing.Point(370, 105);
            this.lblSolutionUnit.Name = "lblSolutionUnit";
            this.lblSolutionUnit.Size = new System.Drawing.Size(40, 25);
            this.lblSolutionUnit.TabIndex = 8;
            this.lblSolutionUnit.Text = "мл";
            // 
            // btnCalculate
            // 
            this.btnCalculate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(30)))), ((int)(((byte)(99)))));
            this.btnCalculate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCalculate.FlatAppearance.BorderSize = 0;
            this.btnCalculate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCalculate.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnCalculate.ForeColor = System.Drawing.Color.White;
            this.btnCalculate.Location = new System.Drawing.Point(150, 380);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(500, 50);
            this.btnCalculate.TabIndex = 8;
            this.btnCalculate.Text = "Рассчитать приготовление раствора";
            this.btnCalculate.UseVisualStyleBackColor = false;
            this.btnCalculate.Click += new System.EventHandler(this.btnCalculate_Click);
            // 
            // PowderSolutionPreparationForm
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.ClientSize = new System.Drawing.Size(800, 676);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblDescription);
            this.Controls.Add(this.pnlInputs);
            this.Controls.Add(this.btnCalculate);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "PowderSolutionPreparationForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Порошок - Приготовление раствора";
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