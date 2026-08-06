using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            BankAccount[] bankAccounts = new BankAccount[3];
            bankAccounts[0] = new BankAccount("Sherif", 2000);
            bankAccounts[1] = new SavingAccount("Omar", 3000, 0.04m);
            bankAccounts[2] = new PremiumSavingAccount("Salma", 4000, 0.05m);
            //bankAccounts[0].Balance = 5000;

            foreach (var account in bankAccounts)
            {
                Console.WriteLine($"Account Owner: {account.Owner}");
                Console.WriteLine($"Account Type: {account.GetAccountType()}");
                Console.WriteLine($"Account Balance: {account.Balance:C}");
                if (account is SavingAccount savingAccount)
                {
                    savingAccount.ApplyInterest();
                    Console.WriteLine($"Balance after interest: {savingAccount.Balance:C}");
                }

            }



        }
    }
}
