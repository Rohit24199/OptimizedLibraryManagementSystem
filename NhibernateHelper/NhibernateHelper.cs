using NHibernate;
using NHibernate.Cfg;
using NHibernate.Dialect.Function;

namespace LibraryManagementSystem.NhibernateHelper
{
    public class NhibernateHelper
    {

        static string filename = "hibernate.cfg.xml";

        public static ISessionFactory? _sessionFactory;

        public static ISessionFactory SessionFactory
        {
            get
            {
                if (_sessionFactory == null)
                {
                    var configuration = new Configuration();

                    configuration.Configure(filename);
                    configuration.AddAssembly(typeof(NhibernateHelper).Assembly);

                    _sessionFactory = configuration.BuildSessionFactory();

                }
                return _sessionFactory;
            }
        }
    }
}
