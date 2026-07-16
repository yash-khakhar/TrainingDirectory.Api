## TrainingDirectory.Api  
A specialized internal microservice built with ASP.NET Core 10.0. This project serves as a concrete demonstration and dummy endpoint for evaluating synchronous Inter-Service Communication using IHttpClientFactory and HttpClient bindings in a distributed .NET architecture.  

## 🛠 Role in Ecosystem Architecture  
In the TraineeManagement system, services frequently need to share or fetch lookup data synchronously. The TrainingDirectory.Api acts as an isolated downstream directory service, responding to internal HTTP requests originating from the primary TraineeManagement.api. 
```bash  
┌──────────────────────┐                     ┌──────────────────────┐
│ TraineeManagement.api│ ──────────────────► │ TrainingDirectory.Api│
└──────────────────────┘  (Synchronous HTTP  └──────────────────────┘
                          via HttpClient)     [ This Project ]
                                              Responds with Directory
                                              or Metadata Payloads  
```  

## 🚀 Key Responsibilities  
* Inter-Service Demo Endpoint: Provides mock directory data, configuration configurations, and reference points to demonstrate clean, decoupled API-to-API telemetry. 
* Decoupled Architecture Verification: Validation target for validating the API Gateway's internal routing capabilities and reverse proxy forwarding logic.  
* Performance Benchmarking: Serves as a low-overhead runtime container to profile internal request latency, network serialization overhead, and connection pooling behaviors.  

## ⚙️ Tech Stack & Dependencies  
* Framework: C# and ASP.NET Core 10.0 Minimal APIs / Web API  
* Communication Pattern: Synchronous Request-Response via JSON-over-HTTP 
* Integration Tooling: Built to interface with .NET's native IHttpClientFactory policies (such as Polly-based retries and circuit breakers configured on the caller side) 
* Shared Contracts: Leverages TraineeManagement.Shared to guarantee structural type-safety during cross-network payload serialization  

## Running the Worker Locally  
1. Restore dependencies:  
```bash  
dotnet restore  
```  
2. Execute the project:  
```bash  
dotnet run  
```  