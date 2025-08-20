using practiceConsole;
class Program
{
    static void Main(string[] args)
    {
        Bank bank = new Bank();
    firstLine:
        int action = 0;
        Console.WriteLine("Press 1 to create an account.");
        bool inputAction0 = (int.TryParse(Console.ReadLine(), out action));

        switch (action)
        {
            case 1:
                int inputBankId = 0;
                int inputBalance = 1000;

                Console.WriteLine("Choose your account name:");
                string inputAccountName = Console.ReadLine();

                Console.WriteLine("Choose your bankId.");
                bool input0 = (int.TryParse(Console.ReadLine(), out inputBankId));

                bank.AddAccount(new Account(inputBankId, inputAccountName, inputBalance));
               

                goto firstLine;

            case 2:
                bank.ListAccounts();

                goto firstLine;

            case 3:
                Console.WriteLine("Choose your bankId.");
                bool input1 = (int.TryParse(Console.ReadLine(), out inputBankId));

                Console.WriteLine("Choose the amount:");
                bool input2 = (int.TryParse(Console.ReadLine(), out inputBalance));

                bank.Deposit(inputBankId, inputBalance);

                goto firstLine;
            case 4:
                Console.WriteLine("Choose your bankId.");
                bool input3 = (int.TryParse(Console.ReadLine(), out inputBankId));

                Console.WriteLine("Choose the amount:");
                bool input4 = (int.TryParse(Console.ReadLine(), out inputBalance));

                bank.Withdraw(inputBankId, inputBalance);
                goto firstLine;
        }
    }
}