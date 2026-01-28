using System;
using System.Collections.Generic;
using System.Text;

namespace Abstract_Class
{
    internal class CurrentAccount:BankAccount
    {
        public override void Withdraw(decimal amount)
        {
            if(amount > balance)
            {
                Console.WriteLine("Insufficient funds in Current Account.");
                return;
            }
            balance -= amount;
            Console.WriteLine($"Withdrawn {amount} from Current Account. New balance is {balance}");
        }
    }
}
