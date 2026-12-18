#define DEBUG_ACCOUNT
using System;
namespace dz11
{
    class Program
    {
        static void Main()
        {
            AccountFactory factory = new AccountFactory();

            int n1 = factory.CreateAccount(1500m);
            int n2 = factory.CreateAccount(2345m, AccountType.Current);
            int n3 = factory.CreateAccount(42132m, AccountType.Savings);
            int n4 = factory.CreateAccount();
            int n5 = factory.CreateAccount(AccountType.Savings);

            BankAccount first = factory.GetAccount(n1);
            BankAccount second = factory.GetAccount(n2);
            BankAccount third = factory.GetAccount(n3);
            BankAccount fourth = factory.GetAccount(n4);
            BankAccount fifth = factory.GetAccount(n5);

            first.Holder = "Иванов И.И.";
            second.Holder = "Петров П.П.";
            third.Holder = "Сидоров С.С.";
            fourth.Holder = "Кузнецов К.К.";
            fifth.Holder = "Смирнов С.С.";

            first.Deposit(1000m);
            second.Withdraw(324m);
            third.Deposit(4325m);
            second.Transfer(first, 324m);
            first.Transfer(third, 4135m);
            third.Transfer(second, 1m);

            first.Print();
            second.Print();
            third.Print();
            fourth.Print();
            fifth.Print();

            first.PrintTransactions();
            second.PrintTransactions();
            third.PrintTransactions();

            first.Dispose();
            second.Dispose();
            third.Dispose();

            factory.CloseAccount(n4);
            factory.CloseAccount(n5);

            BankTransaction t = first[0];
            if (t != null)
                Console.WriteLine($"{t.Date}: {t.Amount}");

            first.DumpToScreen();
            second.DumpToScreen();
            third.DumpToScreen();
        }
    }
}