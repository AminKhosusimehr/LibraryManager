using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpProject
{
    internal interface MYcontacts
    {
        bool Insert(string Name, string Family, int Age, string Phone, string Address, string Email);
        bool Update(int ContactID,string Name, string Family, int Age, string Phone, string Address, string Email);
        bool Delete (int ContactID);
        DataTable ShowAll();
        DataTable ShowColumn(int ContactID);
    }
}
