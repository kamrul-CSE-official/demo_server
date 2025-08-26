using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using OneDashboard.BLL;
using OneDashboard.Model;
using System.Text;
using static System.Net.Mime.MediaTypeNames;

namespace OneDashboard.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    //[Authorize]
    public class OneAIController : ControllerBase
    {
        private readonly OneAIBLL _oneAIBLL;

        public OneAIController(OneAIBLL oneAIBLL)
        {
            _oneAIBLL = oneAIBLL;
        }




        [HttpGet("numbers-of-active-users")]
        public async Task<IActionResult> NumberOfActiveUssers([FromQuery] NumberOfActiveUsersModel? obj)
        {

            var result = await _oneAIBLL.NumberOfActiveUssers(obj);
            return Ok(result);
        }


        [HttpGet("messages")]
        public async Task<IActionResult> GetMessagesThrowParentId([FromQuery] SendMessageModel? obj)
        {
            var parent = obj.ParentID;
            if (obj == null)
            {
                return BadRequest("ParentID is required.");
            }

            var result = await _oneAIBLL.GetMessagesThrowParentId(obj);
            return Ok(result);
        }


        [HttpGet("user-images-random")]
        public async Task<IActionResult> GetEmpRandomImags()
        {

            var result = await _oneAIBLL.GetEmpRandomImags();
            return Ok(result);
        }



        [HttpPost("new-chat")]
        public async Task<IActionResult> SendNewChatSend(NewMessageModel obj)
        {
            string apiKey = "AIzaSyDPLlfcPpOy5c88nNylEgoHSju2MjuDiwc";
            string url = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.0-flash-lite:generateContent?key={apiKey}";

            obj.ResponseText = null;
            await _oneAIBLL.SendNewChatSend(obj);


            using (var client = new HttpClient())
            {
              
                var promptObject = JsonConvert.DeserializeObject(obj.Prompt);
                var json = JsonConvert.SerializeObject(promptObject);

                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PostAsync(url, content);

                if (!response.IsSuccessStatusCode)
                {
                    var err = await response.Content.ReadAsStringAsync();
                    return StatusCode((int)response.StatusCode, $"Gemini API request failed: {err}");
                }

                var responseBody = await response.Content.ReadAsStringAsync();

                dynamic result = JsonConvert.DeserializeObject(responseBody);
                var responseText = result?.candidates?[0]?.content?.parts?[0]?.text;

                if (responseText == null)
                {
                    return BadRequest("Failed to get valid response text from the API.");
                }
                obj.ResponseText = responseText;
                await _oneAIBLL.SendNewChatSend(obj);
                return Ok(new { ResponseText = (string)responseText });
            }
        }




        [HttpPost("chat-history")]
        public async Task<IActionResult> ChatHistoryGet([FromBody] ChatHistoryModel? obj)
        {
            if (obj == null || obj.EmpID == null)
            {
                return BadRequest(new { Message = "EmpID is required." });
            }

            var result = await _oneAIBLL.ChatHistoryGet(obj);

            if (result == null || !result.Any())
            {
                return NotFound(new { Message = "No chat history found." });
            }

            return Ok(result);
        }








    }

}