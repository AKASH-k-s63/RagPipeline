using System;
using System.Collections.Generic;
using System.Text;

namespace RagPipeline.Application.IService
{
    public interface ILLMService
    {
        Task<string> GenerateAsync(string prompt,CancellationToken cancellationToken = default);
    }
}
