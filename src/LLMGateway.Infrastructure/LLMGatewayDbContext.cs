using Microsoft.EntityFrameworkCore; 
  
namespace LLMGateway.Infrastructure;  
  
/// <summary>  
/// Entity Framework DbContext for the LLM Gateway  
/// </summary>  
public class LLMGatewayDbContext : DbContext  
{  
    public LLMGatewayDbContext(DbContextOptions<LLMGatewayDbContext> options) : base(options)  
    {  
    }  
} 
