using ATMApp.UI;//to use AppScreen Class
using ATMApp.Domain.Entities;
using ATMApp.Domain.Interfaces;
using ATMApp.Domain.Enums;
using ConsoleTables;
namespace ATMApp.App
{
    public class ATMApp : IUserLogin , IUserAccountActions , ITransaction
    {
        private List<UserAccount> userAccountList;
        private UserAccount selectedAccount;//for the logged in user
        private List<Transaction> _listOfTransactions;
        private const decimal minimumKeptAmount = 500;
        private readonly AppScreen screen;

        public ATMApp()
        {
            screen = new AppScreen();
        }
        public void Run()
        {
            AppScreen.Welcome();
            CheckUserCardNumAndPasswoed();
            AppScreen.WelcomeCustomer(selectedAccount.FullName);
            while (true)
            {
                AppScreen.DisplayAppMenu();
                ProcessMenuOption();
            }
        }
        public void InitializeData()
        {
            userAccountList = new List<UserAccount>
            {
                new UserAccount{Id = 1 , FullName = "Obinne Ezeh" , AccountNumber= 123456 , CardNumber  = 321321 ,CardPin = 123123, AccountBalance =50000.00m,IsLocked = false },
                new UserAccount{Id = 2 , FullName = "Amaka Hope" , AccountNumber= 456789 , CardNumber  = 654654 ,CardPin = 456456, AccountBalance =4000.00m,IsLocked = false },
                new UserAccount{Id = 3 , FullName = "Femi Sunday" , AccountNumber= 123555 , CardNumber  = 987987 ,CardPin = 789789, AccountBalance =2000.00m,IsLocked = true },
            };
            _listOfTransactions = new List<Transaction>();
        }
        public void CheckUserCardNumAndPasswoed()
        {
            bool isCorrectLogin = false;
            while (isCorrectLogin == false)
            {
                UserAccount inputAccount = AppScreen.UserLoginForm();
                AppScreen.LoginProgress();
                selectedAccount = null;
                foreach (UserAccount account in userAccountList) // why not linq
                {
                    if (inputAccount.CardNumber.Equals(account.CardNumber))
                    {
                        selectedAccount = account;
                        selectedAccount.TotalLogin++;
                        if (inputAccount.CardPin.Equals(selectedAccount.CardPin))
                        {
                            if (selectedAccount.IsLocked || selectedAccount.TotalLogin > 3)
                            {
                                AppScreen.PrintLockScreen();
                            }
                            else
                            {
                                selectedAccount.TotalLogin = 0;
                                isCorrectLogin = true;
                            }
                        }
                        break;
                    }
                }
                if (isCorrectLogin == false)
                {
                    Utility.PrintMessage("\nInvalid card number or PIN.", false);
                    if (selectedAccount is not null)
                    {
                        selectedAccount.IsLocked = selectedAccount.TotalLogin == 3;
                        if (selectedAccount.IsLocked == true)
                        {
                            AppScreen.PrintLockScreen();
                        }
                    }
                }
                Console.Clear();
            }
        }
        private void ProcessMenuOption()
        {
            switch(Validator.Convert<int>("an option:"))
            {
                case (int)AppMenu.CheckBalance:
                    CheckBalance();
                    break;
                case (int)AppMenu.PlaceDeposit:
                    PlaceDeposit();
                    break;
                case (int)AppMenu.MakeWithdrawal:
                    MakeWithDrawal();
                    break;
                case (int)AppMenu.InternalTransfer:
                    var internalTransfer = screen.InternalTransferForm(); //why not static method
                    ProcessInternalTransfer(internalTransfer);
                    break;
                case (int)AppMenu.ViewTransaction:
                    ViewTransaction();
                    break;
                case (int)AppMenu.Logout:
                    AppScreen.LogoutProgress();
                    Utility.PrintMessage("You have successfully logged out. Please collect " +
                        "your ATM card." , true);
                    Run();
                    break;
                default:
                    Utility.PrintMessage("Invalid Option.", false);
                    break;

            }
        }

        public void CheckBalance()
        {
            Utility.PrintMessage($"Your account balance is {Utility.FormatAmount(selectedAccount.AccountBalance)}", true);
        }

        public void PlaceDeposit()
        {
            Console.WriteLine("\nOnly multiples of 500 and 1000 dollars allowed.\n");
            var transaction_amt = Validator.Convert<int>($"amount {AppScreen.cur}");

            //simulate counting
            Console.WriteLine("Checking and Counting banknotes.");
            Utility.PrintDotAnimation();
            Console.WriteLine();
            
            //some guard clause
            if(transaction_amt <= 0)
            {
                Utility.PrintMessage("Amount need to be greater than zero. Try again." ,false);
                return;
            }
            if(transaction_amt % 500 != 0)
            {
                Utility.PrintMessage($"Enter deposit amount in multiples of 500 or 1000. Try again.", false);
                return;
            }
            if(PreviewBankNotesCount(transaction_amt) == false)
            {
                Utility.PrintMessage($"You have cancelled your action.", false);
                return;
            }
            InsertTransaction(selectedAccount.Id, TransactionType.Deposit, transaction_amt, "");
            selectedAccount.AccountBalance += transaction_amt;

            Utility.PrintMessage($"Your deposit of {Utility.FormatAmount(transaction_amt)} is successful.",true);
        }

        public void MakeWithDrawal()
        {
            var transaction_amt = 0;

            int selectedAmount = -1;
            while (selectedAmount == -1)
            {
                selectedAmount = AppScreen.SelectAmount();
            }

            /*
              not prefered
            int selectedAmount = AppScreen.SelectAmount();
            if(selectedAmount == -1)
            {
                MakeWithDrawal();// ???????
                return;
            }
            */
            if(selectedAmount != 0)
            {
                transaction_amt = selectedAmount;
            }
            else
            {
                transaction_amt = Validator.Convert<int>($"amount {AppScreen.cur}");
            }
            if(transaction_amt <= 0)
            {
                Utility.PrintMessage("Amount needs to be greater than zero. Try again." ,false);
                return;
            }
            if(transaction_amt % 500 != 0)
            {
                Utility.PrintMessage("You can only withdraw amount in multiples of 500 or 1000 dollar. Try again" ,false);
                return;
            }
            if(transaction_amt > selectedAccount.AccountBalance)
            {
                Utility.PrintMessage($"Withdrawal failed. Your balance is too low to withdraw " +
                    $"{Utility.FormatAmount(transaction_amt)}" , false);
                return;
            }
            if((selectedAccount.AccountBalance - transaction_amt) < minimumKeptAmount)
            {
                Utility.PrintMessage($"Withdrawal failed. Your account needs to have " +
                    $"minimum {Utility.FormatAmount(minimumKeptAmount)}" , false);
                return;
            }
            InsertTransaction(selectedAccount.Id, TransactionType.Withdrawal, -transaction_amt, "");
            selectedAccount.AccountBalance -= transaction_amt;
            Utility.PrintMessage($"You have successfully withdrawn " +
                  $"{Utility.FormatAmount(transaction_amt)}" , true);
        }
        private bool PreviewBankNotesCount(int amount)
        {
            int thousandNotesCount = amount / 1000;
            int fiveHundredNotesCount = (amount % 1000) / 500;
            Console.WriteLine("\nSummary");
            Console.WriteLine("-------");
            Console.WriteLine($"{AppScreen.cur}1000 X {thousandNotesCount} = {1000 * thousandNotesCount}");
            Console.WriteLine($"{AppScreen.cur}500 X {fiveHundredNotesCount} = {500 * fiveHundredNotesCount}");
            Console.WriteLine($"Total amount: {Utility.FormatAmount(amount)}\n\n");

            int opt = Validator.Convert<int>("1 to confirm.");
            return opt.Equals(1);
        }

        public void InsertTransaction(long _UserBankAccountId, TransactionType _tranType, decimal _tranAmount, string _desc)
        {
            var transaction = new Transaction()
            {
                TransactionId = Utility.GetTransactionId(),
                UserBankAccountId = _UserBankAccountId,
                TransactionDate = DateTime.Now,
                TransactionType = _tranType,
                TransactionAmount = _tranAmount,
                Description = _desc
            };
            _listOfTransactions.Add(transaction);
        }

        public void ViewTransaction()
        {
            var filteredTransactionList = _listOfTransactions.Where( t => t.UserBankAccountId == selectedAccount.Id).ToList();
            if(filteredTransactionList.Count == 0 )
            {
                Utility.PrintMessage("You have no transactions yet.",true);
            }
            else
            {
                var table = new ConsoleTable("Id" , "Transaction Date", "Type" ,"Descriptions" , "Amount "+ AppScreen.cur);
                foreach(var tran in filteredTransactionList)
                {
                    table.AddRow(tran.TransactionId , tran.TransactionDate ,tran.TransactionType ,tran.Description ,tran.TransactionAmount);
                }
                table.Options.EnableCount = false;
                table.Write();
                Utility.PrintMessage($"You have {filteredTransactionList.Count} transaction(s)", true);
            }
        }
        private void ProcessInternalTransfer(InternalTransfer internalTransfer)
        {
            if(internalTransfer.TransferAmount <= 0)
            {
                Utility.PrintMessage("Amount needs to be more than zero. Try again",false );
                return;
            }
            if(internalTransfer.TransferAmount > selectedAccount.AccountBalance)
            {
                Utility.PrintMessage("Transfer failed. You don't have enough balance "
                    +$" to transfer {Utility.FormatAmount(internalTransfer.TransferAmount)}", false);
                return;
            }
            if((selectedAccount.AccountBalance - internalTransfer.TransferAmount) < minimumKeptAmount)
            {
                Utility.PrintMessage("Transfer failed. Your acount needs to have minimum " +
                    $"{Utility.FormatAmount(minimumKeptAmount)}", false);
                return;
            }

            var selectedBankAcountReciever = (from userAcc in userAccountList
                                              where userAcc.AccountNumber == internalTransfer.RecipientBankAccountNumber
                                              select userAcc).FirstOrDefault();
            if(selectedBankAcountReciever == null)
            {
                Utility.PrintMessage("Transfer failed. Recipient's bank account number is invalid.", false);
                return;
            }
            if(selectedBankAcountReciever.FullName != internalTransfer.RecipientBankAccountName)
            {
                Utility.PrintMessage("Transfer failed. Recipient's bank account Name doesn't match.", false);
                return;
            }
            InsertTransaction(selectedAccount.Id,TransactionType.Transfer ,-internalTransfer.TransferAmount, "Transfered " +
                $"to {selectedBankAcountReciever.AccountNumber} ({selectedBankAcountReciever.FullName})");

            selectedAccount.AccountBalance -= internalTransfer.TransferAmount;

            InsertTransaction(selectedBankAcountReciever.Id, TransactionType.Transfer, internalTransfer.TransferAmount, "Transfered " +
                $"from {selectedAccount.AccountNumber} ({selectedAccount.FullName})");

            selectedBankAcountReciever.AccountBalance += internalTransfer.TransferAmount;

            Utility.PrintMessage($"You have successfully transfered " +
                $"{Utility.FormatAmount(internalTransfer.TransferAmount)} to " +
                $"{internalTransfer.RecipientBankAccountName}", true);
        }
    }
}
