using BankAccount_Task1;
using BankAccount_Task3;
using BankAccountAuto_Task2;
using BuildingsTask;

namespace BankEnums;
class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;
        //=================================================================================
        //                                Задание 7.1
        //=================================================================================
        Console.WriteLine("Задание 7.1");
        BankAccount myAccount = new BankAccount();
        myAccount.SetAccountNumber(1111222233334444);
        myAccount.SetBalance(15000.75);
        myAccount.SetAccountType(BankAccountType.Saving);
        myAccount.PrintInfo();
        //=================================================================================
        //                                Задание 7.2
        //=================================================================================
        Console.WriteLine("Задание 7.2");
        BankAccountAuto account1 = new BankAccountAuto(BankAccountType.Saving, 15000.75);
        BankAccountAuto account2 = new BankAccountAuto(BankAccountType.Current, 5000);
        account1.PrintInfo();
        account2.PrintInfo();
        //=================================================================================
        //                                Задание 7.3
        //=================================================================================
        Console.WriteLine("Задание 7.3");
        BankAccountWithTransactions account = new BankAccountWithTransactions(BankAccountType.Saving, 10000);
        account.PrintInfo();
        account.Deposit(5000);   
        account.Withdraw(3000);  
        account.Withdraw(20000);
        account.PrintInfo();
        //=================================================================================
        //                                Домашнее задание 7.1
        //=================================================================================
        Console.WriteLine("Домашнее задание 7.1");
        Building building1 = new Building();
        building1.SetHeight(50);
        building1.SetFloors(10);
        building1.SetApartments(40);
        building1.SetEntrances(2);
        building1.PrintInfo();
        Building building2 = new Building();
        building2.SetHeight(30);
        building2.SetFloors(6);
        building2.SetApartments(24);
        building2.SetEntrances(1);
        building2.PrintInfo();

    }
}