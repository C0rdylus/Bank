using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bank
{
    public class BankAccount
    {
        private /*readonly*/ string _customerName;
        private double _balance;
        private BankAccount() { }
        public BankAccount(string customerName, double balance)
        {
            _customerName = customerName;
            _balance = balance;
        }
        public string CustumerName {
            get
            {
                return _customerName;
            }
            private set
            {
                _customerName = value;
            }
        }

