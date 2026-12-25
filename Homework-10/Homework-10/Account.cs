using System;
using System.Collections.Generic;
using System.Text;

namespace SafeBankAccount
{
    public class Account
    {
        private readonly List<Transaction> transactions = new List<Transaction>();

        public string Owner { get; }
        public decimal Balance { get; private set; }
        public DateTime OpenedOn { get; }

        public Account(string owner, decimal initialBalance = 0m, DateTime? openedOn = null)
        {
            if (string.IsNullOrWhiteSpace(owner))
            {
                throw new ArgumentException("Owner name cannot be empty.", nameof(owner));
            }

            if (initialBalance < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(initialBalance), "Initial balance cannot be negative.");
            }

            Owner = owner.Trim();
            Balance = initialBalance;
            OpenedOn = openedOn ?? DateTime.Now;
        }

        public void Deposit(decimal amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount), "Deposit amount must be greater than 0.");
            }

            Balance += amount;
            transactions.Add(new Transaction(DateTime.Now, "Deposit", amount, Balance));
        }

        public void Withdraw(decimal amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount), "Withdraw amount must be greater than 0.");
            }

            if (amount > Balance)
            {
                throw new InsufficientBalanceException($"Insufficient balance! Current balance is only {Balance:F2} TL.");
            }

            Balance -= amount;
            transactions.Add(new Transaction(DateTime.Now, "Withdraw", amount, Balance));
        }

        public int GetDaysOpen()
        {
            TimeSpan openDuration = DateTime.Now - OpenedOn;
            return openDuration.Days;
        }

        public string GetStatement()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("===========================================================");
            sb.AppendLine("                     ACCOUNT STATEMENT                     ");
            sb.AppendLine("===========================================================");
            sb.AppendLine($"Owner          : {Owner}");
            sb.AppendLine($"Opened On      : {OpenedOn:dd.MM.yyyy HH:mm}");
            sb.AppendLine($"Account Age    : {GetDaysOpen()} day(s)");
            sb.AppendLine($"Current Balance: {Balance:F2} TL");
            sb.AppendLine("-----------------------------------------------------------");

            if (transactions.Count == 0)
            {
                sb.AppendLine("No transactions yet.");
            }
            else
            {
                foreach (Transaction t in transactions)
                {
                    sb.AppendLine(t.ToString());
                }
            }

            sb.AppendLine("===========================================================");
            return sb.ToString();
        }
    }
}