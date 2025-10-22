using BankEnums;

namespace BankAccount_Task3
{
    class BankAccountWithTransactions
    {
        private static long lastAccountNumber = 1111222233334444; // статическая переменная для уникального номера
        private long accountNumber;          // Номер счета (уникальный)
        private double balance;              // Баланс
        private BankAccountType accountType; // Тип счета

        public BankAccountWithTransactions(BankAccountType type, double initialBalance)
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
            if (amount > 0)
            {
                balance += amount;
                Console.WriteLine($"На счёт поступило {amount} руб. Новый баланс: {balance} руб.");
            }
            else
            {
                Console.WriteLine("Сумма для внесения должна быть положительной.");
            }
        }
        public void Withdraw(double amount)
        {
            if (amount > 0)
            {
                if (amount <= balance)
                {
                    balance -= amount;
                    Console.WriteLine($"Со счёта снято {amount} руб. Остаток: {balance} руб.");
                }
                else
                {
                    Console.WriteLine("Недостаточно средств для снятия.");
                }
            }
            else
            {
                Console.WriteLine("Сумма для снятия должна быть положительной.");
            }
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
