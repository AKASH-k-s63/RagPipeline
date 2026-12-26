using System;
using System.Collections.Generic;
using System.Text;

namespace RagPipeline.Application.DTO
{
    public class GenerateRequest
    {
        public required string Prompt { get; set; }
    }
    public class GenerateResponse
    {
        public required string Response { get; set; }
    }
}
