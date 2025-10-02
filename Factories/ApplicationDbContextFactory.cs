using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Oracle.EntityFrameworkCore;
using Mottu.PatioAPI.Data;


namespace ApiProdutos.Factories
{
    public class ApplicationDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
    {
        public ApplicationDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
            optionsBuilder.UseOracle("User Id=rm556221;Password=120705;Data Source=oracle.fiap.com.br:1521/ORCL");

            return new ApplicationDbContext(optionsBuilder.Options);
        }
    }
}
