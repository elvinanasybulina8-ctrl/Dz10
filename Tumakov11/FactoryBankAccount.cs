using System;
using System.Collections;

namespace TumakovLabs
{
    public class FactoryBankAccount
    {
        private Hashtable accounts = new Hashtable();

        public string CreateAccount(string accountNumber, string ownerName)
        {
            BankAccount account = new BankAccount(accountNumber, ownerName);
            if (!accounts.ContainsKey(accountNumber))
            {
                accounts.Add(accountNumber, account);
            }
            return account.AccountNumber;
        }

        public string CreateAccount(string accountNumber, string ownerName, decimal myBalance)
        {
            BankAccount account = new BankAccount(accountNumber, ownerName, myBalance);
            if (!accounts.ContainsKey(accountNumber))
            {
                accounts.Add(accountNumber, account);
            }
            return account.AccountNumber;
        }

        public bool CloseAccount(string accountNumber)
        {
            if (accounts.ContainsKey(accountNumber))
            {
                accounts.Remove(accountNumber);
                return true;
            }
            return false;
        }

        public decimal GetBalance(string accountNumber)
        {
            if (accounts.ContainsKey(accountNumber))
            {
                BankAccount account = (BankAccount)accounts[accountNumber];
                return account.Balance;
            }
            throw new Exception("Аккаунт не найден");
        }
    }
}
