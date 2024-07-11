using DynaFunctor.Domain.Entities;

namespace DynaFunctor.Domain.Services
{
    public interface IQueryService
    {
        List<DataEntry> LoadData(Query query);
    }
}
