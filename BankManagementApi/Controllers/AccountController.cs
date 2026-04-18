using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using BankManagementApi.Repositories;
using BankManagementApi.Model;
using BankManagementApi.Service.Defination;

namespace BankManagementApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly IAccountService _service;

        public AccountController(IAccountService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var accounts = _service.GetAll();
            return Ok(accounts);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            try
            {
                var account = _service.GetById(id);
                return Ok(account);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
           
        }

        [HttpPost]
        public IActionResult Add(Account account)
        {
            var created = _service.Add(account);
            return Ok(created);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, Account account)
        {
            if (id != account.AccountId)
            {
                return BadRequest("Account ID mismatch");
            }
            var updated = _service.Update(account);
            return Ok(updated);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var deleted = _service.Delete(id);
            if (deleted)

                return Ok("Account deleted successfully");
            else

                return NotFound("Account not found");
        }
    }
}
