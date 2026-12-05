using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace UserManagmentInfra.Contract
{
    public interface ICostomService<T>
    {
        int Add (T model);
        bool Delete (int id);
        T Get (int id);
        List<T> GetAll ();
        T Update (T model);
    }
}
