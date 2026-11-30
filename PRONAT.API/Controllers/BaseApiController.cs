using Microsoft.AspNetCore.Mvc;
using PRONAT.Utility;
using System;
using System.Threading.Tasks;

namespace PRONAT.API.Controllers
{
    [ApiController]
    public abstract class BaseApiController : ControllerBase
    {
        protected async Task<IActionResult> HandleAsync<T>(Func<Task<T>> func, string successMsg)
        {
            var rsp = new Response<T>();
            try
            {
                var sw = System.Diagnostics.Stopwatch.StartNew();
                rsp.status = true;
                rsp.msg = successMsg;
                rsp.value = await func();
                sw.Stop();
                Console.WriteLine($"[BaseApiController] HandleAsync<{typeof(T).Name}> elapsed ms: {sw.ElapsedMilliseconds}");
            }
            catch (Exception ex)
            {
                rsp.status = false;
                rsp.msg = ex.Message;
                rsp.value = default;
            }
            return Ok(rsp);
        }

        protected async Task<IActionResult> HandleAsync(Func<Task<object>> func, string successMsg)
        {
            var rsp = new Response<object>();
            try
            {
                rsp.status = true;
                rsp.msg = successMsg;
                rsp.value = await func();
            }
            catch (Exception ex)
            {
                rsp.status = false;
                rsp.msg = ex.Message;
                rsp.value = null;
            }
            return Ok(rsp);
        }
    }
}
