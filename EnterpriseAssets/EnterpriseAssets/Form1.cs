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
        }

        #endregion

        #region Методы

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
                assetsDataGrid.Rows.Add(asset.Key, asset.Value.Name, GetAssetType(asset.Value));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="asset"></param>
        /// <returns></returns>
        private string GetAssetType(Asset asset)
        {
            switch (asset.Type)
            {
                case AssetType.Money:
                    return "Денежные средства";
                case AssetType.RealEstate:
                    return "Недвижимость";
                case AssetType.RealObject:
                    return "Физический предмет";
                default:
                    return "Неизвестно";
            }
        }

        private string GetMoneyType(Money money)
        {
            switch (money.MoneyType)
            {
                case MoneyType.Cash:
                    return "Касса";
                case MoneyType.Bank:
                    return "Банковский счет";
                case MoneyType.Another:
                    return "Другое";
                default:
                    return "Неизвестно";
            }
        }

        private string GetCurrencyType(Money money)
        {
            switch (money.Currency)
            {
                case CurrencyType.RUB:
                    return "Рубли";
                case CurrencyType.USD:
                    return "Доллары США";
                case CurrencyType.EUR:
                    return "Евро";
                default:
                    return "Неизвестно";
            }
        }

        #endregion


    }
}
