namespace DrugDosageCalculator
{
    partial class PowderReadySolutionDoseForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.Panel pnlInputs;
        private System.Windows.Forms.Label lblSolutionConcentration;
        private System.Windows.Forms.TextBox txtSolutionConcentration;
        private System.Windows.Forms.Label lblConcentrationUnit;
        private System.Windows.Forms.Label lblRequiredDose;
        private System.Windows.Forms.TextBox txtRequiredDose;
        private System.Windows.Forms.Label lblDoseUnit;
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
            this.lblSolutionConcentration = new System.Windows.Forms.Label();
            this.txtSolutionConcentration = new System.Windows.Forms.TextBox();
            this.lblConcentrationUnit = new System.Windows.Forms.Label();
            this.lblRequiredDose = new System.Windows.Forms.Label();
            this.txtRequiredDose = new System.Windows.Forms.TextBox();
            this.lblDoseUnit = new System.Windows.Forms.Label();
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
            this.btnSave.Size = new System.Drawing.Size(220, 40);
            // 
            // btnClear
            // 
            this.btnClear.FlatAppearance.BorderSize = 0;
            this.btnClear.Location = new System.Drawing.Point(246, 580);
            this.btnClear.Size = new System.Drawing.Size(170, 40);
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(175)))), ((int)(((byte)(80)))));
            this.lblTitle.Location = new System.Drawing.Point(30, 70);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(740, 40);
            this.lblTitle.TabIndex = 5;
            this.lblTitle.Text = "💊 РАСЧЕТ ДОЗЫ ИЗ ГОТОВОГО РАСТВОРА";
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
            this.lblDescription.Text = "Рассчитайте, какой объем готового раствора нужно отмерить\nдля получения требуемой" +
    " дозы действующего вещества.";
            this.lblDescription.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlInputs
            // 
            this.pnlInputs.BackColor = System.Drawing.Color.White;
            this.pnlInputs.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlInputs.Controls.Add(this.lblSolutionConcentration);
            this.pnlInputs.Controls.Add(this.txtSolutionConcentration);
            this.pnlInputs.Controls.Add(this.lblConcentrationUnit);
            this.pnlInputs.Controls.Add(this.lblRequiredDose);
            this.pnlInputs.Controls.Add(this.txtRequiredDose);
            this.pnlInputs.Controls.Add(this.lblDoseUnit);
            this.pnlInputs.Location = new System.Drawing.Point(150, 180);
            this.pnlInputs.Name = "pnlInputs";
            this.pnlInputs.Size = new System.Drawing.Size(500, 140);
            this.pnlInputs.TabIndex = 7;
            // 
            // lblSolutionConcentration
            // 
            this.lblSolutionConcentration.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSolutionConcentration.Location = new System.Drawing.Point(50, 30);
            this.lblSolutionConcentration.Name = "lblSolutionConcentration";
            this.lblSolutionConcentration.Size = new System.Drawing.Size(170, 25);
            this.lblSolutionConcentration.TabIndex = 0;
            this.lblSolutionConcentration.Text = "Концентрация раствора:";
            // 
            // txtSolutionConcentration
            // 
            this.txtSolutionConcentration.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSolutionConcentration.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSolutionConcentration.Location = new System.Drawing.Point(230, 27);
            this.txtSolutionConcentration.Name = "txtSolutionConcentration";
            this.txtSolutionConcentration.Size = new System.Drawing.Size(150, 30);
            this.txtSolutionConcentration.TabIndex = 1;
            // 
            // lblConcentrationUnit
            // 
            this.lblConcentrationUnit.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblConcentrationUnit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(175)))), ((int)(((byte)(80)))));
            this.lblConcentrationUnit.Location = new System.Drawing.Point(390, 30);
            this.lblConcentrationUnit.Name = "lblConcentrationUnit";
            this.lblConcentrationUnit.Size = new System.Drawing.Size(76, 25);
            this.lblConcentrationUnit.TabIndex = 2;
            this.lblConcentrationUnit.Text = "мг/мл";
            // 
            // lblRequiredDose
            // 
            this.lblRequiredDose.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblRequiredDose.Location = new System.Drawing.Point(50, 70);
            this.lblRequiredDose.Name = "lblRequiredDose";
            this.lblRequiredDose.Size = new System.Drawing.Size(170, 25);
            this.lblRequiredDose.TabIndex = 3;
            this.lblRequiredDose.Text = "Требуемая доза:";
            // 
            // txtRequiredDose
            // 
            this.txtRequiredDose.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtRequiredDose.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtRequiredDose.Location = new System.Drawing.Point(230, 67);
            this.txtRequiredDose.Name = "txtRequiredDose";
            this.txtRequiredDose.Size = new System.Drawing.Size(150, 30);
            this.txtRequiredDose.TabIndex = 4;
            // 
            // lblDoseUnit
            // 
            this.lblDoseUnit.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblDoseUnit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(175)))), ((int)(((byte)(80)))));
            this.lblDoseUnit.Location = new System.Drawing.Point(390, 70);
            this.lblDoseUnit.Name = "lblDoseUnit";
            this.lblDoseUnit.Size = new System.Drawing.Size(40, 25);
            this.lblDoseUnit.TabIndex = 5;
            this.lblDoseUnit.Text = "мг";
            // 
            // btnCalculate
            // 
            this.btnCalculate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(175)))), ((int)(((byte)(80)))));
            this.btnCalculate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCalculate.FlatAppearance.BorderSize = 0;
            this.btnCalculate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCalculate.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnCalculate.ForeColor = System.Drawing.Color.White;
            this.btnCalculate.Location = new System.Drawing.Point(150, 340);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(500, 50);
            this.btnCalculate.TabIndex = 8;
            this.btnCalculate.Text = "Рассчитать объем раствора";
            this.btnCalculate.UseVisualStyleBackColor = false;
            this.btnCalculate.Click += new System.EventHandler(this.btnCalculate_Click);
            // 
            // PowderReadySolutionDoseForm
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.ClientSize = new System.Drawing.Size(800, 650);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblDescription);
            this.Controls.Add(this.pnlInputs);
            this.Controls.Add(this.btnCalculate);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "PowderReadySolutionDoseForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Порошок - Расчет дозы из готового раствора";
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