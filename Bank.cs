namespace practiceConsole
{

public class Bank

{
    private List<Account> accounts = new List<Account>();

    public void AddAccount(Account account)
    {
        accounts.Add(account);
        Console.WriteLine($"New account: {account.AccountName} , {account.BankId} , {account.Balance}");
    }

    public void ListAccounts()
    {
        Console.WriteLine("\nAccounts: "+accounts.Count());
        foreach (var account in accounts) {
            Console.WriteLine("Name: "+account.AccountName +" => "+ account.Balance);
        }
    }

    public void Deposit(int bankId, int balance)
    {
        Account account = accounts.Find(b=>b.BankId.Equals(bankId));
        if (account == null)
        {
            Console.WriteLine($"Account was not found!");
            return;
        }
        else
        {
            account.Balance += balance;
        }
    }
    public void Withdraw(int bankId, int balance)
    {
        Account account = accounts.Find(b => b.BankId.Equals(bankId));
        if (account == null)
        {
            Console.WriteLine($"Account was not found!");
            return;
        }
        else
        {
            account.Balance -= balance;
        }
    }
}
}