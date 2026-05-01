using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using ERP.Models;
using Microsoft.Data.SqlClient;
using static Google.Api.Gax.Grpc.Gcp.AffinityConfig.Types;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace ERP.Middleware
{

    public class ExceptionLoggingMiddleware
    {
        private readonly RequestDelegate _next;

        public ExceptionLoggingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {

                context.Response.OnStarting(() =>
                {
                    context.Response.Headers.Remove("X-Powered-By");
                    context.Response.Headers.Remove("Server");
                    return Task.CompletedTask;
                });

                await _next(context);
            }
            catch (Exception ex)
            {
                LogExceptionToDatabase(ex, context.Request.Path, context.User?.Identity?.Name);
                context.Response.Redirect("/Error");
            }
        }

        private void LogExceptionToDatabase(Exception ex, string requestPath, string userName)
        {
            DB database = new DB();
            try
            {
                if (string.IsNullOrEmpty(userName))
                {
                    userName = "Not Login";
                }
                string insertQuery = " LogException @Timestamp , @ExceptionMessage , @StackTrace , @InnerException , @RequestUrl ,  @User , @MachineName ";


                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@Timestamp", DateTime.UtcNow),
                    new SqlParameter("@ExceptionMessage", ex.Message),
                    new SqlParameter("@StackTrace", ex.StackTrace),
                    new SqlParameter("@InnerException", (object)ex.InnerException?.ToString() ?? DBNull.Value),
                    new SqlParameter("@RequestUrl", requestPath),
                    new SqlParameter("@User", userName ),
                    new SqlParameter("@MachineName", Environment.MachineName)
                };

                object insertedIdentity = database.ExecuteValue(insertQuery, parameters);

            }
            catch (Exception)
            {
                throw;
            }
            finally { }
        }
    }
}


