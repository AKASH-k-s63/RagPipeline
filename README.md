# RagPipeline
RagPipeline
A .NET-based Retrieval-Augmented Generation (RAG) application using Ollama for embeddings and text generation, and Qdrant as the vector database. The project is currently a working basic RAG prototype.
Current status
- [x] .NET solution created with API, Application, and Infrastructure projects.
- [x] Clean Architecture-style project separation and dependency injection.
- [x] Docker network and containers configured for the API, Ollama, and Qdrant.
- [x] Text documents loaded from the local knowledge-base folder.
- [x] Documents split into chunks using a configurable chunk size and overlap.
- [x] Embeddings generated using Ollama's nomic-embed-text model.
- [x] 768-dimensional embeddings stored in the Qdrant knowledge_base collection.
- [x] Semantic search implemented using Qdrant.
- [x] Retrieved chunks passed as context to the Qwen model through Ollama.
- [x] RAG response returns the generated answer and retrieved source chunks.
- [x] POST /api/ai/ask implemented and successfully tested.
- [x] Solution build succeeded after adding the RAG endpoint.
Technology stack
Area	Technology
Backend	.NET 11 / ASP.NET Core Web API
Application architecture	API, Application, Infrastructure projects
LLM runtime	Ollama
Generation model	qwen2.5:1.5b-instruct
Embedding model	nomic-embed-text
Vector database	Qdrant
Containerization	Docker
API exploration	Scalar / OpenAPI
Solution layout
The solution contains these projects:
|   .dockerignore
|   Dockerfile
|   New Text Document.txt
|   project-structure.txt
|   RagPipeline.slnx
|   
+---Documents
|   \---KnowledgeBase
|           document1.txt
|           document2.txt
|           document3.txt
|           document4.txt
|           
+---RagPipeline.Api
|   |   appsettings.Development.json
|   |   appsettings.json
|   |   Program.cs
|   |   RagPipeline.Api.csproj
|   |   RagPipeline.Api.csproj.user
|   |   RagPipeline.Api.http
|   |   
|   |
|   |               
|   +---Controller
|   |       AiController.cs
|   |       AiRagController.cs
|   |       DcoumnetController.cs
|   |       

|   \---Properties
|           launchSettings.json
|           
+---RagPipeline.Application
|   |  
|   |   RagPipeline.Application.csproj
|   |   

|   |               
|   +---DTO
|   |       GenerateRequest.cs
|   |       
|   +---IService
|   |       IDcoumentLoader.cs
|   |       IDocumentEmbeddingService.cs
|   |       IDocumentIngestionService.cs
|   |       IDocumentSearchService.cs
|   |       IEmbeddingService.cs
|   |       ILLMService.cs
|   |       IRagService.cs
|   |       
|   +---Models
|   |       Docschunk.cs
|   |       DocumentSearchRequest.cs
|   |       DocumentSearchResult.cs
|   |       EmbeddingResponse.cs
|   |       IDocumentVectorStore.cs
|   |       RagResponse.cs
|   |       
|   \---services
|           DcoumentService.cs
|           DocumentEmbeddingService .cs
|           DocumentIngestionService .cs
|           RagService .cs
|           TextChunker.cs
|           
\---RagPipeline.Infrastructure
    |  
    |   RagPipeline.Infrastructure.csproj
    |   
    |                   
    +---Ollama
    |   |   OllamaOptions.cs
    |   |   
    |   +---Client
    |   \---OllamaOp
    |           OllamaClient.cs
    |           OLlamaEmbeddingService.cs
    |           
    \---Qdrant
            QdrantDocumentSearchService .cs
            QdrantDocumentVectorStore.cs
            

This is a high-level layout based on the components implemented so far; additional files and folders may exist.
RAG workflow
1. Document ingestion
1. Read .txt files from Documents/KnowledgeBase.
2. Split document text into chunks (currently configured with a 500-character chunk size and 100-character overlap).
3. Generate an embedding for each chunk using Ollama's nomic-embed-text model.
4. Store each vector and its metadata in the Qdrant knowledge_base collection.
Stored payload metadata includes:
- documentName
- chunkIndex
- content
2. Question answering
1. Client sends a question to the AI API.
2. The question is converted into an embedding.
3. Qdrant returns the five most similar chunks.
4. The RAG service builds a prompt containing the retrieved context and the question.
5. Ollama's Qwen model generates an answer using that context.
6. The API returns the answer and retrieved sources.
API endpoint
Ask a question
Endpoint: POST /api/ai/ask

Request:
{
  "query": "How can I improve database read performance in EF Core?"
}
Response shape:
{
  "question": "How can I improve database read performance in EF Core?",
  "answer": "Use AsNoTracking for read-only queries to disable change tracking and reduce overhead.",
  "sources": [
    {
      "documentName": "document3.txt",
      "chunkIndex": 0,
      "content": "...",
      "score": 0.556
    }
  ]
}
The answer and score above illustrate the response shape and a previously tested example; similarity scores are ranking signals, not confidence percentages.
Docker environment
The following container names and network have been used:
Component	Container	Network / ports
Ollama	local-llm	rag-network; internal port 11434
Qdrant	rag-qdrant	rag-network; host port 6333, gRPC 6334
API	ragpipeline-api	rag-network; host port 8080 mapped to container port 9080
The API container should reach Ollama using http://local-llm:11434/ and Qdrant using host rag-qdrant on gRPC port 6334.

Qdrant data is stored in the Docker volume qdrant_storage.

Example commands (run from the solution root):
docker network create rag-network

docker volume create qdrant_storage
These resources may already exist. Do not recreate or remove existing containers or volumes just to repeat setup commands.
Configuration notes
The local development configuration has used these Ollama settings:
{
  "Ollama": {
    "BaseUrl": "http://localhost:11434/",
    "Model": "qwen2.5:1.5b-instruct",
    "EmbeddingModel": "nomic-embed-text"
  }
}
For the API running inside Docker, override the Ollama URL with:
-e Ollama__BaseUrl=http://local-llm:11434/
Do not use localhost for Ollama from inside the API container; inside a container, localhost refers to that same container.
Known limitations and next steps
The basic RAG flow works, but this is not yet production-ready. Planned work:
1. Improve chunking so chunks respect paragraph and sentence boundaries.
2. Improve retrieval relevance; add a configurable similarity threshold and evaluate results.
3. Add support for PDF, then DOCX, document text extraction.
4. Implement an authenticated document-upload endpoint.
5. Save uploaded originals to persistent storage rather than only inside the API container filesystem.
6. Automatically process newly uploaded documents and add their embeddings to Qdrant.
7. Keep the public question-answering endpoint separate from admin/testing endpoints.
8. Add validation, upload-size limits, rate limiting, logging, error handling, and authorization.
9. Propagate cancellation tokens through the RAG, retrieval, and generation services.
10. Add tests and evaluate answer grounding and hallucination handling.
Important: Adding documents to a RAG knowledge base is not model training or fine-tuning. The model weights remain unchanged; the application retrieves newly indexed document chunks and supplies them as context when answering questions.
Build
Run from the solution directory:
dotnet build RagPipeline.slnx
Current milestone
Milestone reached: A basic end-to-end RAG pipeline is implemented and the POST /api/ai/ask endpoint has returned a generated answer with retrieved source chunks.

Next planned milestone: Dynamic document upload, persistent file storage, automatic ingestion, and indexing into Qdrant.
