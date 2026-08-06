using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment_1
{
    public class BankAccount
    {
        private decimal _balance;
        public string Owner { get; set; }

        public decimal Balance{
            get { return _balance; }
        }

        public BankAccount(string owner,decimal initialBalance)
        {
            Owner = owner;
            _balance = initialBalance;
        }

        public virtual string GetAccountType()
        {
            return "Standard";
        }


        public void Deposit(decimal amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Deposit must be greater than 0");
                return;
            }
            _balance += amount;
        }

        public void Withdraw(decimal amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Withdraw must be greater than 0");
                return;
            }
            if (amount > _balance)
            {
                Console.WriteLine("NO ENOUGH BALANCE");
                return;
            }
            _balance -= amount;
        }
    }
}
