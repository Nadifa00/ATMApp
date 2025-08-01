using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Domain.Interfaces
{
  public interface IUserAccountActions
  {
    void CheckBalance();
    void PlaceDeposit();
    void MakeWithdrawal();

  }
}