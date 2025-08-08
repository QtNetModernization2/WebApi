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

namespace Microsoft.Test.E2E.AspNet.OData.Aggregation
{
    public class LinqToSqlDatabaseContext
    {
        public LinqToSqlDatabaseContext()
        {
            // Initialize with an empty list of customers
            this.Customers = new List<Customer>();
        }

        public IList<Customer> Customers { get; set; }
    }
}