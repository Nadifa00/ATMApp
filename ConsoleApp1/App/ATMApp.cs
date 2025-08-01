using System;
using ConsoleApp1.Domain.Entities;
using ConsoleApp1.UI;
using System.Collections.Generic;
using ConsoleApp1.Domain.Interfaces;
using System.Security.Cryptography.X509Certificates;
using ConsoleApp1.Domain.Enums;
using System.Runtime.InteropServices;
using System.Security.AccessControl;
using System.Runtime.CompilerServices;
using ConsoleTables;

namespace ConsoleApp1.App
{
 public class ATMApp : IUserLogin, IUserAccountActions, iTransaction 
  {
    private List<UserAccount> userAccountList;        
    private UserAccount selectedAccount;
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
      CheckUserCardNumberAndPassword();
      AppScreen.WelcomeCustomer(selectedAccount.FullName);
      while(true)
      {
        AppScreen.DisplayAppMenu();
        ProcessMenuOption();
      }
    }

    public void InitializeData()
    {
      userAccountList = new List<UserAccount>
      {
        new UserAccount{Id =1, FullName = "Nadifa Abdigani", AccountNumber = 123456, CardNumber = 321321, CardPin = 123123, AccountBalance = 50000.00m, IsLocked = false},

        new UserAccount{Id =2, FullName = "Amaka Hope", AccountNumber = 456789, CardNumber = 654654, CardPin = 456456, AccountBalance = 4000.00m, IsLocked = false},

        new UserAccount{Id =3, FullName = "Femi Sunday", AccountNumber = 123555, CardNumber = 987987, CardPin = 789789, AccountBalance = 2000.00m, IsLocked = true},

      };
      _listOfTransactions = new List<Transaction>();
    }
    public void CheckUserCardNumberAndPassword()
    {
      bool isCorrectLogin = false;
      while(isCorrectLogin == false)
      {
        UserAccount inputAccount = AppScreen.UserLoginForm();
        AppScreen.LoginProgress();
        foreach(UserAccount account in userAccountList)
        {
          selectedAccount = account;
          if(inputAccount.CardNumber.Equals(selectedAccount.CardNumber))
          {
            selectedAccount.TotalLogin++;

            if(inputAccount.CardPin.Equals(selectedAccount.CardPin))
            {
              selectedAccount = account;

              if(selectedAccount.IsLocked || selectedAccount.TotalLogin > 3)
              {
                //Print a lock message
                AppScreen.PrintLockScreen();

              }
              else 
              {
                selectedAccount.TotalLogin =0;
                isCorrectLogin =true;
                break;
              }
            }
          }
          if(isCorrectLogin == false)
          {
              Utility.PrintMessage("\nInvalid card number or PIN.", false);
              selectedAccount.IsLocked = selectedAccount.TotalLogin == 3;
              if(selectedAccount.IsLocked)
              {
                AppScreen.PrintLockScreen();
              }
          }
          Console.Clear();
        }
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
        MakeWithdrawal();
        break;
      case (int)AppMenu.InternalTransfer:
        var internalTransfer = screen.InternalTransferForm();
        ProcessInternalTransfer(internalTransfer);
        break;
      case (int)AppMenu.ViewTransaction:
        ViewTransaction();
        break;
      case (int)AppMenu.Logout:
        AppScreen.LogOutProgress();
        Utility.PrintMessage("You have successfully logged out. Please collect your ATM Card.", true);
        Run();
        break;
      default:
        Utility.PrintMessage("Invalid Option:", false);
        break;
    }
  }
    public void CheckBalance()
    {
    Utility.PrintMessage($"Your account balance is: {Utility.FormatAmount(selectedAccount.AccountBalance)}", true);
    }
     public void PlaceDeposit()
    {
      Console.WriteLine("\nOnly multiple of 500 and 1000 ksh allowed.\n");
      var transaction_amt = Validator.Convert<int>($"amount {AppScreen.cur}");

      //simulate counting
      Console.WriteLine("\nChecking and Counting back notes.");
      Utility.PrintDotAnimation();
      Console.WriteLine("");

      //some guard cluase
      if(transaction_amt <= 0)
      {
        Utility.PrintMessage("Amount needs to be greater than zero. Try again.", false);
      }
      if(transaction_amt % 500 != 0)
      {
        Utility.PrintMessage($"Enter deposit amount in multiples of 500 or 1000. Try again.", false);
      }
      if(PreviewBankNotesCount(transaction_amt) == false)
      {
        Utility.PrintMessage($"You have cancelled your action.,", false);
        return;
      }
    //bind transcation details to transaction object
    InsertTransaction(selectedAccount.Id, TransactionType.Deposit, transaction_amt, "");

    //update account balance
    selectedAccount.AccountBalance += transaction_amt;

    //print success message
    Utility.PrintMessage($"Your deposit of {Utility.FormatAmount(transaction_amt)} was successfull.", true);

      
    }
     public void MakeWithdrawal()
    {
      var transaction_amt = 0;
      int selectedAmount = AppScreen.SelectAmount();
      if(selectedAmount == -1)
      {
        MakeWithdrawal();
        return;
      } 
      else if(selectedAmount != 0)
      {
       transaction_amt = selectedAmount;
      }
      else{
        transaction_amt = Validator.Convert<int>($"amount {AppScreen.cur}");
      }

      //input validation
      if(transaction_amt <= 0)
      {
        Utility.PrintMessage("Amount needs to be greater than zero. Try again.", false);
        return;

      }
      if(transaction_amt % 500 != 0)
      {
        Utility.PrintMessage($"You can only withdraw amount in multiples of 500 or 1000 ksh. Try again", false);
        return;
      }
      //Business logic validation
      if(transaction_amt > selectedAccount.AccountBalance)
      {
        Utility.PrintMessage($"Withdrawal failed. Your balance is too low to withdraw " +
        $"{Utility.FormatAmount(transaction_amt)}", false);
        return;
      }
    if((selectedAccount.AccountBalance - transaction_amt) < minimumKeptAmount)
    {
      Utility.PrintMessage($"Withdrawal failed. Your account needs to have " + $"minimum {Utility.FormatAmount(minimumKeptAmount)}", false);
      return;
    }
    //Bind withdrawal details to transaction object
    InsertTransaction(selectedAccount.Id, TransactionType.Withdrawal, transaction_amt, "");
    //update account balance
    selectedAccount.AccountBalance -= transaction_amt;
    //success message
    Utility.PrintMessage($"You have successfully withdrawn" + $" {Utility.FormatAmount(transaction_amt)}.", true);
      
  }

    private bool PreviewBankNotesCount(int amount)
    {
      int thousandNotesCount = amount / 1000;
      int fiveHundredNotesCount = (amount % 1000) / 500;

      Console.WriteLine("\nSummary");
      Console.WriteLine("-----");
      Console.WriteLine($"{AppScreen.cur}1000 X {thousandNotesCount} = {1000 * thousandNotesCount}");
      Console.WriteLine($"{AppScreen.cur}500 X {fiveHundredNotesCount} = {500 * fiveHundredNotesCount}");
      Console.WriteLine($"Total amount: {Utility.FormatAmount(amount)}\n\n");

      int opt = Validator.Convert<int>("1 to confirm");
      return opt.Equals(1);
    }

  public void InsertTransaction(long _UserBackAccountId, TransactionType _tranType, decimal _tranAmount, string _desc)
  {
    //create new transaction object
    var transaction = new Transaction()
    {
      TransactionId = Utility.GetTranactionId(),
      UserBackAccountId = _UserBackAccountId,
      TransactionDate = DateTime.Now,
      TransactionType = _tranType,
      TransactionAmount = _tranAmount,
      Description = _desc
    };
    //add transaction object to the list
    _listOfTransactions.Add(transaction);

  }
  public void ViewTransaction()
  {
    var filteredTransactionList  = _listOfTransactions.Where(t => t.UserBackAccountId == selectedAccount.Id).ToList();
    //check if there's a transaction
    if(filteredTransactionList.Count <= 0)
    {
      Utility.PrintMessage("You have no transaction yet.", true);
    }
    else
    {
      var table = new ConsoleTable("Id", "Transaction Date", "Type", "Descriptions", "Amount" + AppScreen.cur);
      foreach(var tran in filteredTransactionList)
      {
        table.AddRow(tran.TransactionId, tran.TransactionDate, tran.TransactionType, tran.Description, tran.TransactionAmount);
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
      Utility.PrintMessage("Amount needs to be more thaan zero. Try again", false);
      return;
    }
    //check sender's account balance
    if(internalTransfer.TransferAmount > selectedAccount.AccountBalance)
    {
      Utility.PrintMessage($"Transfer failed. You don't have enough balance" + $"to transfer {Utility.FormatAmount(internalTransfer.TransferAmount)}", false);
      return;
    }
    //check the minimum kept amount
    if((selectedAccount.AccountBalance - internalTransfer.TransferAmount) < minimumKeptAmount)
    {
      Utility.PrintMessage($"Transfer failed. Your account needs to have minimum" + $" {Utility.FormatAmount(minimumKeptAmount)}", false);
      return;
    }
    //check  receiver's account number is valid
    var selectedBankAccountReceiver = (from userAcc in userAccountList where userAcc.AccountNumber == internalTransfer.RecipientBankAccountNumber select userAcc).FirstOrDefault();

    if(selectedBankAccountReceiver == null)
    {
      Utility.PrintMessage("Transfer failed. Reciever bank account number is invalid", false);
      return;

    }
    //check receiver's name
    if(selectedBankAccountReceiver.FullName != internalTransfer.RecipientBankAccountName)
    {
      Utility.PrintMessage("Transfer failed.Recipient's bank account name does not match", false);
      return;
    }
    //add transaction to transaction record
    InsertTransaction(selectedAccount.Id, TransactionType.Transfer, internalTransfer.TransferAmount, "Transfered" + $"to {selectedBankAccountReceiver.AccountNumber} ({selectedBankAccountReceiver.FullName})");
    //update sender's account balance
    selectedAccount.AccountBalance -= internalTransfer.TransferAmount;

    //add transaction record-receiver
    InsertTransaction(selectedBankAccountReceiver.Id, TransactionType.Transfer, internalTransfer.TransferAmount, "Transfered from "+ $" {selectedAccount.AccountNumber} ({selectedAccount.FullName})");

    //update receiver's account balcance
    selectedBankAccountReceiver.AccountBalance += internalTransfer.TransferAmount;

    //print success meassage
    Utility.PrintMessage($"You have successfully transfered" +
     $" {Utility.FormatAmount(internalTransfer.TransferAmount)} to " +
     $"{internalTransfer.RecipientBankAccountName}", true);
  }

  }
}
// See https://aka.ms/new-console-template for more information

