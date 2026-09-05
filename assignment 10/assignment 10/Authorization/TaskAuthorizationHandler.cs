using assignment_10.Data;
using assignment_10.helper;
using assignment_10.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using System.Security.Claims;

namespace assignment_10.Authorization
{
    public class TaskAuthorizationHandler: AuthorizationHandler<OperationAuthorizationRequirement, TaskItem>
    {
        private readonly AppDbContext _context;

        public TaskAuthorizationHandler(AppDbContext context)
        {
            _context = context;
        }

        protected override async Task HandleRequirementAsync(
            AuthorizationHandlerContext context,
            OperationAuthorizationRequirement requirement,
            TaskItem resource)
        {
            var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

           
            if (resource.UserId.ToString() == userId)
            {
                context.Succeed(requirement);
                return;
            }

          
            if (context.User.IsInRole("Admin"))
            {
                context.Succeed(requirement);
                return;
            }

       
            if (context.User.IsInRole("Moderator"))
            {
                if (requirement.Name == Operations.Update.Name)
                {
                    context.Succeed(requirement);
                    return;
                }

          
                if (requirement.Name == Operations.Delete.Name)
                {
                    var owner = await _context.Users.FindAsync(resource.UserId);

                    if (owner is not null && owner.Role != "Admin")
                    {
                        context.Succeed(requirement);
                    }
                }
            }

        }
    }
}