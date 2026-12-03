using System;

namespace TumakovLabs
{
    public class BankAccount
    {
        private string accountNumber;
        private string ownerName;
        private decimal balance;

        public string AccountNumber
        {
            get { return accountNumber; }
            set { accountNumber = value; }
        }

        public string OwnerName
        {
            get { return ownerName; }
            set { ownerName = value; }
        }

        public decimal Balance
        {
            get { return balance; }
            set { balance = value; }
        }

        internal BankAccount(string accountNumber, string ownerName)
        {
            AccountNumber = accountNumber;
            OwnerName = ownerName;
            Balance = 0m;
        }

        internal BankAccount(string accountNumber, string ownerName, decimal myBalance)
        {
            AccountNumber = accountNumber;
            OwnerName = ownerName;
            Balance = myBalance;
        }
    }
}
