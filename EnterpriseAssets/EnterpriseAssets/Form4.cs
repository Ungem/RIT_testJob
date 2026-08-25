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
    public partial class Form4 : Form
    {

        #region Свойства

        /// <summary>
        /// Выбранная валюта
        /// </summary>
        internal CurrencyType SelectedCurrencyType;
        /// <summary>
        /// Свойство объекта.
        /// </summary>
        internal int PropertyValue = 0;
        /// <summary>
        /// Начальная стоимость
        /// </summary>
        internal decimal StartPrice = 0;
        /// <summary>
        /// Остаточная стоимость
        /// </summary>
        internal decimal EndPrice = 0;
        /// <summary>
        /// Стоимость
        /// </summary>
        internal decimal PrimePrice = 0;

        #endregion

        #region События формы

        public Form4(AssetType assetType)
        {
            InitializeComponent();
            InitilizeValues(assetType);
        }

        internal Form4(Asset asset)
        {
            InitializeComponent();
            InitilizeValues(asset.Type);

            nameTextBox.Text = asset.Name;

            if (asset is Subject)
            {
                var subjectAsset = asset as Subject;
                SelectedCurrencyType = subjectAsset.Currency;
                StartPrice = subjectAsset.StartPrice;
                EndPrice = subjectAsset.EndPrice;
                PrimePrice = subjectAsset.PrimePrice;

                startPriceTextBox.Text = StartPrice.ToString();
                endPriceTextBox.Text = EndPrice.ToString();
                primePriceTextBox.Text = PrimePrice.ToString();

                if (asset is RealEstate)
                {
                    var estateAsset = asset as RealEstate;

                    adressTextBox.Text = estateAsset.Address;
                    PropertyValue = estateAsset.ConstructionYear;

                }
                else if (asset is RealObject)
                {
                    var objectAsset = asset as RealObject;

                    measureTextBox.Text = objectAsset.Measure;
                    PropertyValue = objectAsset.Amount;
                }
                propertyTextBox.Text = PropertyValue.ToString();
            }

            switch (SelectedCurrencyType)
            {
                case CurrencyType.RUB:
                    currencyComboBox.SelectedItem = currencyComboBox.Items[0];
                    break;
                case CurrencyType.USD:
                    currencyComboBox.SelectedItem = currencyComboBox.Items[1];
                    break;
                case CurrencyType.EUR:
                    currencyComboBox.SelectedItem = currencyComboBox.Items[2];
                    break;
            }
        }

        private void startPriceTextBox_Leave(object sender, EventArgs e)
        {
            decimal amount = 0;
            if (ValidateDecimalInput(startPriceTextBox.Text, out amount) && StartPrice != amount)
                StartPrice = amount;
        }

        private void endPriceTextBox_Leave(object sender, EventArgs e)
        {
            decimal amount = 0;
            if (ValidateDecimalInput(endPriceTextBox.Text, out amount) && EndPrice != amount)
                EndPrice = amount;
        }

        private void primePriceTextBox_Leave(object sender, EventArgs e)
        {
            decimal amount = 0;
            if (ValidateDecimalInput(primePriceTextBox.Text, out amount) && PrimePrice != amount)
                PrimePrice = amount;
        }

        private void proprtyTextBox_Leave(object sender, EventArgs e)
        {
            int propertyValue = 0;
            if (ValidateIntInput(propertyTextBox.Text, out propertyValue) && PropertyValue != propertyValue)
                PropertyValue = propertyValue;
        }

        private void okButton_Click(object sender, EventArgs e)
        {
            decimal amount = 0;
            if (ValidateDecimalInput(primePriceTextBox.Text, out amount) && PrimePrice != amount)
                PrimePrice = amount;

            int propertyValue = 0;
            if (ValidateIntInput(propertyTextBox.Text, out propertyValue) && PropertyValue != propertyValue)
                PropertyValue = propertyValue;

            this.DialogResult = DialogResult.OK;
        }

        private void cancelButton_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void currencyComboBox_Leave(object sender, EventArgs e)
        {
            if (currencyComboBox.SelectedIndex == 0)
                SelectedCurrencyType = CurrencyType.RUB;
            else if (currencyComboBox.SelectedIndex == 1)
                SelectedCurrencyType = CurrencyType.USD;
            else if (currencyComboBox.SelectedIndex == 2)
                SelectedCurrencyType = CurrencyType.EUR;
        }

        #endregion

        #region Методы

        /// <summary>
        /// Проверка введенных данных на корректность.
        /// </summary>
        /// <param name="textValue">Текстовое значение.</param>
        /// <param name="value">Значение</param>
        /// <returns></returns>
        private bool ValidateDecimalInput(string textValue, out decimal value)
        {
            value = 0;
            if (textValue != string.Empty && (!decimal.TryParse(textValue.Replace(".", ","), out value) || value <= 0))
            {
                MessageBox.Show("Ошибка в веденной стоимости. Проверете введенные данные.");
                return false;
            }

            return true;
        }

        /// <summary>
        /// Проверка введенных данных на корректность.
        /// </summary>
        /// <param name="textValue">Текстовое значение.</param>
        /// <param name="value">Значение</param>
        /// <returns></returns>
        private bool ValidateIntInput(string textValue, out int value)
        {
            value = 0;
            if (textValue != string.Empty && (!int.TryParse(textValue, out value) || value <= 0))
            {
                MessageBox.Show("Ошибка в веденном значении. Проверете введенные данные.");
                return false;
            }

            return true;
        }

        /// <summary>
        /// Инициализировать значения на форме.
        /// </summary>
        private void InitilizeValues(AssetType assetType)
        {
            primatyPriceLabel.Text = assetType == AssetType.RealEstate ? "Оценочная стоимость" : "Рыночная стоимость";
            propertyLabel.Text = assetType == AssetType.RealEstate ? "Год строительства" : "Количество";
            measureLabel.Visible = assetType == AssetType.RealObject;
            measureTextBox.Visible = assetType == AssetType.RealObject;
            adressLabel.Visible = assetType == AssetType.RealEstate;
            adressTextBox.Visible = assetType == AssetType.RealEstate;

            //Валюта
            currencyComboBox.Items.Clear();
            currencyComboBox.Items.Add(AssetTools.GetCurrencyTypeString(CurrencyType.RUB));
            currencyComboBox.Items.Add(AssetTools.GetCurrencyTypeString(CurrencyType.USD));
            currencyComboBox.Items.Add(AssetTools.GetCurrencyTypeString(CurrencyType.EUR));
        }

        #endregion


    }
}
