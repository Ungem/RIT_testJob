using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EnterpriseAssets
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
            //Тип средств
            moneyTypeComboBox.Items.Clear();
            moneyTypeComboBox.Items.Add(AssetTools.GetMoneyTypeString(MoneyType.Cash));
            moneyTypeComboBox.Items.Add(AssetTools.GetMoneyTypeString(MoneyType.Bank));
            moneyTypeComboBox.Items.Add(AssetTools.GetMoneyTypeString(MoneyType.Another));
            //Валюта
            currencyComboBox.Items.Clear();
            currencyComboBox.Items.Add(AssetTools.GetCurrencyTypeString(CurrencyType.RUB));
            currencyComboBox.Items.Add(AssetTools.GetCurrencyTypeString(CurrencyType.USD));
            currencyComboBox.Items.Add(AssetTools.GetCurrencyTypeString(CurrencyType.EUR));
        }

        /// <summary>
        /// Выбранный тип денежных средств.
        /// </summary>
        internal MoneyType SelectedMoneyType;
        /// <summary>
        /// Выбранная валюта.
        /// </summary>
        internal CurrencyType SelectedCurrencyType;
        /// <summary>
        /// Сумма.
        /// </summary>
        internal decimal Amount = 0;
        internal int AccountNumber = 0;

        #region События формы

        private void okButton_Click(object sender, EventArgs e)
        {
            decimal amount = 0;
            if (amountTextBox.Text != string.Empty && (!decimal.TryParse(amountTextBox.Text.Replace(".", ","), out amount) || amount <= 0))
            {
                MessageBox.Show("Ошибка в веденной сумме. Проверете введенные данные.");
                return;
            }
            if (Amount != amount)
                Amount = amount;

            int accountNumber = 0;
            if (SelectedMoneyType == MoneyType.Bank && (!int.TryParse(accountNumberTextBox.Text, out accountNumber) || accountNumber <= 0))
            {
                MessageBox.Show("Ошибка в веденном номере счета. Проверете введенные данные.");
                return;
            }
            if (AccountNumber != accountNumber)
                AccountNumber = accountNumber;

            this.DialogResult = DialogResult.OK;
        }

        private void cancelButton_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void moneyTypeComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (moneyTypeComboBox.SelectedIndex == 0)
                SelectedMoneyType = MoneyType.Cash;
            else if (moneyTypeComboBox.SelectedIndex == 1)
                SelectedMoneyType = MoneyType.Bank;
            else if (moneyTypeComboBox.SelectedIndex == 2)
                SelectedMoneyType = MoneyType.Another;

            UpdateFormView(SelectedMoneyType);
        }

        private void currencyComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (moneyTypeComboBox.SelectedIndex == 0)
                SelectedCurrencyType = CurrencyType.RUB;
            else if (moneyTypeComboBox.SelectedIndex == 1)
                SelectedCurrencyType = CurrencyType.USD;
            else if (moneyTypeComboBox.SelectedIndex == 2)
                SelectedCurrencyType = CurrencyType.EUR;
        }

        private void amountTextBox_Leave(object sender, EventArgs e)
        {
            decimal amount = 0;
            if (amountTextBox.Text != string.Empty && (!decimal.TryParse(amountTextBox.Text.Replace(".", ","), out amount) || amount <= 0))
            {
                MessageBox.Show("Ошибка в веденной сумме. Проверете введенные данные.");
                return;
            }
            if (Amount != amount)
                Amount = amount;
        }

        private void accountNumberTextBox_Leave(object sender, EventArgs e)
        {
            int accountNumber = 0;
            if (accountNumberTextBox.Text != string.Empty && (!int.TryParse(accountNumberTextBox.Text, out accountNumber) || accountNumber <= 0))
            {
                MessageBox.Show("Ошибка в веденном номере счета. Проверете введенные данные.");
                return;
            }
            if (AccountNumber != accountNumber)
                AccountNumber = accountNumber;
        }

        #endregion


        #region Методы

        private void UpdateFormView(MoneyType moneyType)
        {
            switch (moneyType)
            {
                case MoneyType.Cash:
                    bankGroupBox.Enabled = false;
                    altGroupBox.Enabled = false;
                    bankNameTextBox.Text = string.Empty;
                    accountNumberTextBox.Text = string.Empty;
                    paymentTypeTextBox.Text = string.Empty;
                    break;
                case MoneyType.Bank:
                    bankGroupBox.Enabled = true;
                    altGroupBox.Enabled = false;
                    paymentTypeTextBox.Text = string.Empty;
                    break;
                case MoneyType.Another:
                    bankGroupBox.Enabled = false;
                    altGroupBox.Enabled = true;
                    bankNameTextBox.Text = string.Empty;
                    accountNumberTextBox.Text = string.Empty;
                    break;
                default:
                    break;
            }
        }

        #endregion

    }
}
