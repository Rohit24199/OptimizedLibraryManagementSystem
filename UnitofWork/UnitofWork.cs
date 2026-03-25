using NHibernate;




namespace LibraryManagementSystem.UnitofWork
{
    public class UnitofWork : IUnitofWork
    {
        private readonly ISessionFactory _sessionFactory;
        private ITransaction? _transaction;

        public NHibernate.ISession Session { get; private set; }

        public UnitofWork(ISessionFactory sessionFactory)
        {
            _sessionFactory = sessionFactory;
            Session = _sessionFactory.OpenSession();
        }

        public async Task BeginTransactionAsync()
        {
            _transaction = Session.BeginTransaction();
            await Task.CompletedTask;
        }

        public async Task CommitAsync()
        {
           if(_transaction!=null)
            {
                await _transaction.CommitAsync();
            }
        } 

        public async Task RollbackAsync()
        {
            if (_transaction != null)
            {
                await _transaction.RollbackAsync();
            }
        }
    }
}
