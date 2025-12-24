using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RedisLearning.Services;

namespace RedisLearning.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RedisController : ControllerBase
    {
        private readonly IRedisService _redisService;
        public RedisController(IRedisService redisService)
        {
          _redisService = redisService;   
        }

        // Request gönderdiğim değerleri redis db kaydeder
        [HttpPost("set")]
        public async Task<IActionResult> SetString([FromBody] SetStringRequest request)
        {
            var expiry = request.ExpirySecond.HasValue ? TimeSpan.FromSeconds(request.ExpirySecond.Value) : (TimeSpan?)null;

            var result = await _redisService.SetStringAsync(request.Key,request.Value,expiry);
            return Ok(new {succeess = result, key = request.Key});
        }

        // Key göre kaydı getirir
        [HttpGet("{key}")]
        public async Task<IActionResult> GetString(string key)
        {
            var value = await _redisService.GetStringAsync(key);
            if(value is null)
            {
                return NotFound(new {message = "Key not found"});
            }

            return Ok(new {key, value});
        }

        // Key ait kayıtı siler
        [HttpDelete("{key}")]
        public async Task<IActionResult> DeleteKey(string key)
        {
            var result = await _redisService.DeleteKeyAsync(key);
            return Ok(new { success = result, key});
        }

        // Key var mı kontrol ediyor
        [HttpGet("exists/{key}")]
        public async Task<IActionResult> KeyExists(string key)
        {
            var exists = await _redisService.KeyExistsAsync(key);
            return Ok(new {key, exists});
        }

        // Request gönderdiğim object değerleri redis kaydediyorum
        [HttpPost("object")]
        public async Task<IActionResult> SetObject([FromBody] SetObjectRequest request)
        {
            var expiry = request.ExpirySecond.HasValue ? TimeSpan.FromSeconds(request.ExpirySecond.Value): (TimeSpan?)null;

            var result = await _redisService.SetObjectAsync(request.Key, request.Data, expiry);
            return Ok(new
            {
                success = result,
                key = request.Key,
                data= request.Data
            });
        }

        // Key göre redis db object getiriyorum
        [HttpGet("object/{key}")]
        public async Task<IActionResult> GetObject(string key)
        {
            var value = await _redisService.GetObjectAsync<Dictionary<string,object>>(key);
            if(value is null)
            {
                return NotFound(new {message = $"'{key}' not found"});
            }

            return Ok(new {key, data = value});
        }
    }
}

public record SetStringRequest(string Key, string Value, int? ExpirySecond = null);
public record SetObjectRequest(string Key, Dictionary<string,object> Data, int? ExpirySecond = null);