using System;
using System.Collections.Generic;
using System.Text;

namespace Abstract_Class
{
    internal abstract class BankAccount
    {
        public decimal balance { get;  set; }
        public int account_number { get;  protected set; }

        public void Deposit(decimal amount)
        {
            balance += amount;
        }

        public abstract void Withdraw(decimal amount);
    }
}
