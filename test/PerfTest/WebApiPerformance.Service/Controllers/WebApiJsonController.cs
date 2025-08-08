//-----------------------------------------------------------------------------
// <copyright file="WebApiJsonController.cs" company=".NET Foundation">
//      Copyright (c) .NET Foundation and Contributors. All rights reserved.
//      See License.txt in the project root for license information.
// </copyright>
//------------------------------------------------------------------------------

using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;

namespace WebApiPerformance.Service
{
    public class WebApiJsonController : ControllerBase
    {
        [HttpGet]
        public IEnumerable<ClassA> Get()
        {
            int n;
            string nValue = HttpContext.Request.Query["n"].FirstOrDefault();
            n = int.TryParse(nValue, out n) ? n : 10;
            return TestRepo.GetAs(n);
        }
    }
}