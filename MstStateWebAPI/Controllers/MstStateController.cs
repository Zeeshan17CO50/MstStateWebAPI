using Data.Repository;
using Data.Repository.Interface;
using Global.Entity;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ServiceLayer;
using ServiceLayer.Interface;

namespace MstStateWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MstStateController : ControllerBase
    {
        private readonly IStateService _mstStateService;
        private readonly ILogger<MstStateController> _logger;

        public MstStateController(IStateService mstStateService, ILogger<MstStateController> logger)
        {
            _mstStateService = mstStateService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<StateModel>>> GetAllStates()
        {
            _logger.LogInformation("GET request received for all states.");
            var result = await _mstStateService.GetAllStateAsync();
            return Ok(result);
        }

        [HttpGet("{id:long}")]
        public async Task<ActionResult<StateModel>> GetStateById(long id)
        {
            _logger.LogInformation("GET request received for state with ID: {ID}", id);
            var state = await _mstStateService.GetStateByIdAsync(id);

            if (state == null)
            {
                _logger.LogWarning("State with ID: {ID} not found.", id);
                return NotFound($"State with ID {id} not found.");
            }

            return Ok(state);
        }

        [HttpPost]
        public async Task<IActionResult> CreateState([FromBody] StateModel state)
        {
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid model state for adding a new state.");
                return BadRequest(ModelState);
            }

            _logger.LogInformation("POST request received to add a new state with StateCode: {StateCode}", state.StateCode);

            var result = await _mstStateService.AddStateAsync(state);

            if (result.Code == 301)
            {
                _logger.LogWarning("Failed to add state. Duplicate entry detected for StateCode: {StateCode}", state.StateCode);
                return Conflict(new { Message = "Duplicate entry: " + result.ErrorMessage });
            }

            else if (result.Code == 302)
            {
                _logger.LogWarning("Failed to add state. Duplicate entry detected for State: {State}", state.State);
                return Conflict(new { Message = "Duplicate entry: " + result.ErrorMessage });
            }

            _logger.LogInformation("State successfully added with StateCode: {StateCode}", state.StateCode);
            return CreatedAtAction(nameof(GetStateById), new { id = state.ID }, state);
        }

        [HttpPut("{id:long}")]
        public async Task<IActionResult> UpdateState(long id, [FromBody] StateModel state)
        {
            if (id != state.ID)
            {
                _logger.LogWarning("Mismatch between route ID: {RouteID} and state ID: {StateID}.", id, state.ID);
                return NotFound("ID mismatch.");
            }

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid model state for updating state with ID: {ID}.", id);
                return BadRequest(ModelState);
            }

            _logger.LogInformation("PUT request received to update state with ID: {ID}", id);
            await _mstStateService.UpdateStateAsync(state);

            return NoContent();
        }

        [HttpDelete("{id:long}")]
        public async Task<IActionResult> DeleteState(long id)
        {
            _logger.LogInformation($"DELETE request received for state with ID: {id}.");
            var result = await _mstStateService.DeleteStateAsync(id);

            if (result <= 0)
            {
                _logger.LogWarning("Delete can't take place as state with ID: {ID} not found.", id);
                return NotFound($"Delete can't take place as state with ID {id} not found.");
            }

            _logger.LogInformation($"DELETED state with ID: {id}.");
            return NoContent();
        }

    }
}
