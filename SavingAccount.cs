using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment_1
{
    public class SavingAccount:BankAccount
    {
        public decimal InterestRate { get; set; }


        public SavingAccount(string owner, decimal initialBalance, decimal interestRate)
        :base(owner, initialBalance)
        {
            InterestRate = interestRate;
        }

        public virtual void ApplyInterest()
        {
            decimal interest = Balance * InterestRate;
            Deposit(interest);
        }
        

        public override string GetAccountType()
        {
            return "Savings";
        }
    }
}
