using System;
namespace AtmProject
{
    class program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to the ATM!");
            Customer customer = new Customer();
            while (true)
            {
                Console.WriteLine("Please select an option:");
                Console.WriteLine("1. Deposit");
                Console.WriteLine("2. Withdraw");
                Console.WriteLine("3. Fund Transfer");
                Console.WriteLine("4. Check Balance");
                Console.WriteLine("5. Exit");

                int choice = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        Console.WriteLine("Enter amount to deposit:");
                        double depositAmount = double.Parse(Console.ReadLine());
                        if (customer.deposit(depositAmount))
                        {
                            Console.WriteLine("Deposit successful!");
                        }
                        else
                        {
                            Console.WriteLine("Deposit failed!");
                        }
                        break;
                    case 2:
                        Console.WriteLine("Enter amount to withdraw:");
                        double withdrawAmount = double.Parse(Console.ReadLine());
                        if (customer.withdraw(withdrawAmount))
                        {
                            Console.WriteLine("Withdrawal successful!");
                        }
                        else
                        {
                            Console.WriteLine("Withdrawal failed!");
                        }
                        break;
                    case 3:
                        Console.WriteLine("Enter destination account ID:");
                        int destid = int.Parse(Console.ReadLine());
                        Console.WriteLine("Enter amount to transfer:");
                        double transferAmount = double.Parse(Console.ReadLine());
                        if (customer.fundTransfer(destid, transferAmount))
                        {
                            Console.WriteLine("Fund transfer successful!");
                        }
                        else
                        {
                            Console.WriteLine("Fund transfer failed!");
                        }
                        break;
                    case 4:
                        Console.WriteLine($"Your current balance is: {customer.Balance}");
                        break;
                    case 5:
                        Console.WriteLine("Thank you for using the ATM. Goodbye!");
                        return;
                    default:
                        Console.WriteLine("Invalid option. Please try again.");
                        break;
                }
            }
        }
    }
    public interface ICustomer
    {
        double Balance { get; set; }
        bool deposit(double amount);
        bool withdraw(double amount);
        bool fundTransfer(int destid, double amount);
    }
    public class Customer : ICustomer
    {
        public double Balance { get; set; }
        public bool deposit(double amount)
        {
            if (amount > 0)
            {
                Balance += amount;
                return true;
            }
            return false;
        }
        public bool withdraw(double amount)
        {
            if (amount > 0 && amount <= Balance)
            {
                Balance -= amount;
                return true;
            }
            return false;
        }
        public bool fundTransfer(int destid, double amount)
        {
            // For simplicity, we will just simulate a fund transfer
            if (amount > 0 && amount <= Balance)
            {
                Balance -= amount;
                Console.WriteLine($"Transferred {amount} to account {destid}");
                return true;
            }
            return false;
        }
    }
}