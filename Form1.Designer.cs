namespace AgeCalculatorApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtBirthYear;
        private System.Windows.Forms.TextBox txtCurrentYear;
        private System.Windows.Forms.Button btnCalculate;
        private System.Windows.Forms.Button btnCustomCalculate;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnClearHistory;
        private System.Windows.Forms.ListBox listBoxResults;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.GroupBox groupBoxInput;
        private System.Windows.Forms.GroupBox groupBoxResults;
        private System.Windows.Forms.GroupBox groupBoxHistory;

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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtBirthYear = new System.Windows.Forms.TextBox();
            this.txtCurrentYear = new System.Windows.Forms.TextBox();
            this.btnCalculate = new System.Windows.Forms.Button();
            this.btnCustomCalculate = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnClearHistory = new System.Windows.Forms.Button();
            this.listBoxResults = new System.Windows.Forms.ListBox();
            this.lblResult = new System.Windows.Forms.Label();
            this.groupBoxInput = new System.Windows.Forms.GroupBox();
            this.groupBoxResults = new System.Windows.Forms.GroupBox();
            this.groupBoxHistory = new System.Windows.Forms.GroupBox();
            this.groupBoxInput.SuspendLayout();
            this.groupBoxResults.SuspendLayout();
            this.groupBoxHistory.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(10, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(120, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "Год рождения:";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label2
            // 
            this.label2.Location = new System.Drawing.Point(280, 30);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(100, 25);
            this.label2.TabIndex = 2;
            this.label2.Text = "Текущий год:";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtBirthYear
            // 
            this.txtBirthYear.Location = new System.Drawing.Point(140, 30);
            this.txtBirthYear.Name = "txtBirthYear";
            this.txtBirthYear.Size = new System.Drawing.Size(120, 26);
            this.txtBirthYear.TabIndex = 1;
            this.txtBirthYear.Text = "1990";
            // 
            // txtCurrentYear
            // 
            this.txtCurrentYear.Location = new System.Drawing.Point(390, 30);
            this.txtCurrentYear.Name = "txtCurrentYear";
            this.txtCurrentYear.Size = new System.Drawing.Size(120, 26);
            this.txtCurrentYear.TabIndex = 3;
            this.txtCurrentYear.Text = "2024";
            // 
            // btnCalculate
            // 
            this.btnCalculate.Location = new System.Drawing.Point(20, 30);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(250, 35);
            this.btnCalculate.TabIndex = 0;
            this.btnCalculate.Text = "Рассчитать для 1990 и 2005 годов";
            this.btnCalculate.UseVisualStyleBackColor = true;
            this.btnCalculate.Click += new System.EventHandler(this.btnCalculate_Click);
            // 
            // btnCustomCalculate
            // 
            this.btnCustomCalculate.Location = new System.Drawing.Point(140, 70);
            this.btnCustomCalculate.Name = "btnCustomCalculate";
            this.btnCustomCalculate.Size = new System.Drawing.Size(150, 35);
            this.btnCustomCalculate.TabIndex = 4;
            this.btnCustomCalculate.Text = "Рассчитать возраст";
            this.btnCustomCalculate.UseVisualStyleBackColor = true;
            this.btnCustomCalculate.Click += new System.EventHandler(this.btnCustomCalculate_Click);
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(320, 70);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(100, 35);
            this.btnClear.TabIndex = 5;
            this.btnClear.Text = "Очистить";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnClearHistory
            // 
            this.btnClearHistory.Location = new System.Drawing.Point(420, 255);
            this.btnClearHistory.Name = "btnClearHistory";
            this.btnClearHistory.Size = new System.Drawing.Size(140, 30);
            this.btnClearHistory.TabIndex = 1;
            this.btnClearHistory.Text = "Очистить историю";
            this.btnClearHistory.UseVisualStyleBackColor = true;
            this.btnClearHistory.Click += new System.EventHandler(this.btnClearHistory_Click);
            // 
            // listBoxResults
            // 
            this.listBoxResults.BackColor = System.Drawing.Color.Gainsboro;
            this.listBoxResults.Font = new System.Drawing.Font("Consolas", 10F);
            this.listBoxResults.HorizontalScrollbar = true;
            this.listBoxResults.ItemHeight = 20;
            this.listBoxResults.Location = new System.Drawing.Point(10, 25);
            this.listBoxResults.Name = "listBoxResults";
            this.listBoxResults.Size = new System.Drawing.Size(550, 204);
            this.listBoxResults.TabIndex = 0;
            // 
            // lblResult
            // 
            this.lblResult.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.lblResult.Location = new System.Drawing.Point(290, 30);
            this.lblResult.Name = "lblResult";
            this.lblResult.Size = new System.Drawing.Size(260, 45);
            this.lblResult.TabIndex = 1;
            this.lblResult.Text = "Возраст: --";
            this.lblResult.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // groupBoxInput
            // 
            this.groupBoxInput.Controls.Add(this.label1);
            this.groupBoxInput.Controls.Add(this.txtBirthYear);
            this.groupBoxInput.Controls.Add(this.label2);
            this.groupBoxInput.Controls.Add(this.txtCurrentYear);
            this.groupBoxInput.Controls.Add(this.btnCustomCalculate);
            this.groupBoxInput.Controls.Add(this.btnClear);
            this.groupBoxInput.Location = new System.Drawing.Point(12, 12);
            this.groupBoxInput.Name = "groupBoxInput";
            this.groupBoxInput.Size = new System.Drawing.Size(576, 120);
            this.groupBoxInput.TabIndex = 0;
            this.groupBoxInput.TabStop = false;
            this.groupBoxInput.Text = "Ввод данных";
            // 
            // groupBoxResults
            // 
            this.groupBoxResults.Controls.Add(this.btnCalculate);
            this.groupBoxResults.Controls.Add(this.lblResult);
            this.groupBoxResults.Location = new System.Drawing.Point(12, 138);
            this.groupBoxResults.Name = "groupBoxResults";
            this.groupBoxResults.Size = new System.Drawing.Size(576, 100);
            this.groupBoxResults.TabIndex = 1;
            this.groupBoxResults.TabStop = false;
            this.groupBoxResults.Text = "Результат";
            // 
            // groupBoxHistory
            // 
            this.groupBoxHistory.Controls.Add(this.listBoxResults);
            this.groupBoxHistory.Controls.Add(this.btnClearHistory);
            this.groupBoxHistory.Location = new System.Drawing.Point(12, 244);
            this.groupBoxHistory.Name = "groupBoxHistory";
            this.groupBoxHistory.Size = new System.Drawing.Size(576, 294);
            this.groupBoxHistory.TabIndex = 2;
            this.groupBoxHistory.TabStop = false;
            this.groupBoxHistory.Text = "История расчетов";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.RosyBrown;
            this.ClientSize = new System.Drawing.Size(600, 550);
            this.Controls.Add(this.groupBoxInput);
            this.Controls.Add(this.groupBoxResults);
            this.Controls.Add(this.groupBoxHistory);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Калькулятор возраста";
            this.groupBoxInput.ResumeLayout(false);
            this.groupBoxInput.PerformLayout();
            this.groupBoxResults.ResumeLayout(false);
            this.groupBoxHistory.ResumeLayout(false);
            this.ResumeLayout(false);

        }
    }
}
