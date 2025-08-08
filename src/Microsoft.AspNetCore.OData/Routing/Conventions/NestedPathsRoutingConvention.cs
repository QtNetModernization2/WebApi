//-----------------------------------------------------------------------------
// <copyright file="NestedPathsRoutingConvention.cs" company=".NET Foundation">
//      Copyright (c) .NET Foundation and Contributors. All rights reserved.
//      See License.txt in the project root for license information.
// </copyright>
//------------------------------------------------------------------------------

using System.Collections.Generic;
using Microsoft.AspNet.OData.Adapters;
using Microsoft.AspNet.OData.Extensions;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Routing;
using Microsoft.OData.UriParser;

namespace Microsoft.AspNet.OData.Routing.Conventions
{
    /// <summary>
    /// An implementation of <see cref="IODataRoutingConvention"/> that handles GET requests with arbitrarily nested paths.
    /// </summary>
    public partial class NestedPathsRoutingConvention
    {
        /// <summary>
        /// Selects the action for OData requests.
        /// </summary>
        /// <remarks>This signature uses types that are AspNetCore-specific.</remarks>
        public string SelectAction(RouteContext routeContext, SelectControllerResult controllerResult, IEnumerable<ControllerActionDescriptor> actionDescriptors)
        {
            return SelectActionImpl(
                routeContext.HttpContext.ODataFeature().Path,
                new WebApiControllerContext(routeContext, controllerResult),
                new WebApiActionMap(actionDescriptors));
        }

        /// <summary>
        /// Implementation of selecting an action based on the OData path.
        /// </summary>
        /// <param name="path">The OData path.</param>
        /// <param name="controllerContext">The controller context.</param>
        /// <param name="actionMap">The action map.</param>
        /// <returns>The name of the selected action, or null if no action matches.</returns>
        private string SelectActionImpl(ODataPath path, WebApiControllerContext controllerContext, WebApiActionMap actionMap)
        {
            // Default implementation
            return null;
        }
    }
}