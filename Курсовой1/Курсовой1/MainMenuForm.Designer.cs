namespace DrugDosageCalculator
{
    partial class MainMenuForm
    {
        private System.ComponentModel.IContainer components = null;

        // Основные элементы
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlMain;

        // GroupBox для Таблеток
        private System.Windows.Forms.GroupBox gbTablets;
        private System.Windows.Forms.Button btnTabletsDosageRecalculation;
        private System.Windows.Forms.Button btnTabletsWeightBased;
        private System.Windows.Forms.Button btnTabletsCourse;

        // GroupBox для Жидкости
        private System.Windows.Forms.GroupBox gbLiquid;
        private System.Windows.Forms.Button btnLiquidConcentrationRecalculation;
        private System.Windows.Forms.Button btnLiquidWeightBased;
        private System.Windows.Forms.Button btnLiquidDropsToMl;

        // GroupBox для Порошка
        private System.Windows.Forms.GroupBox gbPowder;
        private System.Windows.Forms.Button btnPowderDilutionRecalculation;
        private System.Windows.Forms.Button btnPowderSolutionPreparation;
        private System.Windows.Forms.Button btnPowderReadySolutionDose;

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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainMenuForm));
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlMain = new System.Windows.Forms.Panel();
            this.gbTablets = new System.Windows.Forms.GroupBox();
            this.btnTabletsDosageRecalculation = new System.Windows.Forms.Button();
            this.btnTabletsWeightBased = new System.Windows.Forms.Button();
            this.btnTabletsCourse = new System.Windows.Forms.Button();
            this.gbLiquid = new System.Windows.Forms.GroupBox();
            this.btnLiquidConcentrationRecalculation = new System.Windows.Forms.Button();
            this.btnLiquidWeightBased = new System.Windows.Forms.Button();
            this.btnLiquidDropsToMl = new System.Windows.Forms.Button();
            this.gbPowder = new System.Windows.Forms.GroupBox();
            this.btnPowderDilutionRecalculation = new System.Windows.Forms.Button();
            this.btnPowderSolutionPreparation = new System.Windows.Forms.Button();
            this.btnPowderReadySolutionDose = new System.Windows.Forms.Button();
            this.gbTablets.SuspendLayout();
            this.gbLiquid.SuspendLayout();
            this.gbPowder.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(215)))));
            this.lblTitle.Location = new System.Drawing.Point(30, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(1140, 50);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "🏥 КАЛЬКУЛЯТОР ДОЗИРОВКИ ЛЕКАРСТВ";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlMain
            // 
            this.pnlMain.BackColor = System.Drawing.Color.Transparent;
            this.pnlMain.Location = new System.Drawing.Point(30, 80);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(1140, 590);
            this.pnlMain.TabIndex = 0;
            // 
            // gbTablets
            // 
            this.gbTablets.BackColor = System.Drawing.Color.White;
            this.gbTablets.Controls.Add(this.btnTabletsDosageRecalculation);
            this.gbTablets.Controls.Add(this.btnTabletsWeightBased);
            this.gbTablets.Controls.Add(this.btnTabletsCourse);
            this.gbTablets.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.gbTablets.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(215)))));
            this.gbTablets.Location = new System.Drawing.Point(30, 80);
            this.gbTablets.Name = "gbTablets";
            this.gbTablets.Size = new System.Drawing.Size(350, 280);
            this.gbTablets.TabIndex = 1;
            this.gbTablets.TabStop = false;
            this.gbTablets.Text = " 💊 ТАБЛЕТКИ ";
            // 
            // btnTabletsDosageRecalculation
            // 
            this.btnTabletsDosageRecalculation.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(215)))));
            this.btnTabletsDosageRecalculation.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTabletsDosageRecalculation.FlatAppearance.BorderSize = 0;
            this.btnTabletsDosageRecalculation.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTabletsDosageRecalculation.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnTabletsDosageRecalculation.ForeColor = System.Drawing.Color.White;
            this.btnTabletsDosageRecalculation.Location = new System.Drawing.Point(20, 50);
            this.btnTabletsDosageRecalculation.Name = "btnTabletsDosageRecalculation";
            this.btnTabletsDosageRecalculation.Size = new System.Drawing.Size(310, 60);
            this.btnTabletsDosageRecalculation.TabIndex = 0;
            this.btnTabletsDosageRecalculation.Text = "📊 Перерасчет дозировки";
            this.btnTabletsDosageRecalculation.UseVisualStyleBackColor = false;
            this.btnTabletsDosageRecalculation.Click += new System.EventHandler(this.btnTabletsDosageRecalculation_Click);
            // 
            // btnTabletsWeightBased
            // 
            this.btnTabletsWeightBased.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(136)))));
            this.btnTabletsWeightBased.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTabletsWeightBased.FlatAppearance.BorderSize = 0;
            this.btnTabletsWeightBased.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTabletsWeightBased.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnTabletsWeightBased.ForeColor = System.Drawing.Color.White;
            this.btnTabletsWeightBased.Location = new System.Drawing.Point(20, 120);
            this.btnTabletsWeightBased.Name = "btnTabletsWeightBased";
            this.btnTabletsWeightBased.Size = new System.Drawing.Size(310, 60);
            this.btnTabletsWeightBased.TabIndex = 1;
            this.btnTabletsWeightBased.Text = "⚖️ Расчет по весу пациента";
            this.btnTabletsWeightBased.UseVisualStyleBackColor = false;
            this.btnTabletsWeightBased.Click += new System.EventHandler(this.btnTabletsWeightBased_Click);
            // 
            // btnTabletsCourse
            // 
            this.btnTabletsCourse.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(87)))), ((int)(((byte)(34)))));
            this.btnTabletsCourse.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTabletsCourse.FlatAppearance.BorderSize = 0;
            this.btnTabletsCourse.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTabletsCourse.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnTabletsCourse.ForeColor = System.Drawing.Color.White;
            this.btnTabletsCourse.Location = new System.Drawing.Point(20, 190);
            this.btnTabletsCourse.Name = "btnTabletsCourse";
            this.btnTabletsCourse.Size = new System.Drawing.Size(310, 60);
            this.btnTabletsCourse.TabIndex = 2;
            this.btnTabletsCourse.Text = "📅 Расчет на курс";
            this.btnTabletsCourse.UseVisualStyleBackColor = false;
            this.btnTabletsCourse.Click += new System.EventHandler(this.btnTabletsCourse_Click);
            // 
            // gbLiquid
            // 
            this.gbLiquid.BackColor = System.Drawing.Color.White;
            this.gbLiquid.Controls.Add(this.btnLiquidConcentrationRecalculation);
            this.gbLiquid.Controls.Add(this.btnLiquidWeightBased);
            this.gbLiquid.Controls.Add(this.btnLiquidDropsToMl);
            this.gbLiquid.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.gbLiquid.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(136)))));
            this.gbLiquid.Location = new System.Drawing.Point(410, 80);
            this.gbLiquid.Name = "gbLiquid";
            this.gbLiquid.Size = new System.Drawing.Size(350, 280);
            this.gbLiquid.TabIndex = 2;
            this.gbLiquid.TabStop = false;
            this.gbLiquid.Text = " 🧪 ЖИДКОСТЬ ";
            // 
            // btnLiquidConcentrationRecalculation
            // 
            this.btnLiquidConcentrationRecalculation.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(136)))));
            this.btnLiquidConcentrationRecalculation.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLiquidConcentrationRecalculation.FlatAppearance.BorderSize = 0;
            this.btnLiquidConcentrationRecalculation.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLiquidConcentrationRecalculation.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnLiquidConcentrationRecalculation.ForeColor = System.Drawing.Color.White;
            this.btnLiquidConcentrationRecalculation.Location = new System.Drawing.Point(20, 50);
            this.btnLiquidConcentrationRecalculation.Name = "btnLiquidConcentrationRecalculation";
            this.btnLiquidConcentrationRecalculation.Size = new System.Drawing.Size(310, 60);
            this.btnLiquidConcentrationRecalculation.TabIndex = 0;
            this.btnLiquidConcentrationRecalculation.Text = "🔄 Перерасчет концентрации";
            this.btnLiquidConcentrationRecalculation.UseVisualStyleBackColor = false;
            this.btnLiquidConcentrationRecalculation.Click += new System.EventHandler(this.btnLiquidConcentrationRecalculation_Click);
            // 
            // btnLiquidWeightBased
            // 
            this.btnLiquidWeightBased.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(81)))), ((int)(((byte)(181)))));
            this.btnLiquidWeightBased.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLiquidWeightBased.FlatAppearance.BorderSize = 0;
            this.btnLiquidWeightBased.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLiquidWeightBased.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnLiquidWeightBased.ForeColor = System.Drawing.Color.White;
            this.btnLiquidWeightBased.Location = new System.Drawing.Point(20, 120);
            this.btnLiquidWeightBased.Name = "btnLiquidWeightBased";
            this.btnLiquidWeightBased.Size = new System.Drawing.Size(310, 60);
            this.btnLiquidWeightBased.TabIndex = 1;
            this.btnLiquidWeightBased.Text = "⚖️ Расчет по весу пациента";
            this.btnLiquidWeightBased.UseVisualStyleBackColor = false;
            this.btnLiquidWeightBased.Click += new System.EventHandler(this.btnLiquidWeightBased_Click);
            // 
            // btnLiquidDropsToMl
            // 
            this.btnLiquidDropsToMl.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(152)))), ((int)(((byte)(0)))));
            this.btnLiquidDropsToMl.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLiquidDropsToMl.FlatAppearance.BorderSize = 0;
            this.btnLiquidDropsToMl.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLiquidDropsToMl.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnLiquidDropsToMl.ForeColor = System.Drawing.Color.White;
            this.btnLiquidDropsToMl.Location = new System.Drawing.Point(20, 190);
            this.btnLiquidDropsToMl.Name = "btnLiquidDropsToMl";
            this.btnLiquidDropsToMl.Size = new System.Drawing.Size(310, 60);
            this.btnLiquidDropsToMl.TabIndex = 2;
            this.btnLiquidDropsToMl.Text = "💧 Капли в мл";
            this.btnLiquidDropsToMl.UseVisualStyleBackColor = false;
            this.btnLiquidDropsToMl.Click += new System.EventHandler(this.btnLiquidDropsToMl_Click);
            // 
            // gbPowder
            // 
            this.gbPowder.BackColor = System.Drawing.Color.White;
            this.gbPowder.Controls.Add(this.btnPowderDilutionRecalculation);
            this.gbPowder.Controls.Add(this.btnPowderSolutionPreparation);
            this.gbPowder.Controls.Add(this.btnPowderReadySolutionDose);
            this.gbPowder.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.gbPowder.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(39)))), ((int)(((byte)(176)))));
            this.gbPowder.Location = new System.Drawing.Point(790, 80);
            this.gbPowder.Name = "gbPowder";
            this.gbPowder.Size = new System.Drawing.Size(350, 280);
            this.gbPowder.TabIndex = 3;
            this.gbPowder.TabStop = false;
            this.gbPowder.Text = " 🧂 ПОРОШОК ";
            // 
            // btnPowderDilutionRecalculation
            // 
            this.btnPowderDilutionRecalculation.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(39)))), ((int)(((byte)(176)))));
            this.btnPowderDilutionRecalculation.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPowderDilutionRecalculation.FlatAppearance.BorderSize = 0;
            this.btnPowderDilutionRecalculation.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPowderDilutionRecalculation.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnPowderDilutionRecalculation.ForeColor = System.Drawing.Color.White;
            this.btnPowderDilutionRecalculation.Location = new System.Drawing.Point(20, 50);
            this.btnPowderDilutionRecalculation.Name = "btnPowderDilutionRecalculation";
            this.btnPowderDilutionRecalculation.Size = new System.Drawing.Size(310, 60);
            this.btnPowderDilutionRecalculation.TabIndex = 0;
            this.btnPowderDilutionRecalculation.Text = "🧪 Перерасчет при разведении";
            this.btnPowderDilutionRecalculation.UseVisualStyleBackColor = false;
            this.btnPowderDilutionRecalculation.Click += new System.EventHandler(this.btnPowderDilutionRecalculation_Click);
            // 
            // btnPowderSolutionPreparation
            // 
            this.btnPowderSolutionPreparation.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(30)))), ((int)(((byte)(99)))));
            this.btnPowderSolutionPreparation.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPowderSolutionPreparation.FlatAppearance.BorderSize = 0;
            this.btnPowderSolutionPreparation.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPowderSolutionPreparation.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnPowderSolutionPreparation.ForeColor = System.Drawing.Color.White;
            this.btnPowderSolutionPreparation.Location = new System.Drawing.Point(20, 120);
            this.btnPowderSolutionPreparation.Name = "btnPowderSolutionPreparation";
            this.btnPowderSolutionPreparation.Size = new System.Drawing.Size(310, 60);
            this.btnPowderSolutionPreparation.TabIndex = 1;
            this.btnPowderSolutionPreparation.Text = "⚗️ Приготовление раствора";
            this.btnPowderSolutionPreparation.UseVisualStyleBackColor = false;
            this.btnPowderSolutionPreparation.Click += new System.EventHandler(this.btnPowderSolutionPreparation_Click);
            // 
            // btnPowderReadySolutionDose
            // 
            this.btnPowderReadySolutionDose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(175)))), ((int)(((byte)(80)))));
            this.btnPowderReadySolutionDose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPowderReadySolutionDose.FlatAppearance.BorderSize = 0;
            this.btnPowderReadySolutionDose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPowderReadySolutionDose.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnPowderReadySolutionDose.ForeColor = System.Drawing.Color.White;
            this.btnPowderReadySolutionDose.Location = new System.Drawing.Point(20, 190);
            this.btnPowderReadySolutionDose.Name = "btnPowderReadySolutionDose";
            this.btnPowderReadySolutionDose.Size = new System.Drawing.Size(310, 60);
            this.btnPowderReadySolutionDose.TabIndex = 2;
            this.btnPowderReadySolutionDose.Text = "💊 Расчет дозы из раствора";
            this.btnPowderReadySolutionDose.UseVisualStyleBackColor = false;
            this.btnPowderReadySolutionDose.Click += new System.EventHandler(this.btnPowderReadySolutionDose_Click);
            // 
            // MainMenuForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.ClientSize = new System.Drawing.Size(1200, 471);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.gbTablets);
            this.Controls.Add(this.gbLiquid);
            this.Controls.Add(this.gbPowder);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "MainMenuForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Калькулятор дозировки лекарств - Главное меню";
            this.gbTablets.ResumeLayout(false);
            this.gbLiquid.ResumeLayout(false);
            this.gbPowder.ResumeLayout(false);
            this.ResumeLayout(false);

        }
    }
}