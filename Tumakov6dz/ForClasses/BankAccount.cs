using BankEnums;
namespace BankAccount_Task1
{
    class BankAccount
    {
        private long accountNumber;          // Номер счета
        private double balance;             // Баланс
        private BankAccountType accountType; // Тип счета

        public void SetAccountNumber(long number)
        {
            accountNumber = number;
        }
        public void SetBalance(double amount)
        {
            balance = amount;
        }
        public void SetAccountType(BankAccountType type)
        {
            accountType = type;
        } 
        public long GetAccountNumber()
        {
            return accountNumber;
        }
        public double GetBalance()
        {
            return balance;
        }
        public BankAccountType GetAccountType()
        {
            return accountType;
        }
        public void PrintInfo()
        {
            Console.WriteLine("Информация о банковском счете:");
            Console.WriteLine($"Номер счета: {accountNumber}");
            Console.WriteLine($"Баланс: {balance} руб.");
            Console.WriteLine($"Тип счета: {accountType}");
            string s2 = string.Empty;
            Console.WriteLine(s2);
        }
    }
}