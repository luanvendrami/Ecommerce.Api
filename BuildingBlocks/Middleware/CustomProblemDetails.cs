using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BuildingBlocks.Middleware
{
    internal class CustomProblemDetails : ProblemDetails
    {
        public string Method { get; set; } = string.Empty;
        public string File { get; set; } = string.Empty;
        public int Line { get; set; } = 0;
        public string StackTrace { get; set; } = string.Empty;
    }
}