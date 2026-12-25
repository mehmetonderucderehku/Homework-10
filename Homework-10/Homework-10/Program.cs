using System;
using SafeBankAccount;

Console.Write("Account owner name: ");
string ownerInput = (Console.ReadLine() ?? "").Trim();
while (string.IsNullOrWhiteSpace(ownerInput))
{
    Console.Write("Owner name cannot be empty. Try again: ");
    ownerInput = (Console.ReadLine() ?? "").Trim();
}

Account account = new Account(ownerInput);
Console.WriteLine($"Account created for {account.Owner} on {account.OpenedOn:dd.MM.yyyy HH:mm}.\n");

bool running = true;

while (running)
{
    Console.WriteLine("--- Safe Bank Menu ---");
    Console.WriteLine("1. Deposit");
    Console.WriteLine("2. Withdraw");
    Console.WriteLine("3. Statement");
    Console.WriteLine("0. Exit");
    Console.Write("Choice: ");

    string choice = (Console.ReadLine() ?? "").Trim();
    Console.WriteLine();

    switch (choice)
    {
        case "1":
            try
            {
                Console.Write("Enter deposit amount: ");
                decimal depositAmount = decimal.Parse(Console.ReadLine() ?? "");
                account.Deposit(depositAmount);
                Console.WriteLine($"Deposited {depositAmount:F2} TL. New balance: {account.Balance:F2} TL");
            }
            catch (FormatException)
            {
                Console.WriteLine("Invalid input! Please enter a numeric amount.");
            }
            catch (OverflowException)
            {
                Console.WriteLine("Amount is too large or too small.");
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine($"Validation error: {ex.Message}");
            }
            finally
            {
                Console.WriteLine("Transaction finished.\n");
            }
            break;

        case "2":
            try
            {
                Console.Write("Enter withdraw amount: ");
                decimal withdrawAmount = decimal.Parse(Console.ReadLine() ?? "");
                account.Withdraw(withdrawAmount);
                Console.WriteLine($"Withdrew {withdrawAmount:F2} TL. New balance: {account.Balance:F2} TL");
            }
            catch (FormatException)
            {
                Console.WriteLine("Invalid input! Please enter a numeric amount.");
            }
            catch (OverflowException)
            {
                Console.WriteLine("Amount is too large or too small.");
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine($"Validation error: {ex.Message}");
            }
            catch (InsufficientBalanceException ex)
            {
                Console.WriteLine($"Transaction rejected: {ex.Message}");
            }
            finally
            {
                Console.WriteLine("Transaction finished.\n");
            }
            break;

        case "3":
            Console.WriteLine(account.GetStatement());
            break;

        case "0":
            running = false;
            Console.WriteLine("Goodbye!");
            break;

        default:
            Console.WriteLine("Invalid menu option. Please enter 0, 1, 2, or 3.\n");
            break;
    }
}