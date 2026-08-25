namespace EnterpriseAssets
{
    partial class Form4
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.basePanel = new System.Windows.Forms.Panel();
            this.primePriceTextBox = new System.Windows.Forms.TextBox();
            this.primatyPriceLabel = new System.Windows.Forms.Label();
            this.endPriceTextBox = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.currencyComboBox = new System.Windows.Forms.ComboBox();
            this.startPriceTextBox = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.nameTextBox = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.measureTextBox = new System.Windows.Forms.TextBox();
            this.measureLabel = new System.Windows.Forms.Label();
            this.propertyTextBox = new System.Windows.Forms.TextBox();
            this.propertyLabel = new System.Windows.Forms.Label();
            this.adressTextBox = new System.Windows.Forms.TextBox();
            this.adressLabel = new System.Windows.Forms.Label();
            this.cancelButton = new System.Windows.Forms.Button();
            this.okButton = new System.Windows.Forms.Button();
            this.basePanel.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // basePanel
            // 
            this.basePanel.Controls.Add(this.primePriceTextBox);
            this.basePanel.Controls.Add(this.primatyPriceLabel);
            this.basePanel.Controls.Add(this.endPriceTextBox);
            this.basePanel.Controls.Add(this.label5);
            this.basePanel.Controls.Add(this.currencyComboBox);
            this.basePanel.Controls.Add(this.startPriceTextBox);
            this.basePanel.Controls.Add(this.label4);
            this.basePanel.Controls.Add(this.label3);
            this.basePanel.Controls.Add(this.nameTextBox);
            this.basePanel.Controls.Add(this.label1);
            this.basePanel.Location = new System.Drawing.Point(12, 12);
            this.basePanel.Name = "basePanel";
            this.basePanel.Size = new System.Drawing.Size(621, 123);
            this.basePanel.TabIndex = 7;
            // 
            // primePriceTextBox
            // 
            this.primePriceTextBox.Location = new System.Drawing.Point(132, 62);
            this.primePriceTextBox.Name = "primePriceTextBox";
            this.primePriceTextBox.Size = new System.Drawing.Size(173, 20);
            this.primePriceTextBox.TabIndex = 11;
            this.primePriceTextBox.Leave += new System.EventHandler(this.primePriceTextBox_Leave);
            // 
            // primatyPriceLabel
            // 
            this.primatyPriceLabel.AutoSize = true;
            this.primatyPriceLabel.Location = new System.Drawing.Point(3, 65);
            this.primatyPriceLabel.Name = "primatyPriceLabel";
            this.primatyPriceLabel.Size = new System.Drawing.Size(62, 13);
            this.primatyPriceLabel.TabIndex = 10;
            this.primatyPriceLabel.Text = "Стоимость";
            // 
            // endPriceTextBox
            // 
            this.endPriceTextBox.Location = new System.Drawing.Point(441, 36);
            this.endPriceTextBox.Name = "endPriceTextBox";
            this.endPriceTextBox.Size = new System.Drawing.Size(173, 20);
            this.endPriceTextBox.TabIndex = 9;
            this.endPriceTextBox.Leave += new System.EventHandler(this.endPriceTextBox_Leave);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(312, 39);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(123, 13);
            this.label5.TabIndex = 8;
            this.label5.Text = "Остаточная стоимость";
            // 
            // currencyComboBox
            // 
            this.currencyComboBox.FormattingEnabled = true;
            this.currencyComboBox.Location = new System.Drawing.Point(132, 88);
            this.currencyComboBox.Name = "currencyComboBox";
            this.currencyComboBox.Size = new System.Drawing.Size(172, 21);
            this.currencyComboBox.TabIndex = 7;
            this.currencyComboBox.Leave += new System.EventHandler(this.currencyComboBox_Leave);
            // 
            // startPriceTextBox
            // 
            this.startPriceTextBox.Location = new System.Drawing.Point(133, 36);
            this.startPriceTextBox.Name = "startPriceTextBox";
            this.startPriceTextBox.Size = new System.Drawing.Size(173, 20);
            this.startPriceTextBox.TabIndex = 6;
            this.startPriceTextBox.Leave += new System.EventHandler(this.startPriceTextBox_Leave);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(3, 91);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(45, 13);
            this.label4.TabIndex = 5;
            this.label4.Text = "Валюта";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(3, 39);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(119, 13);
            this.label3.TabIndex = 4;
            this.label3.Text = "Начальная стоимость";
            // 
            // nameTextBox
            // 
            this.nameTextBox.Location = new System.Drawing.Point(133, 10);
            this.nameTextBox.Name = "nameTextBox";
            this.nameTextBox.Size = new System.Drawing.Size(481, 20);
            this.nameTextBox.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(3, 13);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(83, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Наименование";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.measureTextBox);
            this.groupBox1.Controls.Add(this.measureLabel);
            this.groupBox1.Controls.Add(this.propertyTextBox);
            this.groupBox1.Controls.Add(this.propertyLabel);
            this.groupBox1.Controls.Add(this.adressTextBox);
            this.groupBox1.Controls.Add(this.adressLabel);
            this.groupBox1.Location = new System.Drawing.Point(12, 141);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(621, 77);
            this.groupBox1.TabIndex = 8;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Объект";
            // 
            // measureTextBox
            // 
            this.measureTextBox.Location = new System.Drawing.Point(441, 19);
            this.measureTextBox.Name = "measureTextBox";
            this.measureTextBox.Size = new System.Drawing.Size(173, 20);
            this.measureTextBox.TabIndex = 13;
            // 
            // measureLabel
            // 
            this.measureLabel.AutoSize = true;
            this.measureLabel.Location = new System.Drawing.Point(312, 22);
            this.measureLabel.Name = "measureLabel";
            this.measureLabel.Size = new System.Drawing.Size(34, 13);
            this.measureLabel.TabIndex = 12;
            this.measureLabel.Text = "Мера";
            // 
            // propertyTextBox
            // 
            this.propertyTextBox.Location = new System.Drawing.Point(131, 19);
            this.propertyTextBox.Name = "propertyTextBox";
            this.propertyTextBox.Size = new System.Drawing.Size(173, 20);
            this.propertyTextBox.TabIndex = 15;
            this.propertyTextBox.Leave += new System.EventHandler(this.proprtyTextBox_Leave);
            // 
            // propertyLabel
            // 
            this.propertyLabel.AutoSize = true;
            this.propertyLabel.Location = new System.Drawing.Point(3, 22);
            this.propertyLabel.Name = "propertyLabel";
            this.propertyLabel.Size = new System.Drawing.Size(55, 13);
            this.propertyLabel.TabIndex = 14;
            this.propertyLabel.Text = "Свойство";
            // 
            // adressTextBox
            // 
            this.adressTextBox.Location = new System.Drawing.Point(131, 45);
            this.adressTextBox.Name = "adressTextBox";
            this.adressTextBox.Size = new System.Drawing.Size(483, 20);
            this.adressTextBox.TabIndex = 13;
            // 
            // adressLabel
            // 
            this.adressLabel.AutoSize = true;
            this.adressLabel.Location = new System.Drawing.Point(3, 48);
            this.adressLabel.Name = "adressLabel";
            this.adressLabel.Size = new System.Drawing.Size(38, 13);
            this.adressLabel.TabIndex = 12;
            this.adressLabel.Text = "Адрес";
            // 
            // cancelButton
            // 
            this.cancelButton.Location = new System.Drawing.Point(558, 224);
            this.cancelButton.Name = "cancelButton";
            this.cancelButton.Size = new System.Drawing.Size(75, 23);
            this.cancelButton.TabIndex = 10;
            this.cancelButton.Text = "Отмена";
            this.cancelButton.UseVisualStyleBackColor = true;
            this.cancelButton.Click += new System.EventHandler(this.cancelButton_Click);
            // 
            // okButton
            // 
            this.okButton.Location = new System.Drawing.Point(477, 224);
            this.okButton.Name = "okButton";
            this.okButton.Size = new System.Drawing.Size(75, 23);
            this.okButton.TabIndex = 9;
            this.okButton.Text = "ОК";
            this.okButton.UseVisualStyleBackColor = true;
            this.okButton.Click += new System.EventHandler(this.okButton_Click);
            // 
            // Form4
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(638, 256);
            this.Controls.Add(this.cancelButton);
            this.Controls.Add(this.okButton);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.basePanel);
            this.Name = "Form4";
            this.Text = "Реальный актив";
            this.basePanel.ResumeLayout(false);
            this.basePanel.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel basePanel;
        internal System.Windows.Forms.ComboBox currencyComboBox;
        private System.Windows.Forms.TextBox startPriceTextBox;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        internal System.Windows.Forms.TextBox nameTextBox;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox primePriceTextBox;
        private System.Windows.Forms.Label primatyPriceLabel;
        private System.Windows.Forms.TextBox endPriceTextBox;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label adressLabel;
        private System.Windows.Forms.TextBox propertyTextBox;
        private System.Windows.Forms.Label propertyLabel;
        private System.Windows.Forms.Label measureLabel;
        private System.Windows.Forms.Button cancelButton;
        private System.Windows.Forms.Button okButton;
        internal System.Windows.Forms.TextBox adressTextBox;
        internal System.Windows.Forms.TextBox measureTextBox;
    }
}