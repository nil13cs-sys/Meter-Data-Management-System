using MDMS.Data.Repositories;
using MDMS.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MDMS.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class WalletController : ControllerBase
    {
        public readonly IWallet _wallet;

        public WalletController(IWallet wallet)
        {
            _wallet = wallet;
        }

        [HttpGet("GetByUserID/{id}")]
        public async Task<IActionResult> GetByUserID(string id)
        {
            var wallet = await _wallet.GetByUserIdAsync(id);
            return Ok(wallet);
        }

        [HttpPut("AddWalletByUserID/{id}/{amount}")]
        public async Task<IActionResult> AddWalletByUserID(string id, decimal amount)
        {
            var UpdateWallet = await _wallet.AddByUserIdAsync(id, amount);
            return Ok(UpdateWallet);
        }

        [HttpPut("UpdateWalletByUserID/{id}/{amount}")]
        public async Task<IActionResult> UpdateWalletByUserID(string id, decimal amount)
        {
            var UpdateWallet = await _wallet.UpdateByUserIdAsync(id, amount);
            return Ok(UpdateWallet);
        }

        [HttpPost("CreateWallet")]
        public async Task<IActionResult> CreateWallet(Wallet wallet)
        {
            var NewWalletEntry = await _wallet.CreateWallet(wallet);
            return Ok(NewWalletEntry);
        }
    }
}
