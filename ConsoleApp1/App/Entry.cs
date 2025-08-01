using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using ConsoleApp1.UI;

namespace ConsoleApp1.App
{
  class Entry
  {
    static void Main(string[] args) 
    {
     
     ATMApp atmApp = new ATMApp();
     atmApp.InitializeData();
     atmApp.Run();

    }

  }
}

