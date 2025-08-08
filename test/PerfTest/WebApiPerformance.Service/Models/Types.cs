//-----------------------------------------------------------------------------
// <copyright file="Types.cs" company=".NET Foundation">
//      Copyright (c) .NET Foundation and Contributors. All rights reserved. 
//      See License.txt in the project root for license information.
// </copyright>
//------------------------------------------------------------------------------

using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace WebApiPerformance.Service
{
    public class ClassAModel
    {
        [Key]
        public string Name { get; set; }

        public ComplexPolyModel Poly { get; set; }

        public List<ComplexPolyBModel> Polys { get; set; }
    }

    public class ClassBModel : ClassAModel
    {
        public string Test { get; set; }
    }

    public class ClassCModel : ClassAModel
    {
        public string Test2 { get; set; }
    }

    public interface ITest
    {
        string Name { get; }
    }

    public class TestImpl : ITest
    {
        public string Name { get; set; }
    }

    public class ComplexPolyModel
    {
        public string Name { get; set; }
    }

    public class ComplexPolyBModel : ComplexPolyModel
    {
        public string Taste { get; set; }

        public string Prop1 { get; set; }

        public string Prop2 { get; set; }

        public string Prop3 { get; set; }

        public string Prop4 { get; set; }

        public ComplexPolyBModel()
        {
            Prop1 = "One";
            Prop2 = "Two";
            Prop3 = "Three";
            Prop4 = "Four";
        }
    }

    public class ComplexPolyCModel : ComplexPolyBModel
    {
        public int Age { get; set; }
    }
}