using System;
using System.ComponentModel;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bank
{
    /// <summary>
    /// Класс, представляющий клиента банка
    /// </summary>
    public class Client
    {
        private string fullName;
        private string passportData;
        private DateTime birthDate;

        /// <summary>
        /// Конструктор по умолчанию
        /// </summary>

        public Client() 
        {
            this.fullName = "";
            this.passportData = "";
            this.birthDate = DateTime.MinValue;
        }

        /// <summary>
        /// Конструктор с параметрами
        /// </summary>
        /// <param name="fullName">ФИО клиента</param>
        /// <param name="passportData">Паспортные данные</param>
        /// <param name="birthDate">Дата рождения</param>

        public Client(string fullName, string passportData, DateTime birthDate)
        {
            this.fullName = fullName;
            this.passportData = passportData;
            this.birthDate = birthDate;
        }

        /// <summary>
        /// Метод для вывода информации о клинете 
        /// </summary>
        /// <returns> Строка с информацией о клиенте</returns>

        public string GetClientInfo()
        {
            return $"Клиент: {fullName}\n" +
                   $"Паспорт: {passportData}\n" +
                   $"Дата рождения: {birthDate.ToShortDateString()}";
        }

        public string FullName
        {
            get { return fullName; }
            set { fullName = value; }
        }

        public string PassportData
        {
            get { return passportData; }
            set { passportData = value; }
        }

        public DateTime BirthDate
        {
            get { return birthDate; }
            set { birthDate = value; } 
        }
    }
}
