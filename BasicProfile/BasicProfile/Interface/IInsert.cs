using System;
using System.Collections.Generic;
using System.Text;

namespace BasicProfile.Interface
{
    public interface IInsert<T>
    {
        Task Insert(T item);
    }
}
