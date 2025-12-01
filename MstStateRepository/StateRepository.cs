using Data.Repository.Interface;
using Global.Entity;
using System.Data;
using Dapper;


namespace Data.Repository
{
    public class StateRepository : IStateRepository
    {
        private readonly IDbConnection _dbConnection;

        public StateRepository(IDbConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }

        public async Task<IEnumerable<StateModel>> GetAllAsync()
        {
            return await _dbConnection.QueryAsync<StateModel>("spGetAllStates", commandType: CommandType.StoredProcedure);
        }

        public async Task<StateModel> GetByIdAsync(long id)
        {
            return await _dbConnection.QueryFirstOrDefaultAsync<StateModel>("spGetStateByID", new { Id = id }, commandType: CommandType.StoredProcedure);
        }

        public async Task<(string ErrorMessage, int Code)> AddAsync(StateModel state)
        {
            var parms = new
            {
                state.StateCode,
                state.State,
                state.CountryCode,
                state.CersaiStateCode,
                state.ActiveFlag,
                CreatedBy = state.CreatedBy
            };
            var response = await _dbConnection.QueryFirstOrDefaultAsync<(string msg, int code)>("spAddState", parms, commandType: CommandType.StoredProcedure);
            return response;
        }

        public async Task<int> UpdateAsync(StateModel state)
        {
            var parms = new
            {
                state.ID,
                state.StateCode,
                state.State,
                state.CountryCode,
                state.CersaiStateCode,
                state.ActiveFlag,
                ModifiedBy = state.ModifiedBy
            };

            return await _dbConnection.ExecuteAsync("spUpdateState", parms, commandType: CommandType.StoredProcedure);
        }

        public async Task<int> DeleteAsync(long id)
        {
            return await _dbConnection.ExecuteAsync("spDeleteState", new { Id = id }, commandType: CommandType.StoredProcedure);
        }
    }

}
