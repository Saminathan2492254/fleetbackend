using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VehicleService.Models;
using VehicleService.Repository;
using VehicleService.Services;

namespace VehicleService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class VehiclesController : ControllerBase
    {
        private readonly VehiclesService _vehiclesService;

        // 🚀 CLEANUP: Removed the unused standalone _httpClient property
        public VehiclesController(VehiclesService vehiclesService)
        {
            _vehiclesService = vehiclesService;
        }

        // GET: api/Vehicles
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Vehicle>>> GetAllVehiclesAsync()
        {
            var vehicles = await _vehiclesService.GetAllVehiclesAsync();
            return Ok(vehicles);
        }
        // GET: api/Vehicles/VH-1234
        //[HttpGet("{registrationId}")]
        //public async Task<ActionResult<Vehicle>> GetVehicleByRegistrationIdAsync(string registrationId)
        //{
        //    var vehicle = await _vehiclesService.GetVehicleByRegistrationIdAsync(registrationId);

        //    if (vehicle == null)
        //    {
        //        return NotFound($"Vehicle with Registration ID '{registrationId}' not found.");
        //    }

        //    return Ok(vehicle);
        //}

        // GET: api/Vehicles/chasis/ABC12345678901234
        [HttpGet("chasis/{chasisNumber}")]
        public async Task<ActionResult<Vehicle>> GetVehicleByChasisNumberAsync(string chasisNumber)
        {
            var vehicle = await _vehiclesService.GetVehicleByChasisNumberAsync(chasisNumber);

            if (vehicle == null)
            {
                return NotFound($"Vehicle with chasis number '{chasisNumber}' not found.");
            }

            return Ok(vehicle);
        }

        // POST: api/Vehicles
        //[HttpPost]
        //public async Task<ActionResult<Vehicle>> AddVehicleAsync([FromBody] Vehicle vehicle)
        //{
        //    // 1. Check Data Annotation attributes (Regex, Required, StringLength) first!
        //    if (!ModelState.IsValid)
        //    {
        //        return BadRequest(ModelState); // Returns exactly which property failed validation
        //    }

        //    // 2. Check if it already exists in the Database
        //    if (await _vehiclesService.RegistrationIdExistsAsync(vehicle.RegId))
        //    {
        //        return Conflict(new { Message = $"A vehicle with Registration ID '{vehicle.RegId}' already exists." });
        //    }

        //    if (await _vehiclesService.ChasisNumberExistsAsync(vehicle.ChasisNumber))
        //    {
        //        return Conflict(new { Message = $"A vehicle with Chassis Number '{vehicle.ChasisNumber}' already exists." });
        //    }

        //    // 3. Attempt database insertion
        //    var createdVehicle = await _vehiclesService.AddVehicleAsync(vehicle);
        //    if (createdVehicle == null)
        //    {
        //        return BadRequest(new { Message = "Vehicle creation failed due to local business rule validation." });
        //    }

        //    // 4. Fire Interservice Communication Flow (ProcessA)
        //    try
        //    {
        //        bool dynamicCascadeSuccess = await _vehiclesService.ProcessA(createdVehicle);

        //        if (dynamicCascadeSuccess)
        //        {
        //            return Ok(createdVehicle);
        //            // Clean RESTful approach: returns the saved vehicle object along with a location header
        //            //return CreatedAtAction(nameof(GetVehicleByRegistrationIdAsync), new { registrationId = createdVehicle.RegId }, createdVehicle);
        //        }
        //        else
        //        {
        //            return StatusCode(500, new { Message = "Vehicle saved locally, but background Schedule generation failed." });
        //        }
        //    }
        //    catch (HttpRequestException e)
        //    {
        //        return StatusCode(503, new { Message = "External microservice dependency was unreachable.", Details = e.Message });
        //    }
        //}


        // POST: api/Vehicles
        [HttpPost]
        
        public async Task<ActionResult<Vehicle>> AddVehicleAsync([FromBody] Vehicle vehicle)
        {
            // 1. Validate the incoming JSON payload against data annotations
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            string jwtToken = string.Empty;

            // 2. 🔍 DEBUG TO TERMINAL: Check what header value is actually hitting your app
            if (Request.Headers.TryGetValue("Authorization", out var authHeader))
            {
                Console.WriteLine($"---> CONTROLLER RECEIVED AUTHORIZATION HEADER: {authHeader}");
                jwtToken = authHeader.ToString();
            }
            else
            {
                Console.WriteLine("---> CRITICAL: NO AUTHORIZATION HEADER FOUND IN INCOMING REQUEST!");
                // We can optionally fail fast here if a token is completely missing
                return Unauthorized(new { message = "Authorization header is missing from the request context." });
            }

            try
            {
                // 3. Persist the vehicle entity into your local VehicleService database via repository/context
                // Assuming your setup uses a local repository layer '_vehicleRepository' or context context injection:
                // Replace '_vehicleRepository.AddAsync' with whatever your exact saving method name is
                var createdVehicle = await _vehiclesService.AddVehicleAsync(vehicle);

                // 4. Cascade the operations to Service B (Master) and Service C (Schedule)
                Console.WriteLine($"---> Launching downstream microservice synchronization cascade for Vehicle: {createdVehicle.RegId}");

                bool dynamicCascadeSuccess = await _vehiclesService.ProcessA(createdVehicle, jwtToken);

                if (!dynamicCascadeSuccess)
                {
                    Console.WriteLine("---> WARNING: Primary database record saved, but downstream microservice synchronization failed.");
                    // We still return 201 because the resource was created locally, 
                    // but we append a custom header or warning message to notify the client or monitoring loops.
                    Response.Headers.Add("X-Warning", "Downstream microservice synchronization was incomplete.");
                }
                else
                {
                    Console.WriteLine("---> SUCCESS: Vehicle created and synchronized across the cluster seamlessly!");
                }

                // 5. Return a standard RESTful 201 Created response pointing to a Get route
                return CreatedAtAction(
                    nameof(GetVehicleByRegId), // Ensure this GET method exists in your controller
                    new { regId = createdVehicle.RegId },
                    createdVehicle
                );
            }
            catch (Exception ex)
            {
                Console.WriteLine($"---> CRITICAL EXCEPTION IN ADDVEHICLEASYNC: {ex.Message}");
                Console.WriteLine(ex.StackTrace);

                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = "An error occurred while creating the vehicle tracking ledger entries.", error = ex.Message });
            }
        }

        // ℹ️ Supporting GET endpoint assumed by CreatedAtAction above
        [HttpGet("{regId}")]
        public async Task<ActionResult<Vehicle>> GetVehicleByRegId(string regId)
        {
            var vehicle = await _vehiclesService.GetVehicleByRegistrationIdAsync(regId);
            if (vehicle == null) return NotFound();
            return Ok(vehicle);
        }

        // PUT: api/Vehicles/VH-1234
        [HttpPut("{registrationId}")]
        public async Task<IActionResult> UpdateVehicleAsync(string registrationId, [FromBody] Vehicle vehicle)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var updatedVehicle = await _vehiclesService.UpdateVehicleAsync(registrationId, vehicle);

            if (updatedVehicle == null)
            {
                return NotFound($"Vehicle with Registration ID '{registrationId}' not found or update failed.");
            }

            return Ok(updatedVehicle);
        }

        // DELETE: api/Vehicles/VH-1234
        [HttpDelete("{registrationId}")]
        public async Task<IActionResult> DeleteVehicleAsync(string registrationId)
        {
            var result = await _vehiclesService.DeleteVehicleAsync(registrationId);

            if (!result)
            {
                return NotFound($"Vehicle with Registration ID '{registrationId}' not found.");
            }

            return NoContent();
        }

        // GET: api/Vehicles/exists/VH-1234
        [HttpGet("exists/{registrationId}")]
        public async Task<ActionResult<bool>> RegistrationIdExistsAsync(string registrationId)
        {
            var exists = await _vehiclesService.RegistrationIdExistsAsync(registrationId);
            return Ok(new { registrationId, exists });
        }

        // GET: api/Vehicles/chasis-exists/ABC12345678901234
        [HttpGet("chasis-exists/{chasisNumber}")]
        public async Task<ActionResult<bool>> ChasisNumberExistsAsync(string chasisNumber)
        {
            var exists = await _vehiclesService.ChasisNumberExistsAsync(chasisNumber);
            return Ok(new { chasisNumber, exists });
        }

        [HttpPut("update-odometer/{RegId}")]
        public async Task<IActionResult> UpdateOdometer(string RegId,[FromQuery] int Kilometer)
        {
            try
            {


                var exists = await _vehiclesService.UpdateOdometer(RegId, Kilometer);
                return Ok(new { Message = "update successfully", Data = exists });
            }
            catch(KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

    }
}