namespace LibraryManagementSystem.UnitofWork
{
    public interface IUnitofWork
    {

        NHibernate.ISession Session { get; }
        Task BeginTransactionAsync();
        Task CommitAsync();
        Task RollbackAsync();
    }
}
