namespace practiceConsole
{

public class Account
{
    public int BankId { get; set; }
    public string AccountName { get; set; }
    public int Balance { get; set; }

    public Account(int bankId, string accountName, int balance)
    {
        BankId = bankId;
        AccountName = accountName;
        Balance = balance;
    }


}
}