using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.OpenApi;

namespace Libra.Api.OpenApi
{
    internal sealed class StandardResponsesOperationTransformer : IOpenApiOperationTransformer
    {
        public async Task TransformAsync(
            OpenApiOperation operation,
            OpenApiOperationTransformerContext context,
            CancellationToken cancellationToken)
        {
            operation.Responses ??= new OpenApiResponses();

            var metadata = context.Description.ActionDescriptor.EndpointMetadata;

            bool allowAnonymous = metadata.OfType<AllowAnonymousAttribute>().Any();

            bool hasRequestInput = operation.RequestBody is not null || operation.Parameters?.Count > 0;

            bool hasSpecificAuthorization = metadata
                .OfType<AuthorizeAttribute>()
                .Any(attribute =>
                    !string.IsNullOrWhiteSpace(attribute.Roles) ||
                    !string.IsNullOrWhiteSpace(attribute.Policy));

            bool hasRateLimiting = metadata.OfType<EnableRateLimitingAttribute>().Any();

            var problemDetailsSchema =
                await context.GetOrCreateSchemaAsync(
                    typeof(ProblemDetails),
                    parameterDescription: null,
                    cancellationToken);

            if (hasRequestInput)
            {
                AddProblemResponse(
                    operation,
                    "400",
                    "Gönderilen istek geçerli değil.",
                    problemDetailsSchema);
            }

            if (!allowAnonymous)
            {
                AddResponse(
                    operation,
                    "401",
                    "Geçerli bir access token gönderilmedi.");
            }

            if (hasSpecificAuthorization)
            {
                AddResponse(
                    operation,
                    "403",
                    "Kullanıcının bu işlem için yetkisi bulunmuyor.");
            }

            if (hasRateLimiting)
            {
                AddResponse(
                    operation,
                    "429",
                    "Çok fazla istek gönderildi.");
            }

            AddProblemResponse(
                operation,
                "500",
                "Beklenmeyen bir sunucu hatası oluştu.",
                problemDetailsSchema);
        }

        private static void AddResponse(
            OpenApiOperation operation,
            string statusCode,
            string description)
        {
            if (operation.Responses!.ContainsKey(statusCode))
                return;

            operation.Responses[statusCode] = new OpenApiResponse
            {
                Description = description
            };
        }

        private static void AddProblemResponse(
            OpenApiOperation operation,
            string statusCode,
            string description,
            IOpenApiSchema problemDetailsSchema)
        {
            if (operation.Responses!.ContainsKey(statusCode))
                return;

            operation.Responses[statusCode] = new OpenApiResponse
            {
                Description = description,
                Content = new Dictionary<string, OpenApiMediaType>
                {
                    ["application/problem+json"] = new()
                    {
                        Schema = problemDetailsSchema
                    }
                }
            };
        }
    }
}
