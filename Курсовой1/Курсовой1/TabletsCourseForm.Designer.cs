namespace DrugDosageCalculator
{
    partial class TabletsCourseForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.Panel pnlInputs;
        private System.Windows.Forms.Label lblCourseDays;
        private System.Windows.Forms.TextBox txtCourseDays;
        private System.Windows.Forms.Label lblDaysUnit;
        private System.Windows.Forms.Label lblTabletsPerDay;
        private System.Windows.Forms.TextBox txtTabletsPerDay;
        private System.Windows.Forms.Label lblTabletsPerDayUnit;
        private System.Windows.Forms.Label lblTabletsPerPackage;
        private System.Windows.Forms.TextBox txtTabletsPerPackage;
        private System.Windows.Forms.Label lblTabletsPerPackageUnit;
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
            this.lblCourseDays = new System.Windows.Forms.Label();
            this.txtCourseDays = new System.Windows.Forms.TextBox();
            this.lblDaysUnit = new System.Windows.Forms.Label();
            this.lblTabletsPerDay = new System.Windows.Forms.Label();
            this.txtTabletsPerDay = new System.Windows.Forms.TextBox();
            this.lblTabletsPerDayUnit = new System.Windows.Forms.Label();
            this.lblTabletsPerPackage = new System.Windows.Forms.Label();
            this.txtTabletsPerPackage = new System.Windows.Forms.TextBox();
            this.lblTabletsPerPackageUnit = new System.Windows.Forms.Label();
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
            this.btnSave.Location = new System.Drawing.Point(15, 617);
            this.btnSave.Size = new System.Drawing.Size(225, 40);
            // 
            // btnClear
            // 
            this.btnClear.FlatAppearance.BorderSize = 0;
            this.btnClear.Location = new System.Drawing.Point(246, 617);
            this.btnClear.Size = new System.Drawing.Size(165, 40);
            // 
            // txtResult
            // 
            this.txtResult.Location = new System.Drawing.Point(20, 477);
            this.txtResult.Size = new System.Drawing.Size(735, 120);
            // 
            // lblResult
            // 
            this.lblResult.Location = new System.Drawing.Point(15, 437);
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(87)))), ((int)(((byte)(34)))));
            this.lblTitle.Location = new System.Drawing.Point(30, 70);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(740, 40);
            this.lblTitle.TabIndex = 5;
            this.lblTitle.Text = "📅 РАСЧЕТ КУРСА ТАБЛЕТОК";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblDescription
            // 
            this.lblDescription.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblDescription.Location = new System.Drawing.Point(30, 120);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(740, 30);
            this.lblDescription.TabIndex = 6;
            this.lblDescription.Text = "Рассчитайте необходимое количество упаковок таблеток на весь курс лечения.";
            this.lblDescription.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlInputs
            // 
            this.pnlInputs.BackColor = System.Drawing.Color.White;
            this.pnlInputs.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlInputs.Controls.Add(this.lblCourseDays);
            this.pnlInputs.Controls.Add(this.txtCourseDays);
            this.pnlInputs.Controls.Add(this.lblDaysUnit);
            this.pnlInputs.Controls.Add(this.lblTabletsPerDay);
            this.pnlInputs.Controls.Add(this.txtTabletsPerDay);
            this.pnlInputs.Controls.Add(this.lblTabletsPerDayUnit);
            this.pnlInputs.Controls.Add(this.lblTabletsPerPackage);
            this.pnlInputs.Controls.Add(this.txtTabletsPerPackage);
            this.pnlInputs.Controls.Add(this.lblTabletsPerPackageUnit);
            this.pnlInputs.Location = new System.Drawing.Point(150, 180);
            this.pnlInputs.Name = "pnlInputs";
            this.pnlInputs.Size = new System.Drawing.Size(500, 180);
            this.pnlInputs.TabIndex = 7;
            // 
            // lblCourseDays
            // 
            this.lblCourseDays.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblCourseDays.Location = new System.Drawing.Point(30, 25);
            this.lblCourseDays.Name = "lblCourseDays";
            this.lblCourseDays.Size = new System.Drawing.Size(180, 25);
            this.lblCourseDays.TabIndex = 0;
            this.lblCourseDays.Text = "Длительность курса (дни):";
            // 
            // txtCourseDays
            // 
            this.txtCourseDays.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCourseDays.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtCourseDays.Location = new System.Drawing.Point(220, 22);
            this.txtCourseDays.Name = "txtCourseDays";
            this.txtCourseDays.Size = new System.Drawing.Size(150, 30);
            this.txtCourseDays.TabIndex = 1;
            // 
            // lblDaysUnit
            // 
            this.lblDaysUnit.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblDaysUnit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(87)))), ((int)(((byte)(34)))));
            this.lblDaysUnit.Location = new System.Drawing.Point(380, 25);
            this.lblDaysUnit.Name = "lblDaysUnit";
            this.lblDaysUnit.Size = new System.Drawing.Size(40, 25);
            this.lblDaysUnit.TabIndex = 2;
            this.lblDaysUnit.Text = "дн";
            // 
            // lblTabletsPerDay
            // 
            this.lblTabletsPerDay.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblTabletsPerDay.Location = new System.Drawing.Point(30, 65);
            this.lblTabletsPerDay.Name = "lblTabletsPerDay";
            this.lblTabletsPerDay.Size = new System.Drawing.Size(150, 25);
            this.lblTabletsPerDay.TabIndex = 3;
            this.lblTabletsPerDay.Text = "Таблеток в день:";
            // 
            // txtTabletsPerDay
            // 
            this.txtTabletsPerDay.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTabletsPerDay.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtTabletsPerDay.Location = new System.Drawing.Point(220, 62);
            this.txtTabletsPerDay.Name = "txtTabletsPerDay";
            this.txtTabletsPerDay.Size = new System.Drawing.Size(150, 30);
            this.txtTabletsPerDay.TabIndex = 4;
            // 
            // lblTabletsPerDayUnit
            // 
            this.lblTabletsPerDayUnit.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTabletsPerDayUnit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(87)))), ((int)(((byte)(34)))));
            this.lblTabletsPerDayUnit.Location = new System.Drawing.Point(380, 65);
            this.lblTabletsPerDayUnit.Name = "lblTabletsPerDayUnit";
            this.lblTabletsPerDayUnit.Size = new System.Drawing.Size(40, 25);
            this.lblTabletsPerDayUnit.TabIndex = 5;
            this.lblTabletsPerDayUnit.Text = "шт";
            // 
            // lblTabletsPerPackage
            // 
            this.lblTabletsPerPackage.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblTabletsPerPackage.Location = new System.Drawing.Point(30, 105);
            this.lblTabletsPerPackage.Name = "lblTabletsPerPackage";
            this.lblTabletsPerPackage.Size = new System.Drawing.Size(150, 25);
            this.lblTabletsPerPackage.TabIndex = 6;
            this.lblTabletsPerPackage.Text = "Таблеток в упаковке:";
            // 
            // txtTabletsPerPackage
            // 
            this.txtTabletsPerPackage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTabletsPerPackage.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtTabletsPerPackage.Location = new System.Drawing.Point(220, 102);
            this.txtTabletsPerPackage.Name = "txtTabletsPerPackage";
            this.txtTabletsPerPackage.Size = new System.Drawing.Size(150, 30);
            this.txtTabletsPerPackage.TabIndex = 7;
            // 
            // lblTabletsPerPackageUnit
            // 
            this.lblTabletsPerPackageUnit.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTabletsPerPackageUnit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(87)))), ((int)(((byte)(34)))));
            this.lblTabletsPerPackageUnit.Location = new System.Drawing.Point(380, 105);
            this.lblTabletsPerPackageUnit.Name = "lblTabletsPerPackageUnit";
            this.lblTabletsPerPackageUnit.Size = new System.Drawing.Size(68, 25);
            this.lblTabletsPerPackageUnit.TabIndex = 8;
            this.lblTabletsPerPackageUnit.Text = "шт/уп";
            // 
            // btnCalculate
            // 
            this.btnCalculate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(87)))), ((int)(((byte)(34)))));
            this.btnCalculate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCalculate.FlatAppearance.BorderSize = 0;
            this.btnCalculate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCalculate.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnCalculate.ForeColor = System.Drawing.Color.White;
            this.btnCalculate.Location = new System.Drawing.Point(150, 380);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(500, 50);
            this.btnCalculate.TabIndex = 8;
            this.btnCalculate.Text = "Рассчитать количество упаковок";
            this.btnCalculate.UseVisualStyleBackColor = false;
            this.btnCalculate.Click += new System.EventHandler(this.btnCalculate_Click);
            // 
            // TabletsCourseForm
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.ClientSize = new System.Drawing.Size(800, 686);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblDescription);
            this.Controls.Add(this.pnlInputs);
            this.Controls.Add(this.btnCalculate);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "TabletsCourseForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Таблетки - Расчет на курс";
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