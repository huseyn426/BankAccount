using ConsoleApp25;
using System.Security.Principal;

BankAccount bankAccount=new BankAccount();

while (true)
{
    Console.WriteLine();
    Console.WriteLine("1. Deposit");
    Console.WriteLine("2. Withdraw");
    Console.WriteLine("3. Show balance");
    Console.WriteLine("4. Exit");
    string command = InputHelper.ReadCommand("Choose option: ");

    switch (command)
    {
        case "1":
            decimal depositAmount =
                InputHelper.ReadDecimal("Enter deposit amount: ");

            if (bankAccount.Deposit(depositAmount))
                Console.WriteLine("Deposit successful.");
            else
                Console.WriteLine("Deposit failed.");

            break;

        case "2":
            decimal withdrawAmount =
                InputHelper.ReadDecimal("Enter withdraw amount: ");

            if (bankAccount.Withdraw(withdrawAmount))
                Console.WriteLine("Withdraw successful.");
            else
                Console.WriteLine("Withdraw failed.");
            break;

        case "3":
            Console.WriteLine($"Balance: {bankAccount.Balance}");
            break;

        case "4":
            Console.WriteLine("Goodbye!");
            return;

        default:
            Console.WriteLine("Unknown command.");
            break;
    }
}
