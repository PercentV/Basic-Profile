using System;
using System.Collections.Generic;
using System.Text;

namespace BasicProfile.Interface
{
    public interface IUpdate<T>
    {
        void Update(string id, T item);
    }
}
