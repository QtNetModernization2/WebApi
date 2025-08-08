//-----------------------------------------------------------------------------
// <copyright file="LinqToSqlDatabaseContext.cs" company=".NET Foundation">
//      Copyright (c) .NET Foundation and Contributors. All rights reserved.
//      See License.txt in the project root for license information.
// </copyright>
//------------------------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace Microsoft.Test.E2E.AspNet.OData.Aggregation
{
    // Simplified implementation of Table<T> for .NET 8.0
    public class Table<T> : List<T> where T : class, new()
    {
    }

    // Simplified implementation of DataContext for .NET 8.0
    public class DataContext : IDisposable
    {
        protected string connectionString;

        protected DataContext(string connectionString)
        {
            this.connectionString = connectionString;
        }

        protected Table<T> GetTable<T>() where T : class, new()
        {
            return new Table<T>();
        }

        public void Dispose()
        {
            // Cleanup resources if needed
        }
    }

    public class LinqToSqlDatabaseContext : DataContext
    {
        public LinqToSqlDatabaseContext() :
            base("Data Source=.;Initial Catalog=L2S;Integrated Security=true")
        {
            this.Customers = GetTable<Customer>();
        }

        public Table<Customer> Customers { get; set; }
    }
}