using Microsoft.AspNetCore.Mvc;
using BankManagementApi.Model;
using BankManagementApi.Service.Defination;

namespace BankManagementApiDemo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BranchController : ControllerBase
    {
        private readonly IBranchService _service;

        public BranchController(IBranchService service)
        {
            _service = service;
        }

       
        [HttpGet]
        public IActionResult GetAll()
        {
            try
            {
                var branches = _service.GetAll();
                return Ok(branches);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

      
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            try
            {
                var branch = _service.GetById(id);
                return Ok(branch);
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

       
        [HttpPost]
        public IActionResult Add([FromBody] Branch branch)
        {
            try
            {
                var created = _service.Add(branch);
                return CreatedAtAction(nameof(GetById), new { id = created.BranchId }, created);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

      
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Branch branch)
        {
            try
            {
                if (id != branch.BranchId)
                    return BadRequest("Branch ID mismatch");

                var updated = _service.Update(branch);
                return Ok(updated);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

       
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            try
            {
                _service.Delete(id);
                return Ok("Branch deleted successfully");
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }
    }
}