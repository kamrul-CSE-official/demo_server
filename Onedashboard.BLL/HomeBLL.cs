using OneDashboard.DAL;
using OneDashboard.Model;

namespace OneDashboard.BLL
{
    public class HomeBLL
    {
        public readonly HomeDAL _homeDAL;

        public HomeBLL(HomeDAL homeDAL)
        {
            _homeDAL = homeDAL;
        }

    }
}
