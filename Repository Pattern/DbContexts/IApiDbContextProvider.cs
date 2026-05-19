using Microsoft.EntityFrameworkCore;

namespace xxx.DbContexts
{
    public interface IApiDbContextProvider
    {
        T Get<T>() where T : DbContext;
    }
}
