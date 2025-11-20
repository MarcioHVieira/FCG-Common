namespace Fcg.Common.Repositories.Interfaces
{
    public interface IUnitOfWork
    {
        Task Salvar(CancellationToken cancellationToken = default);
    }
}
