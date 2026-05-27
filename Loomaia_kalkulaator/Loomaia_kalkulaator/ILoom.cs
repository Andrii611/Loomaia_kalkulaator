using System;
using System.Collections.Generic;
using System.Text;

namespace Loomaia_kalkulaator
{
    public interface ILoom
    {
        double ArvutaToiduvajadus();
        void KuvaInfo();
        string ToiduTuup { get; }   
        int Kogus { get; }             
    }
}
