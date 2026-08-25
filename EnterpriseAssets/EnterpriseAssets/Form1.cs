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
    public partial class Form1 : Form
    {

        public Form1()
        {
            InitializeComponent();
            CreateArhiveAssets();
        }

        #region Свойства

        private Dictionary<int, Asset> assets = new Dictionary<int, Asset>();

        #endregion

        #region События формы

        private void addButton_Click(object sender, EventArgs e)
        {
            Form2 typeDialog = new Form2();
            if (typeDialog.ShowDialog(this) == DialogResult.OK)
            {
                var newAssetType = typeDialog.SelectedAssetType;
                switch (newAssetType)
                {
                    case AssetType.Money:
                        CreateMoneyDialog();
                        break;
                    case AssetType.RealEstate:
                        CreateRealEstateDialog();
                        break;
                    case AssetType.RealObject:
                        CreateRealObjectDialog();
                        break;
                    default:
                        break;
                }
            }
        }

        private void deleteButton_Click(object sender, EventArgs e)
        {
            var key = -1;
            if (assetsDataGrid.SelectedRows.Count == 0 && assetsDataGrid.SelectedCells.Count == 0)
            {
                MessageBox.Show("Выберите актив для удаления.");
                return;
            }

            if (assetsDataGrid.SelectedRows.Count > 0)
                key = (int)assetsDataGrid.SelectedRows[0].Cells[0].Value;
            else
                key = (int)assetsDataGrid.SelectedCells[0].OwningRow.Cells[0].Value;

            assets.Remove(key);

            UpdateAssetsDataGrid();
        }

        private void editButton_Click(object sender, EventArgs e)
        {
            var key = -1;
            if (assetsDataGrid.SelectedRows.Count == 0 && assetsDataGrid.SelectedCells.Count == 0)
            {
                MessageBox.Show("Выберите актив для редактирования.");
                return;
            }

            if (assetsDataGrid.SelectedRows.Count > 0)
                key = (int)assetsDataGrid.SelectedRows[0].Cells[0].Value;
            else
                key = (int)assetsDataGrid.SelectedCells[0].OwningRow.Cells[0].Value;

            EditAsset(key, assets[key]);
            UpdateAssetsDataGrid();
        }

        #endregion

        #region Методы

        /// <summary>
        /// Отредактировать актив.
        /// </summary>
        /// <param name="key">Ключ</param>
        /// <param name="asset">Актив</param>
        private void EditAsset(int key, Asset asset)
        {
            if (asset is Money)
                EditMoneyAsset(key, asset);
            else if (asset is RealEstate)
                EditRealEstateAsset(key, asset);
            else if(asset is RealObject)
                EditRealObjectAsset(key, asset);
        }

        /// <summary>
        /// Отредактировать денежный актив.
        /// </summary>
        /// <param name="key">Ключ</param>
        /// <param name="asset">Актив</param>
        private void EditMoneyAsset(int key, Asset asset)
        {
            Form3 assetDialog = new Form3(asset);
            if (assetDialog.ShowDialog(this) == DialogResult.OK)
            {
                if (assetDialog.SelectedMoneyType == (asset as Money).MoneyType)
                {
                    asset.Name = assetDialog.AccessibleName;

                    var moneyAsset = asset as Money;
                    moneyAsset.Amount = assetDialog.Amount;
                    moneyAsset.Currency = assetDialog.SelectedCurrencyType;

                    if (moneyAsset is BankAccount) 
                    { 
                        var bankAsset = asset as BankAccount;
                        bankAsset.BankName = assetDialog.bankNameTextBox.Text;
                        bankAsset.AccountNumber = assetDialog.AccountNumber;
                    }
                    else if (moneyAsset is AlternativePayment)
                    {
                        var altAsset = asset as AlternativePayment;
                        altAsset.PaymentType = assetDialog.paymentTypeTextBox.Text;
                    }
                }
                else
                {
                    switch (assetDialog.SelectedMoneyType)
                    {
                        case MoneyType.Cash:
                            asset = CreateNewMoneyAsset(assetDialog.nameTextBox.Text, assetDialog.SelectedMoneyType,
                                assetDialog.SelectedCurrencyType, assetDialog.Amount);
                            break;
                        case MoneyType.Bank:
                            asset = CreateNewBankAsset(assetDialog.nameTextBox.Text, assetDialog.SelectedMoneyType,
                                assetDialog.SelectedCurrencyType, assetDialog.Amount, assetDialog.bankNameTextBox.Text,
                                assetDialog.AccountNumber);
                            break;
                        case MoneyType.Another:
                            asset = CreateNewAnotherMoneyAsset(assetDialog.nameTextBox.Text, assetDialog.SelectedMoneyType,
                                assetDialog.SelectedCurrencyType, assetDialog.Amount, assetDialog.paymentTypeTextBox.Text);
                            break;
                        default:
                            break;
                    }
                    assets[key] = asset;
                }
            }
        }

        /// <summary>
        /// Отредактировать актив недвижимость
        /// </summary>
        /// <param name="key">Ключ</param>
        /// <param name="asset">Актив</param>
        private void EditRealEstateAsset(int key, Asset asset)
        {
            Form4 assetDialog = new Form4(asset);
            if (assetDialog.ShowDialog(this) == DialogResult.OK)
            {
                var estateAsset = asset as RealEstate;
                estateAsset.Name = assetDialog.nameTextBox.Text;
                estateAsset.StartPrice = assetDialog.StartPrice;
                estateAsset.EndPrice = assetDialog.EndPrice;
                estateAsset.PrimePrice = assetDialog.PrimePrice;
                estateAsset.Currency = assetDialog.SelectedCurrencyType;
                estateAsset.Address = assetDialog.adressTextBox.Text;
                estateAsset.ConstructionYear = assetDialog.PropertyValue;
            }
        }

        /// <summary>
        /// Отредактировать актив физический предмет
        /// </summary>
        /// <param name="key">Ключ</param>
        /// <param name="asset">Актив</param>
        private void EditRealObjectAsset(int key, Asset asset)
        {
            Form4 assetDialog = new Form4(asset);
            if (assetDialog.ShowDialog(this) == DialogResult.OK)
            {
                var objectAsset = asset as RealObject;
                objectAsset.Name = assetDialog.nameTextBox.Text;
                objectAsset.StartPrice = assetDialog.StartPrice;
                objectAsset.EndPrice = assetDialog.EndPrice;
                objectAsset.PrimePrice = assetDialog.PrimePrice;
                objectAsset.Currency = assetDialog.SelectedCurrencyType;
                objectAsset.Measure = assetDialog.measureTextBox.Text;
                objectAsset.Amount = assetDialog.PropertyValue;
            }
        }

        /// <summary>
        /// Создать денежный актив.
        /// </summary>
        /// <param name="name">Наименование</param>
        /// <param name="moneyType">Тип</param>
        /// <param name="currency">Валюта</param>
        /// <param name="amount">Сумма</param>
        /// <returns>Денежный актив.</returns>
        private Money CreateNewMoneyAsset(string name, MoneyType moneyType, CurrencyType currency, decimal amount)
        {
            var asset = new Money(name, moneyType, currency, amount);
            return asset;
        }

        /// <summary>
        /// Создать банковский актив.
        /// </summary>
        /// <param name="name">Наименование</param>
        /// <param name="moneyType">Тип</param>
        /// <param name="currency">Валюта</param>
        /// <param name="amount">Сумма</param>
        /// <param name="bankName">Название банка</param>
        /// <param name="accountNumber">Номер счета</param>
        /// <returns>Банковский актив.</returns>
        private BankAccount CreateNewBankAsset(string name, MoneyType moneyType, CurrencyType currency, decimal amount, 
            string bankName, int accountNumber)
        {
            var asset = new BankAccount(name, moneyType, currency, amount, bankName, accountNumber);
            return asset;
        }

        /// <summary>
        /// Создать актив денежных средств другого типа.
        /// </summary>
        /// <param name="name">Наименование</param>
        /// <param name="moneyType">Тип актива </param>
        /// <param name="currency">Валюта</param>
        /// <param name="amount">Сумма</param>
        /// <param name="paymentType">Тип оплаты</param>
        /// <returns>Актив денежных средств другого типа.</returns>
        private AlternativePayment CreateNewAnotherMoneyAsset(string name, MoneyType moneyType, CurrencyType currency, 
            decimal amount, string paymentType)
        {
            var asset = new AlternativePayment(name, moneyType, currency, amount, paymentType);
            return asset;
        }

        /// <summary>
        /// Показать диалог создания актива денежных средств.
        /// </summary>
        private void CreateMoneyDialog()
        {
            Form3 assetDialog = new Form3();
            if (assetDialog.ShowDialog(this) == DialogResult.OK)
            {
                Asset asset = null;
                switch (assetDialog.SelectedMoneyType)
                {
                    case MoneyType.Cash:
                        asset = CreateNewMoneyAsset(assetDialog.nameTextBox.Text, assetDialog.SelectedMoneyType, 
                            assetDialog.SelectedCurrencyType, assetDialog.Amount);
                        break;
                    case MoneyType.Bank:
                        asset = CreateNewBankAsset(assetDialog.nameTextBox.Text, assetDialog.SelectedMoneyType, 
                            assetDialog.SelectedCurrencyType, assetDialog.Amount, assetDialog.bankNameTextBox.Text, 
                            assetDialog.AccountNumber);
                        break;
                    case MoneyType.Another:
                        asset = CreateNewAnotherMoneyAsset(assetDialog.nameTextBox.Text, assetDialog.SelectedMoneyType, 
                            assetDialog.SelectedCurrencyType, assetDialog.Amount, assetDialog.paymentTypeTextBox.Text);
                        break;
                    default:
                        break;
                }

                var id = assets.Keys.LastOrDefault();
                assets.Add(++id, asset);
                UpdateAssetsDataGrid();
            }

        }

        /// <summary>
        /// Показать диалог создания актива недвижимости.
        /// </summary>
        private void CreateRealEstateDialog()
        {
            Form4 assetDialog = new Form4(AssetType.RealEstate);
            if (assetDialog.ShowDialog(this) == DialogResult.OK)
            {
                var asset = new RealEstate(assetDialog.nameTextBox.Text, assetDialog.StartPrice, assetDialog.EndPrice,
                    assetDialog.PrimePrice, assetDialog.SelectedCurrencyType, assetDialog.adressTextBox.Text, assetDialog.PropertyValue);
                
                var id = assets.Keys.LastOrDefault();
                assets.Add(++id, asset);
                UpdateAssetsDataGrid();
            }
        }

        /// <summary>
        /// Показать диалог создания актива физического предмета.
        /// </summary>
        private void CreateRealObjectDialog()
        {
            Form4 assetDialog = new Form4(AssetType.RealObject);
            if (assetDialog.ShowDialog(this) == DialogResult.OK)
            {
                var asset = new RealObject(assetDialog.nameTextBox.Text, assetDialog.StartPrice, assetDialog.EndPrice,
                    assetDialog.PrimePrice, assetDialog.SelectedCurrencyType, assetDialog.PropertyValue, assetDialog.measureTextBox.Text);

                var id = assets.Keys.LastOrDefault();
                assets.Add(++id, asset);
                UpdateAssetsDataGrid();
            }
        }


        /// <summary>
        /// Создать предопределенные активы для демонстрации работы программы.
        /// </summary>
        private void CreateArhiveAssets()
        {
            Asset asset = new BankAccount("Счет №5", MoneyType.Bank, CurrencyType.RUB, 1000, "ЕвроВорБанк", 5);
            assets.Add(1, asset);
            asset = new BankAccount("Счет №3", MoneyType.Bank, CurrencyType.RUB, 1000, "Внешторгабк", 3);
            assets.Add(2, asset);
            asset = new Money("Касса", MoneyType.Cash, CurrencyType.RUB, 100);
            assets.Add(3, asset);
            asset = new AlternativePayment("Талоны", MoneyType.Another, CurrencyType.RUB, 3000, "Талоны на бензин от Аспек");
            assets.Add(4, asset);
            asset = new RealEstate("Торговое здание", 30000, 5000, 1000000, CurrencyType.RUB, "ул. Бассейная-6", 1970);
            assets.Add(5, asset);
            asset = new RealObject("Гвозди", 1000, 100, 2000, CurrencyType.RUB, 100, "кг");
            assets.Add(6, asset);

            UpdateAssetsDataGrid();
        }

        /// <summary>
        /// Обновить список активов в таблице.
        /// </summary>
        private void UpdateAssetsDataGrid()
        {
            assetsDataGrid.Rows.Clear();

            foreach (var asset in assets)
            {
                assetsDataGrid.Rows.Add(asset.Key, asset.Value.Name, AssetTools.GetAssetTypeString(asset.Value.Type));
            }
        }

        #endregion

    }
}
