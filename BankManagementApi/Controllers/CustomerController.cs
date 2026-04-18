using Microsoft.AspNetCore.Mvc;
using BankManagementApi.Model;
using BankManagementApi.Service.Defination;

namespace BankManagementApiDemo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomerService _service;

        public CustomerController(ICustomerService service)
        {
            _service = service;
        }

        // GET: api/customer
        [HttpGet]
        public IActionResult GetAll()
        {
            try
            {
                var customers = _service.GetAll();
                return Ok(customers);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // GET: api/customer/5
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            try
            {
                var customer = _service.GetById(id);
                return Ok(customer);
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        // POST: api/customer
        [HttpPost]
        public IActionResult Add([FromBody] Customer customer)
        {
            try
            {
                var created = _service.Add(customer);
                return CreatedAtAction(nameof(GetById), new { id = created.CustomerId }, created);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // PUT: api/customer/5
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Customer customer)
        {
            try
            {
                if (id != customer.CustomerId)
                    return BadRequest("Customer ID mismatch");

                var updated = _service.Update(customer);
                return Ok(updated);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // DELETE: api/customer/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            try
            {
                _service.Delete(id);
                return Ok("Customer deleted successfully");
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }
    }
}