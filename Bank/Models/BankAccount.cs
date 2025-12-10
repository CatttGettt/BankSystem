using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bank
{
    /// <summary>
    /// Перечисление статусов банковского счета
    /// </summary>
    
    public enum AccountStatus
    {
        Открыт,
        Закрыт,
        Заблокирован

    }

    /// <summary>
    /// Класс представляющий банковкий счет
    /// </summary>

    public class BankAccount
    {
        private string accountNumber;
        private DateTime openingDate;
        private Client accountOwner;
        private decimal balance;
        private AccountStatus status;

        /// <summary>
        /// Конструктор по умолчанию
        /// </summary>
        public BankAccount()
        {
            this.accountNumber = GenerateAccountNumber();
            this.openingDate = DateTime.Now;
            this.accountOwner = new Client();
            this.balance = 0;
            this.status = AccountStatus.Открыт;
        }

        /// <summary>
        /// Конструктор с параметром
        /// </summary>
        /// <param name="accountOwner">Владелец счета</param>
        /// <param name="initialBalance">Начальный баланс</param>

        public BankAccount(Client accountOwner, decimal initialBalance)
        {
            this.accountNumber = GenerateAccountNumber();
            this.openingDate = DateTime.Now;
            this.accountOwner = accountOwner;
            this.balance = initialBalance;
            this.status = AccountStatus.Открыт;
        }

        /// <summary>
        /// Конструктор с параметром
        /// </summary>
        /// <param name="accountNumber">Номер счета</param>
        /// <param name="accountOwner">Владелец счета</param>
        /// <param name="initialBalance">Начальный баланс</param>

        public BankAccount(string accountNumber, Client accountOwner, decimal initialBalance)
        {
            this.accountNumber = accountNumber;
            this.openingDate = DateTime.Now;
            this.accountOwner = accountOwner;
            this.balance = initialBalance;
            this.status = AccountStatus.Открыт;
        }

        /// <summary>
        /// Номер счета (только для чтения)
        /// </summary>
        public string AccountNumber
        {
            get { return accountNumber; }
        }

        /// <summary>
        /// Дата открытия счета (только для чтения)
        /// </summary>
        public DateTime OpeningDate
        {
            get { return openingDate; }
        }

        /// <summary>
        /// Владелец счета
        /// </summary>
        public Client AccountOwner
        {
            get { return accountOwner; }
            set
            {
                if (value != null)
                    accountOwner = value;
            }
        }

        /// <summary>
        /// Баланс счета (только для чтения, изменяется через операции)
        /// </summary>
        public decimal Balance
        {
            get { return balance; }
        }

        /// <summary>
        /// Статус счета (только для чтения, изменяется через операции)
        /// </summary>
        public AccountStatus Status
        {
            get { return status; }
        }

        /// <summary>
        /// Расчетное свойство: можно ли проводить операции со счетом
        /// </summary>
        public bool CanOperate => status == AccountStatus.Открыт;

        /// <summary>
        /// Расчетное свойство: форматированный баланс
        /// </summary>
        public string FormattedBalance => $"{balance:C}";

        /// <summary>
        /// Расчетное свойство: информация о счете в одну строку
        /// </summary>
        public string ShortInfo => $"{accountNumber} ({accountOwner.FullName}) - {FormattedBalance} [{status}]";

        /// <summary>
        /// Перегрузка операции "+" для объединения двух счетов
        /// Создает новый счет с суммой балансов
        /// </summary>
        public static BankAccount operator +(BankAccount account1, BankAccount account2)
        {
            if (account1.status != AccountStatus.Открыт || account2.status != AccountStatus.Открыт)
                return null;

            decimal totalBalance = account1.balance + account2.balance;
            BankAccount newAccount = new BankAccount(account1.accountOwner, totalBalance);

            account1.balance = 0;
            account2.balance = 0;

            return newAccount;
        }


        /// <summary>
        /// Перегрузка операции "==" для сравнения счетов по номерам
        /// </summary>
        public static bool operator ==(BankAccount account1, BankAccount account2)
        {
            if (ReferenceEquals(account1, account2)) return true;
            if (account1 is null || account2 is null) return false;

            return account1.accountNumber == account2.accountNumber;
        }

        /// <summary>
        /// Перегрузка операции "!=" для сравнения счетов по номерам
        /// </summary>
        public static bool operator !=(BankAccount account1, BankAccount account2)
        {
            return !(account1 == account2);
        }

        /// <summary>
        /// Перегрузка операции "+" для пополнения счета
        /// </summary>
        public static BankAccount operator +(BankAccount account, decimal amount)
        {
            if (account.Deposit(amount))
            {
                Console.WriteLine($"Пополнение через оператор +: {amount:C} на счет {account.AccountNumber}");
            }
            return account;
        }

        /// <summary>
        /// Перегрузка операции "-" для снятия средств со счета
        /// </summary>
        public static BankAccount operator -(BankAccount account, decimal amount)
        {
            if (account.Withdraw(amount))
            {
                Console.WriteLine($"Снятие через оператор -: {amount:C} со счета {account.AccountNumber}");
            }
            return account;
        }

        /// <summary>
        /// Перегрузка операции "-" для перевода всех средств с одного счета на другой
        /// </summary>

        public static BankAccount operator -(BankAccount sourceAccount, BankAccount targetAccount)
        {
            if (sourceAccount.status != AccountStatus.Открыт || targetAccount.status != AccountStatus.Открыт)
            {
                return sourceAccount;
            }

            decimal transferAmount = sourceAccount.balance;

            if (transferAmount <= 0)
            {
                return sourceAccount;
            }

            sourceAccount.balance = 0;
            targetAccount.balance += transferAmount;

            return sourceAccount;
        }

        /// <summary>
        /// Внутренний метод для изменения статуса
        /// </summary>
        /// <param name="newStatus">Новый статус счета</param>

        private void ChangeStatus(AccountStatus newStatus)
        {
            this.status = newStatus;
            
        }

        /// <summary>
        /// Метод для пополнения счета
        /// </summary>
        /// <param name="amount">Сумма пополнения</param>
        /// <returns> true если операция успешна, false в противном случае</returns>

        public bool Deposit(decimal amount)
        {
            if (status != AccountStatus.Открыт)
            {
                return false;
            }
            if (amount <= 0)
            {
                return false;
            }

            balance += amount;
            return true;
        }

        /// <summary>
        /// Метод для снятия средств со счета 
        /// </summary>
        /// <param name="amount"> Сумма снятия</param>
        /// <returns>true если операция успешна, false в противном случае</returns>

        public bool Withdraw (decimal amount)
        {
            if (status != AccountStatus.Открыт)
            {
                return false;
            }
            
            if (amount <= 0)
            {
                return false;
            }

            if (amount > balance)
            {
                ChangeStatus(AccountStatus.Заблокирован);
                return false;
            }

            balance -= amount;
            return true;
        }

        /// <summary>
        /// метод для перевода средств на другой счет
        /// </summary>
        /// <param name="targetAccount">Целевой счет</param>
        /// <param name="amount">Сумма перевода</param>
        /// <returns>true если операция успешна, false в противном случае</returns>

        public bool Transfer (BankAccount targetAccount, decimal amount)
        {
            if (status != AccountStatus.Открыт)
            {
                return false;
            }

            if (targetAccount.Status != AccountStatus.Открыт)
            {
                return false;
            }

            if (amount <= 0)
            {
                return false;
            }

            if (amount > balance) 
            {
                ChangeStatus(AccountStatus.Заблокирован);
                return false;
            }

            balance -= amount;

            targetAccount.balance += amount;

            return true;
        }

        /// <summary>
        /// метод для блокировки счета
        /// </summary>

        public void BlockAccount()
        {
            ChangeStatus(AccountStatus.Заблокирован);
        }

        /// <summary>
        /// метод для разблокировки счета 
        /// </summary>

        public void UnblockAccount()
        {
            if (status == AccountStatus.Заблокирован)
            {
                ChangeStatus(AccountStatus.Открыт);
            }
        }

        /// <summary>
        /// метод для закрытия счета 
        /// </summary>
        /// <returns>true если счет закрыт, false в противном случае</returns>

        public bool CloseAccount()
        {
            if (balance != 0)
            {
                return false;
            }

            ChangeStatus(AccountStatus.Закрыт);
            return true;
        }

        /// <summary>
        /// Метод для вывода информации о счете
        /// </summary>
        /// <returns>Строка с информацией о счете</returns>

        public string GetAccountInfo()
        {
            return $"Номер счета: {accountNumber}\n" +
                   $"Дата открытия: {openingDate.ToShortDateString()}\n" +
                   $"Владелец: {accountOwner.FullName}\n" +
                   $"Баланс: {balance}\n" +
                   $"Статус: {status}";
        }

        /// <summary>
        /// Переопределение метода Equals для согласованности с операторами == и !=
        /// </summary>
        public override bool Equals(object obj)
        {
            if (obj is BankAccount other)
                return this.accountNumber == other.accountNumber;
            return false;
        }

        /// <summary>
        /// Переопределение метода GetHashCode
        /// </summary>
        public override int GetHashCode()
        {
            return accountNumber.GetHashCode();
        }

        /// <summary>
        /// Переопределение метода ToString
        /// </summary>
        public override string ToString()
        {
            return ShortInfo;
        }   

        /// <summary>
        /// Внутренний метод для генерации номера счета
        /// </summary>
        /// <returns>Сгенерированный номер счета</returns>

        private string GenerateAccountNumber()
        { 
            Random random = new Random();
            return $"40817{random.Next(1000000, 9999999)}";
        }
    }
}
