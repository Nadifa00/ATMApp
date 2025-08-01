using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConsoleApp1.Domain.Enums;

namespace ConsoleApp1.Domain.Interfaces
{
  public interface iTransaction
  {
    void InsertTransaction(long _UserBackAccountId, TransactionType _tranType, decimal _tranAmount, string _desc);
    void ViewTransaction();
  }
}