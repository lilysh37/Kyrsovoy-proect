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
            this.btnClear.Size = new System.Drawing.Size(168, 40);
            // 
            // lblPrescribedDosage
            // 
            this.lblPrescribedDosage.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblPrescribedDosage.Location = new System.Drawing.Point(30, 20);
            this.lblPrescribedDosage.Name = "lblPrescribedDosage";
            this.lblPrescribedDosage.Size = new System.Drawing.Size(200, 25);
            this.lblPrescribedDosage.TabIndex = 0;
            this.lblPrescribedDosage.Text = "Прописанная дозировка (мг):";
            // 
            // txtPrescribedDosage
            // 
            this.txtPrescribedDosage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPrescribedDosage.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtPrescribedDosage.Location = new System.Drawing.Point(240, 17);
            this.txtPrescribedDosage.Name = "txtPrescribedDosage";
            this.txtPrescribedDosage.Size = new System.Drawing.Size(150, 30);
            this.txtPrescribedDosage.TabIndex = 1;
            // 
            // lblAvailableDosage
            // 
            this.lblAvailableDosage.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblAvailableDosage.Location = new System.Drawing.Point(30, 60);
            this.lblAvailableDosage.Name = "lblAvailableDosage";
            this.lblAvailableDosage.Size = new System.Drawing.Size(200, 25);
            this.lblAvailableDosage.TabIndex = 3;
            this.lblAvailableDosage.Text = "Доступная дозировка (мг):";
            // 
            // txtAvailableDosage
            // 
            this.txtAvailableDosage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAvailableDosage.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtAvailableDosage.Location = new System.Drawing.Point(240, 57);
            this.txtAvailableDosage.Name = "txtAvailableDosage";
            this.txtAvailableDosage.Size = new System.Drawing.Size(150, 30);
            this.txtAvailableDosage.TabIndex = 4;
            // 
            // lblPrescribedUnit
            // 
            this.lblPrescribedUnit.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblPrescribedUnit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(215)))));
            this.lblPrescribedUnit.Location = new System.Drawing.Point(400, 20);
            this.lblPrescribedUnit.Name = "lblPrescribedUnit";
            this.lblPrescribedUnit.Size = new System.Drawing.Size(40, 25);
            this.lblPrescribedUnit.TabIndex = 2;
            this.lblPrescribedUnit.Text = "мг";
            // 
            // lblAvailableUnit
            // 
            this.lblAvailableUnit.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblAvailableUnit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(215)))));
            this.lblAvailableUnit.Location = new System.Drawing.Point(400, 60);
            this.lblAvailableUnit.Name = "lblAvailableUnit";
            this.lblAvailableUnit.Size = new System.Drawing.Size(40, 25);
            this.lblAvailableUnit.TabIndex = 5;
            this.lblAvailableUnit.Text = "мг";
            // 
            // btnCalculate
            // 
            this.btnCalculate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(215)))));
            this.btnCalculate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCalculate.FlatAppearance.BorderSize = 0;
            this.btnCalculate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCalculate.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnCalculate.ForeColor = System.Drawing.Color.White;
            this.btnCalculate.Location = new System.Drawing.Point(150, 320);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(500, 50);
            this.btnCalculate.TabIndex = 8;
            this.btnCalculate.Text = "Рассчитать новую дозировку";
            this.btnCalculate.UseVisualStyleBackColor = false;
            this.btnCalculate.Click += new System.EventHandler(this.btnCalculate_Click);
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(215)))));
            this.lblTitle.Location = new System.Drawing.Point(30, 70);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(740, 40);
            this.lblTitle.TabIndex = 5;
            this.lblTitle.Text = "💊 ПЕРЕРАСЧЕТ ДОЗИРОВКИ ТАБЛЕТОК";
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
            this.lblDescription.Text = "Если препарат с прописанной дозировкой отсутствует в аптеке,\nа есть только с друг" +
    "ой дозировкой, рассчитайте новое количество таблеток.";
            this.lblDescription.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlInputs
            // 
            this.pnlInputs.BackColor = System.Drawing.Color.White;
            this.pnlInputs.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlInputs.Controls.Add(this.lblPrescribedDosage);
            this.pnlInputs.Controls.Add(this.txtPrescribedDosage);
            this.pnlInputs.Controls.Add(this.lblPrescribedUnit);
            this.pnlInputs.Controls.Add(this.lblAvailableDosage);
            this.pnlInputs.Controls.Add(this.txtAvailableDosage);
            this.pnlInputs.Controls.Add(this.lblAvailableUnit);
            this.pnlInputs.Location = new System.Drawing.Point(150, 180);
            this.pnlInputs.Name = "pnlInputs";
            this.pnlInputs.Size = new System.Drawing.Size(500, 120);
            this.pnlInputs.TabIndex = 7;
            // 
            // TabletsDosageRecalculationForm
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.ClientSize = new System.Drawing.Size(800, 650);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblDescription);
            this.Controls.Add(this.pnlInputs);
            this.Controls.Add(this.btnCalculate);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "TabletsDosageRecalculationForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Таблетки - Перерасчет дозировки";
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