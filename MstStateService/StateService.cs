using Data.Repository.Interface;
using Global.Entity;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using ServiceLayer.Interface;
using System.Data;

namespace ServiceLayer
{
    public class StateService: IStateService
    {
        private readonly IStateRepository _mstStateRepository;
        private readonly ILogger<StateService> _logger;

        public StateService(IStateRepository mstStateRepository, ILogger<StateService> logger)
        {
            _mstStateRepository = mstStateRepository;
            _logger = logger;
        }

        public async Task<IEnumerable<StateModel>> GetAllStateAsync()
        {
            _logger.LogInformation("Fetching all states");
            return await _mstStateRepository.GetAllAsync(); 
        }
        public async Task<StateModel> GetStateByIdAsync(long id)
        {
            _logger.LogInformation("Fetching state with ID: {ID}", id);
            return await _mstStateRepository.GetByIdAsync(id);
        }

        public async Task<(string ErrorMessage, int Code)> AddStateAsync(StateModel state)
        {
            _logger.LogInformation("Adding a new state with StateCode: {StateCode}", state.StateCode);
            var result = await _mstStateRepository.AddAsync(state);

            if (result.Code == 200)
            {
                _logger.LogInformation("State added successfully with StateCode: {StateCode}", state.StateCode);
            }
            else
            {
                _logger.LogWarning("Failed to add state: {ErrorMessage}", result.ErrorMessage);
            }

            return result;
        }
        public async Task<int> UpdateStateAsync(StateModel state)
        {
            _logger.LogInformation("Updating state with ID: {ID}", state.ID);
            _logger.LogInformation("State updated successfully");
            return await _mstStateRepository.UpdateAsync(state);
        }

        public async Task<int> DeleteStateAsync(long id)
        {
            _logger.LogInformation("Deleting state with ID: {ID}", id);
            _logger.LogInformation("State deleted successfully");
            return await _mstStateRepository.DeleteAsync(id);
        }

    }
}
