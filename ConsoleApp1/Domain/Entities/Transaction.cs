using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConsoleApp1.Domain.Enums;

namespace ConsoleApp1.Domain.Entities
{
  public class Transaction
  {
   public long TransactionId { get; set; }
   public long UserBackAccountId { get; set; }
   public DateTime  TransactionDate { get; set; }
   public TransactionType  TransactionType { get; set; }
  required public string Description { get; set; }
   public Decimal TransactionAmount { get; set; }
  }
}