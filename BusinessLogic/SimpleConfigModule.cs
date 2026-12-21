using Ninject.Modules;
using DataAccessLayer;

namespace BusinessLogic
{
    public class SimpleConfigModule : NinjectModule
    {
        public override void Load()
        {
            Bind<IRepository>().To<EfRepository>().InSingletonScope();

            //Bind<IRepository>().To<DapperRepository>().InSingletonScope();
        }
    }
}