
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System;

namespace GestionConcoursCore.NewFolder1
{
    public class DateLimiteFilter : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            DateTime dateLimite = new DateTime(2025, 6, 20); // Changez la date si nécessaire
            if (context.Controller is Controller controller)
            {
                controller.ViewBag.DateLimite = dateLimite;
            }


            base.OnActionExecuting(context);
        }
    }
}