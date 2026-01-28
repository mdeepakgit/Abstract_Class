using System;
using System.Collections.Generic;
using System.Text;

namespace Abstract_Class
{
    internal class SavingsAccount : BankAccount
    {
        public override void Withdraw(decimal amount)
        {
            if (amount > balance)
            {
                Console.WriteLine("Insufficient funds in Savings Account.");
            }
            else
            {
                if (balance - amount < 1000)
                {
                    Console.WriteLine("Cannot withdraw. Minimum balance of 1000 must be maintained in Savings Account.");
                    return;
                }
                balance -= amount;
                Console.WriteLine($"Withdrawn {amount} from Savings Account. New balance is {balance}");

            }
        }
    }
}
