using Microsoft.EntityFrameworkCore;

namespace xxx.DbContexts
{
    public class ApiDbContextProvider : IApiDbContextProvider
    {
        protected IServiceProvider ServiceProvider { get; }

        public ApiDbContextProvider(IServiceProvider serviceProvider)
        {
            ServiceProvider = serviceProvider;
        }

        public T Get<T>()
            where T : DbContext
        {
            return ServiceProvider.GetRequiredService<T>();
        }
    }
}
