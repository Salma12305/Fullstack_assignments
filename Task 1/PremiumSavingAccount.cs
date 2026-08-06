using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment_1
{
    public class PremiumSavingAccount: SavingAccount
    {
        public PremiumSavingAccount(string owner, decimal initialBalance, decimal interestRate)
            : base(owner, initialBalance, interestRate)
        {
        }

        public override string GetAccountType()
        {
            return "Premium Savings";
        }

        public override void ApplyInterest()
        {
            decimal interest = Balance * InterestRate * 2;
            Deposit(interest);
        }
    }
}
