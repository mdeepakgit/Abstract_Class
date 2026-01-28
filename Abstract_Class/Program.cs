using Abstract_Class;
using System;

namespace Abstract_Class
{
    internal class Program
    {
        static void Main(string[] args)
        {
            BankAccount currentAccount = new CurrentAccount();
            currentAccount.Deposit(5000);
            currentAccount.Withdraw(2000);
            currentAccount.Withdraw(4000);
            Console.WriteLine();
            BankAccount savingsAccount = new SavingsAccount();
            savingsAccount.Deposit(8000);
            savingsAccount.Withdraw(7500);
            savingsAccount.Withdraw(6000);
        }
    }
}