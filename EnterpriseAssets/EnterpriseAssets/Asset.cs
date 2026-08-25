using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EnterpriseAssets
{

    #region Классы

    /// <summary>
    /// Актив.
    /// </summary>
    internal abstract class Asset
    {
        protected Asset(string name)
        {
            Name = name;
        }

        /// <summary>
        /// Наименование
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Тип актива
        /// </summary>
        public AssetType Type { get; set; }
    }

    /// <summary>
    /// Денежные средства
    /// </summary>
    internal class Money : Asset
    {
        public Money(string name, MoneyType moneyType, CurrencyType currency, decimal amount): base(name)
        {
            Type = AssetType.Money;
            MoneyType = moneyType;
            Currency = currency;
            Amount = amount;
        }

        /// <summary>
        /// Тип денежных средств
        /// </summary>
        public MoneyType MoneyType { get; set; }

        /// <summary>
        /// Валюта
        /// </summary>
        public CurrencyType Currency { get; set; }

        /// <summary>
        /// Сумма
        /// </summary>
        public decimal Amount { get; set; }
    }

    /// <summary>
    /// Банковский счет
    /// </summary>
    internal class BankAccount : Money
    {
        public BankAccount(string name, MoneyType moneyType, CurrencyType currency, 
            decimal amount, string bankName, int accountNumber) : base(name, moneyType, currency, amount)
        {
            BankName = bankName;
            AccountNumber = accountNumber;
        }

        /// <summary>
        /// Банк
        /// </summary>
        public string BankName { get; set; }

        /// <summary>
        /// Номер банковского счета
        /// </summary>
        public int AccountNumber { get; set; }

    }

    /// <summary>
    /// Альтернативный сопособ оплаты
    /// </summary>
    internal class AlternativePayment : Money
    {
        public AlternativePayment(string name, MoneyType moneyType, CurrencyType currency, 
            decimal amount, string paymentType) : base(name, moneyType, currency, amount)
        {
            PaymentType = paymentType;
        }

        /// <summary>
        /// Способ оплаты
        /// </summary>
        public string PaymentType { get; set; }
    }

    /// <summary>
    /// Объект
    /// </summary>
    internal abstract class Subject : Asset
    {
        protected Subject(string name, decimal startPrice, decimal endPrice, decimal primePrice, CurrencyType currency): base(name)
        {
            StartPrice = startPrice;
            EndPrice = endPrice;
            PrimePrice = primePrice;
            Currency = currency;
        }

        /// <summary>
        /// Начальная стоимость
        /// </summary>
        public decimal StartPrice { get; set; }

        /// <summary>
        /// Остаточная стоимость 
        /// </summary>
        public decimal EndPrice { get; set; }

        /// <summary>
        /// Стоимость
        /// </summary>
        public decimal PrimePrice { get; set; }

        /// <summary>
        /// Валюта
        /// </summary>
        public CurrencyType Currency { get; set; }
    }

    /// <summary>
    /// Недвижимость
    /// </summary>
    internal class RealEstate : Subject
    {
        public RealEstate(string name, decimal startPrice, decimal endPrice, decimal primePrice, CurrencyType currency, 
            string address, int constructionYear) : base(name, startPrice, endPrice, primePrice, currency)
        {
            Type = AssetType.RealEstate;
            Address = address;
            ConstructionYear = constructionYear;
        }


        /// <summary>
        /// Адрес
        /// </summary>
        public string Address { get; set; }

        /// <summary>
        /// Год строительства
        /// </summary>
        public int ConstructionYear { get; set; }

    }

    /// <summary>
    /// Физический предмет
    /// </summary>
    internal class RealObject : Subject
    {
        public RealObject(string name, decimal startPrice, decimal endPrice, decimal primePrice, CurrencyType currency, 
            int amount, string measure) : base(name, startPrice, endPrice, primePrice, currency)
        {
            Type = AssetType.RealObject;
            Amount = amount;
            Measure = measure;
        }

        /// <summary>
        /// Количество
        /// </summary>
        public int Amount { get; set; }

        /// <summary>
        /// Мера
        /// </summary>
        public string Measure {  get; set; }
    }

    internal class AssetTools
    {
        private static readonly AssetTools _instance = new AssetTools();

        // Глобальная точка доступа
        public static AssetTools Instance => _instance;

        // Приватный конструктор закрывает создание извне
        private AssetTools() {}

        /// <summary>
        /// Получить строку типа актива.
        /// </summary>
        /// <param name="type">Тип актива.</param>
        /// <returns></returns>
        public static string GetAssetTypeString(AssetType type)
        {
            switch (type)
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

        /// <summary>
        /// Получить строку типа денежных средств.
        /// </summary>
        /// <param name="type">Тип денежных средств.</param>
        /// <returns></returns>
        public static string GetMoneyTypeString(MoneyType type)
        {
            switch (type)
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

        /// <summary>
        /// Получить строку типа валюты.
        /// </summary>
        /// <param name="currency">Валюта</param>
        /// <returns></returns>
        public static string GetCurrencyTypeString(CurrencyType currency)
        {
            switch (currency)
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

    }


    #endregion

    #region Перечисления

    /// <summary>
    /// Тип актива
    /// </summary>
    public enum AssetType
    {
        /// <summary>
        /// Денежные средства
        /// </summary>
        Money = 0,
        /// <summary>
        /// Недвижимость
        /// </summary>
        RealEstate = 1,
        /// <summary>
        /// Физический предмет
        /// </summary>
        RealObject = 2
    }

    /// <summary>
    /// Тип денежных средств
    /// </summary>
    public enum MoneyType
    {
        /// <summary>
        /// Касса
        /// </summary>
        Cash = 0,
        /// <summary>
        /// Банковский счет
        /// </summary>
        Bank = 1,
        /// <summary>
        /// Другое
        /// </summary>
        Another = 2
    }

    /// <summary>
    /// Валюты
    /// </summary>
    public enum CurrencyType
    {
        /// <summary>
        /// Рубли
        /// </summary>
        RUB = 0,
        /// <summary>
        /// Доллары
        /// </summary>
        USD = 1,
        /// <summary>
        /// Евро
        /// </summary>
        EUR = 2
    }

    #endregion

}
