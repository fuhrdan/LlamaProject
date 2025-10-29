using Microsoft.AspNetCore.Mvc;
using LLama;
using LLama.Common;
using LLama.Abstractions;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Llamaweb.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LlamaController : ControllerBase
    {
        private static LLamaContext? _context;
        private static InteractiveExecutor? _executor;

        [HttpPost("load")]
        public IActionResult LoadModel([FromBody] string modelPath)
        {
            if (!System.IO.File.Exists(modelPath))
                return BadRequest("Model file not found.");

            var parameters = new ModelParams(modelPath)
            {
                ContextSize = 2048,
                GpuLayerCount = 0
            };

            var model = LLamaWeights.LoadFromFile(parameters);
            _context = model.CreateContext(parameters);
            _executor = new InteractiveExecutor(_context);

            return Ok("Model loaded successfully.");
        }

        [HttpPost("chat")]
        public async Task<IActionResult> Chat([FromBody] string prompt)
        {
            if (_executor == null)
                return BadRequest("Model not loaded.");

            var inferenceParams = new InferenceParams
            {
                Temperature = 0.7f,
                TopP = 0.9f,
                MaxTokens = 256,
                AntiPrompts = new List<string> { "User:" }
            };

            string response = "";
            await foreach (var token in _executor.InferAsync(prompt, inferenceParams))
            {
                response += token;
            }

            return Ok(response);
        }

        [HttpPost("reset")]
        public IActionResult ResetContext()
        {
            if (_context == null)
                return BadRequest("Model not loaded.");

            _executor = new InteractiveExecutor(_context);
            return Ok("Conversation context reset.");
        }
    }
}
