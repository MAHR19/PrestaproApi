using PrestaproApi.Domain.Entities.Sql;

namespace PrestaproApi.Domain.Repositories
{
    public interface IInversionsRepository
    {
        Task CreateInversionAsync(Inversion inversion);
    }
}
