using DataAccessLayer.Abstract;
using DataAccessLayer.Concrete.Repositories;
using EntitiyLayer.Concrete;

namespace DataAccessLayer.EntitiyFramvork
{
    public class EfAboutDal:GenericRepository<About>,IAboutDal
    {
    }
}
