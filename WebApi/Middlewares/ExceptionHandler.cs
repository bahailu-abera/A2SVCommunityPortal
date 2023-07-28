using System.Net;
using System.Text.Json;

using Application.Common;
using Application.Common.Exceptions;

using MediatR;


namespace WebApi.Middlewares
{
    public class ExceptionHandler
    {
        public readonly RequestDelegate _next;
        public readonly IHostEnvironment _env;
        public readonly ILogger<ExceptionHandler> _logger;
        private const string _errorMessageTemplate = "An error occurred: {ex.Message}. Exception type: {ex.GetType}";

        public static JsonSerializerOptions Options { get; set; } =
            new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

        private CommonResponse<Unit> Response { get; set; }

        public ExceptionHandler(RequestDelegate next,
                                ILogger<ExceptionHandler> logger, IHostEnvironment env)
        {
            _env = env;
            _next = next;
            _logger = logger;

        }

        public async Task InvokeAsync(HttpContext context)
        {
            bool failed = false;

            try
            {
                await _next(context);
            }
            catch (ValidationException ex)
            {
                failed = true;

                context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
                _logger.LogError(ex, _errorMessageTemplate, ex.Message, ex.GetType());

                Response = CommonResponse<Unit>.FailureWithError(ex.Message, ex.Errors);
            }
            catch (NotFoundException ex)
            {
                failed = true;
                context.Response.StatusCode = (int)HttpStatusCode.NotFound;
                _logger.LogError(ex, _errorMessageTemplate, ex.Message, ex.GetType());
                Response = CommonResponse<Unit>.Failure(ex.Message);

            }
            catch (BadRequestException ex)
            {
                failed = true;
                context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
                _logger.LogError(ex, _errorMessageTemplate, ex.Message, ex.GetType());
                Response = CommonResponse<Unit>.Failure(ex.Message);
            }
            catch (IdentityException ex)
            {
                failed = true;
                context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
                _logger.LogError(ex, _errorMessageTemplate, ex.Message, ex.GetType());
                Response = CommonResponse<Unit>.FailureWithError(ex.Message, ex.Errors);
            }
            catch (ApplicationException ex)
            {
                failed = true;
                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                _logger.LogError(ex, _errorMessageTemplate, ex.Message, ex.GetType());
                Response = CommonResponse<Unit>.Failure(ex.Message);

            }
            catch (Exception ex)
            {
                failed = true;
                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                _logger.LogError(ex, _errorMessageTemplate, ex.Message, ex.GetType());
                Response = CommonResponse<Unit>.Failure(ex.Message);
            }
            finally
            {
                if (failed)
                {
                    context.Response.ContentType = "application/json";
                    string json = JsonSerializer.Serialize(Response, Options);
                    await context.Response.WriteAsync(json);
                }
            }
        }
    }
}
