namespace VankovPN_01_03
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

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
            this.txtName = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.numProtein = new System.Windows.Forms.NumericUpDown();
            this.label3 = new System.Windows.Forms.Label();
            this.numCarbs = new System.Windows.Forms.NumericUpDown();
            this.label4 = new System.Windows.Forms.Label();
            this.numFats = new System.Windows.Forms.NumericUpDown();
            this.lblResult = new System.Windows.Forms.Label();
            this.radioQ = new System.Windows.Forms.RadioButton();
            this.radioQp = new System.Windows.Forms.RadioButton();
            this.btnCalculate = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numProtein)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCarbs)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numFats)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(20, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(127, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Название продукта:";
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(153, 25);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(180, 20);
            this.txtName.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(20, 65);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(55, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Белки (г):";
            // 
            // numProtein
            // 
            this.numProtein.DecimalPlaces = 2;
            this.numProtein.Location = new System.Drawing.Point(140, 63);
            this.numProtein.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.numProtein.Name = "numProtein";
            this.numProtein.Size = new System.Drawing.Size(120, 20);
            this.numProtein.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(20, 105);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(75, 13);
            this.label3.TabIndex = 4;
            this.label3.Text = "Углеводы (г):";
            // 
            // numCarbs
            // 
            this.numCarbs.DecimalPlaces = 2;
            this.numCarbs.Location = new System.Drawing.Point(140, 103);
            this.numCarbs.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.numCarbs.Name = "numCarbs";
            this.numCarbs.Size = new System.Drawing.Size(120, 20);
            this.numCarbs.TabIndex = 5;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(20, 145);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(55, 13);
            this.label4.TabIndex = 6;
            this.label4.Text = "Жиры (г):";
            // 
            // numFats
            // 
            this.numFats.DecimalPlaces = 2;
            this.numFats.Location = new System.Drawing.Point(140, 143);
            this.numFats.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.numFats.Name = "numFats";
            this.numFats.Size = new System.Drawing.Size(120, 20);
            this.numFats.TabIndex = 7;
            // 
            // lblResult
            // 
            this.lblResult.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.lblResult.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblResult.Location = new System.Drawing.Point(23, 248);
            this.lblResult.Name = "lblResult";
            this.lblResult.Size = new System.Drawing.Size(400, 60);
            this.lblResult.TabIndex = 10;
            this.lblResult.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // radioQ
            // 
            this.radioQ.AutoSize = true;
            this.radioQ.Checked = true;
            this.radioQ.Location = new System.Drawing.Point(23, 180);
            this.radioQ.Name = "radioQ";
            this.radioQ.Size = new System.Drawing.Size(94, 17);
            this.radioQ.TabIndex = 11;
            this.radioQ.TabStop = true;
            this.radioQ.Text = "Рассчитать Q";
            this.radioQ.UseVisualStyleBackColor = true;
            this.radioQ.CheckedChanged += new System.EventHandler(this.radioQ_CheckedChanged);
            // 
            // radioQp
            // 
            this.radioQp.AutoSize = true;
            this.radioQp.Location = new System.Drawing.Point(23, 203);
            this.radioQp.Name = "radioQp";
            this.radioQp.Size = new System.Drawing.Size(100, 17);
            this.radioQp.TabIndex = 12;
            this.radioQp.Text = "Рассчитать Qp";
            this.radioQp.UseVisualStyleBackColor = true;
            this.radioQp.CheckedChanged += new System.EventHandler(this.radioQp_CheckedChanged);
            // 
            // btnCalculate
            // 
            this.btnCalculate.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.btnCalculate.Location = new System.Drawing.Point(150, 180);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(140, 40);
            this.btnCalculate.TabIndex = 13;
            this.btnCalculate.Text = "Рассчитать";
            this.btnCalculate.UseVisualStyleBackColor = false;
            this.btnCalculate.Click += new System.EventHandler(this.btnCalculate_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(476, 322);
            this.Controls.Add(this.btnCalculate);
            this.Controls.Add(this.radioQp);
            this.Controls.Add(this.radioQ);
            this.Controls.Add(this.lblResult);
            this.Controls.Add(this.numFats);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.numCarbs);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.numProtein);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Качество продуктов";
            ((System.ComponentModel.ISupportInitialize)(this.numProtein)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCarbs)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numFats)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown numProtein;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown numCarbs;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.NumericUpDown numFats;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.RadioButton radioQ;
        private System.Windows.Forms.RadioButton radioQp;
        private System.Windows.Forms.Button btnCalculate;
    }
}