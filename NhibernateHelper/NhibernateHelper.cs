using NHibernate;
using NHibernate.Cfg;

namespace LibraryManagementSystem.NhibernateHelper
{
    public class NhibernateHelper
    {

        public static ISessionFactory? _sessionFactory;

        public static ISessionFactory SessionFactory
        {
            get
            {
                if (_sessionFactory == null)
                {
                    var configuration = new Configuration();

                    configuration.Configure("hibernate.cfg.xml");
                    configuration.AddAssembly(typeof(NhibernateHelper).Assembly);

                    _sessionFactory = configuration.BuildSessionFactory();

                }
                return _sessionFactory;
            }
        }
    }
}
