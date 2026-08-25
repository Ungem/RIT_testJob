namespace EnterpriseAssets
{
    partial class Form3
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.nameTextBox = new System.Windows.Forms.TextBox();
            this.moneyTypeComboBox = new System.Windows.Forms.ComboBox();
            this.bankGroupBox = new System.Windows.Forms.GroupBox();
            this.altGroupBox = new System.Windows.Forms.GroupBox();
            this.basePanel = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.amountTextBox = new System.Windows.Forms.TextBox();
            this.currencyComboBox = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.bankNameTextBox = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.accountNumberTextBox = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.paymentTypeTextBox = new System.Windows.Forms.TextBox();
            this.okButton = new System.Windows.Forms.Button();
            this.cancelButton = new System.Windows.Forms.Button();
            this.bankGroupBox.SuspendLayout();
            this.altGroupBox.SuspendLayout();
            this.basePanel.SuspendLayout();
            this.SuspendLayout();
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
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(3, 39);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(124, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Тип денежных средств";
            // 
            // nameTextBox
            // 
            this.nameTextBox.Location = new System.Drawing.Point(133, 10);
            this.nameTextBox.Name = "nameTextBox";
            this.nameTextBox.Size = new System.Drawing.Size(402, 20);
            this.nameTextBox.TabIndex = 2;
            // 
            // moneyTypeComboBox
            // 
            this.moneyTypeComboBox.FormattingEnabled = true;
            this.moneyTypeComboBox.Location = new System.Drawing.Point(133, 36);
            this.moneyTypeComboBox.Name = "moneyTypeComboBox";
            this.moneyTypeComboBox.Size = new System.Drawing.Size(402, 21);
            this.moneyTypeComboBox.TabIndex = 3;
            this.moneyTypeComboBox.SelectedIndexChanged += new System.EventHandler(this.moneyTypeComboBox_SelectedIndexChanged);
            // 
            // bankGroupBox
            // 
            this.bankGroupBox.Controls.Add(this.accountNumberTextBox);
            this.bankGroupBox.Controls.Add(this.label6);
            this.bankGroupBox.Controls.Add(this.bankNameTextBox);
            this.bankGroupBox.Controls.Add(this.label5);
            this.bankGroupBox.Enabled = false;
            this.bankGroupBox.Location = new System.Drawing.Point(12, 118);
            this.bankGroupBox.Name = "bankGroupBox";
            this.bankGroupBox.Size = new System.Drawing.Size(547, 79);
            this.bankGroupBox.TabIndex = 4;
            this.bankGroupBox.TabStop = false;
            this.bankGroupBox.Text = "Банковский счет";
            // 
            // altGroupBox
            // 
            this.altGroupBox.Controls.Add(this.paymentTypeTextBox);
            this.altGroupBox.Controls.Add(this.label7);
            this.altGroupBox.Enabled = false;
            this.altGroupBox.Location = new System.Drawing.Point(12, 203);
            this.altGroupBox.Name = "altGroupBox";
            this.altGroupBox.Size = new System.Drawing.Size(547, 54);
            this.altGroupBox.TabIndex = 5;
            this.altGroupBox.TabStop = false;
            this.altGroupBox.Text = "Другое";
            // 
            // basePanel
            // 
            this.basePanel.Controls.Add(this.currencyComboBox);
            this.basePanel.Controls.Add(this.amountTextBox);
            this.basePanel.Controls.Add(this.label4);
            this.basePanel.Controls.Add(this.label3);
            this.basePanel.Controls.Add(this.nameTextBox);
            this.basePanel.Controls.Add(this.label1);
            this.basePanel.Controls.Add(this.label2);
            this.basePanel.Controls.Add(this.moneyTypeComboBox);
            this.basePanel.Location = new System.Drawing.Point(12, 12);
            this.basePanel.Name = "basePanel";
            this.basePanel.Size = new System.Drawing.Size(547, 100);
            this.basePanel.TabIndex = 6;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(3, 66);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(41, 13);
            this.label3.TabIndex = 4;
            this.label3.Text = "Сумма";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(312, 66);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(45, 13);
            this.label4.TabIndex = 5;
            this.label4.Text = "Валюта";
            // 
            // amountTextBox
            // 
            this.amountTextBox.Location = new System.Drawing.Point(133, 63);
            this.amountTextBox.Name = "amountTextBox";
            this.amountTextBox.Size = new System.Drawing.Size(173, 20);
            this.amountTextBox.TabIndex = 6;
            this.amountTextBox.Leave += new System.EventHandler(this.amountTextBox_Leave);
            // 
            // currencyComboBox
            // 
            this.currencyComboBox.FormattingEnabled = true;
            this.currencyComboBox.Location = new System.Drawing.Point(363, 63);
            this.currencyComboBox.Name = "currencyComboBox";
            this.currencyComboBox.Size = new System.Drawing.Size(172, 21);
            this.currencyComboBox.TabIndex = 7;
            this.currencyComboBox.SelectedIndexChanged += new System.EventHandler(this.currencyComboBox_SelectedIndexChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(6, 22);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(56, 13);
            this.label5.TabIndex = 0;
            this.label5.Text = "Имя банк";
            // 
            // bankNameTextBox
            // 
            this.bankNameTextBox.Location = new System.Drawing.Point(99, 19);
            this.bankNameTextBox.Name = "bankNameTextBox";
            this.bankNameTextBox.Size = new System.Drawing.Size(436, 20);
            this.bankNameTextBox.TabIndex = 1;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(6, 45);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(72, 13);
            this.label6.TabIndex = 2;
            this.label6.Text = "Номер счета";
            // 
            // accountNumberTextBox
            // 
            this.accountNumberTextBox.Location = new System.Drawing.Point(99, 45);
            this.accountNumberTextBox.Name = "accountNumberTextBox";
            this.accountNumberTextBox.Size = new System.Drawing.Size(436, 20);
            this.accountNumberTextBox.TabIndex = 3;
            this.accountNumberTextBox.Leave += new System.EventHandler(this.accountNumberTextBox_Leave);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(9, 20);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(84, 13);
            this.label7.TabIndex = 0;
            this.label7.Text = "Способ оплаты";
            // 
            // paymentTypeTextBox
            // 
            this.paymentTypeTextBox.Location = new System.Drawing.Point(99, 17);
            this.paymentTypeTextBox.Name = "paymentTypeTextBox";
            this.paymentTypeTextBox.Size = new System.Drawing.Size(436, 20);
            this.paymentTypeTextBox.TabIndex = 1;
            // 
            // okButton
            // 
            this.okButton.Location = new System.Drawing.Point(403, 263);
            this.okButton.Name = "okButton";
            this.okButton.Size = new System.Drawing.Size(75, 23);
            this.okButton.TabIndex = 7;
            this.okButton.Text = "ОК";
            this.okButton.UseVisualStyleBackColor = true;
            this.okButton.Click += new System.EventHandler(this.okButton_Click);
            // 
            // cancelButton
            // 
            this.cancelButton.Location = new System.Drawing.Point(484, 263);
            this.cancelButton.Name = "cancelButton";
            this.cancelButton.Size = new System.Drawing.Size(75, 23);
            this.cancelButton.TabIndex = 8;
            this.cancelButton.Text = "Отмена";
            this.cancelButton.UseVisualStyleBackColor = true;
            this.cancelButton.Click += new System.EventHandler(this.cancelButton_Click);
            // 
            // Form3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(571, 298);
            this.Controls.Add(this.cancelButton);
            this.Controls.Add(this.okButton);
            this.Controls.Add(this.basePanel);
            this.Controls.Add(this.altGroupBox);
            this.Controls.Add(this.bankGroupBox);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Form3";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Дененжный актив";
            this.bankGroupBox.ResumeLayout(false);
            this.bankGroupBox.PerformLayout();
            this.altGroupBox.ResumeLayout(false);
            this.altGroupBox.PerformLayout();
            this.basePanel.ResumeLayout(false);
            this.basePanel.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox bankGroupBox;
        private System.Windows.Forms.GroupBox altGroupBox;
        private System.Windows.Forms.Panel basePanel;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        internal System.Windows.Forms.TextBox nameTextBox;
        internal System.Windows.Forms.ComboBox moneyTypeComboBox;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        internal System.Windows.Forms.TextBox bankNameTextBox;
        internal System.Windows.Forms.ComboBox currencyComboBox;
        private System.Windows.Forms.Button okButton;
        private System.Windows.Forms.Button cancelButton;
        private System.Windows.Forms.TextBox amountTextBox;
        private System.Windows.Forms.TextBox accountNumberTextBox;
        internal System.Windows.Forms.TextBox paymentTypeTextBox;
    }
}