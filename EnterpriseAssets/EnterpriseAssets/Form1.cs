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
                        ShowCreateMoneyDialog();
                        break;
                    case AssetType.RealEstate:
                        ShowCreateRealEstateDialog();
                        break;
                    case AssetType.RealObject:
                        ShowCreateRealObjectDialog();
                        break;
                    default:
                        break;
                }
            }
        }

        #endregion

        #region Методы

        private Money CreateNewMoneyAsset(string name, MoneyType moneyType, CurrencyType currency, decimal amount)
        {
            var asset = new Money(name, moneyType, currency, amount);
            return asset;
        }

        private BankAccount CreateNewBankAsset(string name, MoneyType moneyType, CurrencyType currency, decimal amount, 
            string bankName, int accountNumber)
        {
            var asset = new BankAccount(name, moneyType, currency, amount, bankName, accountNumber);
            return asset;
        }

        private AlternativePayment CreateNewAnotherMoneyAsset(string name, MoneyType moneyType, CurrencyType currency, 
            decimal amount, string paymentType)
        {
            var asset = new AlternativePayment(name, moneyType, currency, amount, paymentType);
            return asset;
        }

        /// <summary>
        /// Покеазать диалог создания актива денежных средств.
        /// </summary>
        private void ShowCreateMoneyDialog()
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
        /// Покеазать диалог создания актива недвижимости.
        /// </summary>
        private void ShowCreateRealEstateDialog()
        {
            Form4 assetDialog = new Form4();
        }

        /// <summary>
        /// Покеазать диалог создания актива физического предмета.
        /// </summary>
        private void ShowCreateRealObjectDialog()
        {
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

        private void button1_Click(object sender, EventArgs e)
        {
            Form2 dialog = new Form2();
            dialog.ShowDialog();
        }
    }
}
