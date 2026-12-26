using RagPipeline.Application.Models;
//using System;
//using System.Collections.Generic;
//using System.Text;

//namespace RagPipeline.Application.IService
//{
//    public interface IDocumentEmbeddingService
//    {
//        Task<List<DocumentChunk>> GenerateEmbeddingsAsync(string folderPath);
//    }
//}
using RagPipeline.Application.Models;

namespace RagPipeline.Application.Interfaces;

public interface IDocumentEmbeddingService
{
    Task<List<DocumentChunk>> GenerateEmbeddingsAsync(
        string folderPath);
}