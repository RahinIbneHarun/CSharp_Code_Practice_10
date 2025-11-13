using System;

public class Bank
{
    // Private attributes
    private string accountNumber;
    private decimal balance;
    private string accountHolderName;

    // Public properties
    public string AccountNumber
    {
        get { return accountNumber; }
        set { accountNumber = value; }
    }

    public decimal Balance
    {
        get { return balance; }
        set
        {
            if (value >= 0)
            {
                balance = value;
            }
            else
            {
                throw new ArgumentException("Balance cannot be negative.");
            }
        }
    }

    public string AccountHolderName
    {
        get { return accountHolderName; }
        set { accountHolderName = value; }
    }

    // Constructor
    public Bank(string accountNumber, decimal balance, string accountHolderName)
    {
        AccountNumber = accountNumber;
        Balance = balance;
        AccountHolderName = accountHolderName;
    }

    // Method to deposit money into the account
    public void Deposit(decimal amount)
    {
        if (amount > 0)
        {
            Balance += amount;
            Console.WriteLine($"Deposited {amount:C}. New balance: {Balance:C}");
        }
        else
        {
            throw new ArgumentException("Deposit amount must be greater than zero.");
        }
    }

    // Method to withdraw money from the account
    public void Withdraw(decimal amount)
    {
        if (amount > 0 && amount <= Balance)
        {
            Balance -= amount;
            Console.WriteLine($"Withdrawn {amount:C}. New balance: {Balance:C}");
        }
        else if (amount <= 0)
        {
            throw new ArgumentException("Withdrawal amount must be greater than zero.");
        }
        else
        {
            throw new ArgumentException("Insufficient funds.");
        }
    }

    // Method to display account information
    public void DisplayAccountInfo()
    {
        Console.WriteLine("\nAccount Information:");
        Console.WriteLine($"Account Holder: {AccountHolderName}");
        Console.WriteLine($"Account Number: {AccountNumber}");
        Console.WriteLine($"Balance: {Balance:C}");
    }
}


class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Taking user input for account details
            Console.Write("Enter Account Holder Name: ");
            string name = Console.ReadLine();

            Console.Write("Enter Account Number: ");
            string accNumber = Console.ReadLine();

            Console.Write("Enter Initial Balance: ");
            decimal balance = decimal.Parse(Console.ReadLine());

            // Creating Bank object using user input
            Bank account = new Bank(accNumber, balance, name);

            // Display initial account info
            account.DisplayAccountInfo();

            // Deposit
            Console.Write("\nEnter amount to deposit: ");
            decimal depositAmount = decimal.Parse(Console.ReadLine());
            account.Deposit(depositAmount);

            // Withdraw
            Console.Write("Enter amount to withdraw: ");
            decimal withdrawAmount = decimal.Parse(Console.ReadLine());
            account.Withdraw(withdrawAmount);

            // Display updated account info
            account.DisplayAccountInfo();
        }
        catch (Exception ex)
        {
            Console.WriteLine("\nError: " + ex.Message);
        }
    }
}
