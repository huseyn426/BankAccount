using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp25
{
    internal class BankAccount
    {
        public decimal Balance { get; set; }



        public bool Deposit (decimal amount)
        {
            if (amount <= 0)
            {
                return false;
            }
            else 
            {
                Balance += amount;
                return true;
            }
        }


        public bool Withdraw(decimal amount)
        {
            if (amount <= 0)
            {
                return false;
            }
            else if(amount>Balance)
            {
                return false ;               
            }
            else
            {
                Balance -= amount;
                return true;
            }
        }



    }
}
