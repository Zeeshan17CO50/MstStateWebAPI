using Global.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceLayer.Interface
{
    public interface IStateService
    {
        Task<IEnumerable<StateModel>> GetAllStateAsync();
        Task<StateModel> GetStateByIdAsync(long id);
        Task<(string ErrorMessage, int Code)> AddStateAsync(StateModel state);
        Task<int> UpdateStateAsync(StateModel state);
        Task<int> DeleteStateAsync(long id);
    }
}
