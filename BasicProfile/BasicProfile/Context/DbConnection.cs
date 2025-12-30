using System;
using System.Collections.Generic;
using System.Text;

namespace BasicProfile.Context
{
    public class DbConnection
    {
        protected string connectionString { get; }

        protected DbConnection()
        {
            connectionString = Properties.Settings.Default.Connections;
        }

        protected DbConnection(string connectionString)
        {
            this.connectionString = connectionString;
        }
    }
}
