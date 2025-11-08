using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATMApp.Domain.Interfaces
{
    public interface IUserAccountActions
    {
        //i will put here the core banking features
        void CheckBalance();
        void PlaceDeposit();
        void MakeWithDrawal();

    }
}
