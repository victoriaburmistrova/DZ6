using BankEnums;
namespace BankAccountAuto_Task2
{
    class BankAccountAuto
    {
        private static long lastAccountNumber = 1111222233334444; 
        private long accountNumber;         
        private double balance;              
        private BankAccountType accountType; 

        public BankAccountAuto(BankAccountType type, double initialBalance)
        {
            accountNumber = GenerateAccountNumber();
            accountType = type;
            balance = initialBalance;
        }
        private static long GenerateAccountNumber()
        {
            lastAccountNumber++;
            return lastAccountNumber;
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
        public void Deposit(double amount)
        {
            balance += amount;
        }
        public void Withdraw(double amount)
        {
            if (amount <= balance)
                balance -= amount;
            else
                Console.WriteLine("Недостаточно средств для снятия.");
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
