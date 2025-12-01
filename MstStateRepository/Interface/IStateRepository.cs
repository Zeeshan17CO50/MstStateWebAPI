using Global.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Repository.Interface
{
    public interface IStateRepository
    {
        Task<IEnumerable<StateModel>> GetAllAsync();
        Task<StateModel> GetByIdAsync(long id);
        Task<(string ErrorMessage, int Code)> AddAsync(StateModel state);
        Task<int> UpdateAsync(StateModel state);
        Task<int> DeleteAsync(long id);
    }
}
