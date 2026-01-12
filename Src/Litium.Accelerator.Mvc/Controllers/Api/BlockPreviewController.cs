using Microsoft.AspNetCore.Mvc;
using Litium.Accelerator.Mvc.Extensions;
using System;
using Litium.Runtime.AutoMapper;
using Litium.Web.Models.Blocks;

namespace Litium.Accelerator.Mvc.Controllers.Api
{
    [Route("api/blockpreview")]
    public class BlockPreviewController : Controller
    {
        public BlockPreviewController()
        { }

        [HttpPost]
        [Route("")]
        public IActionResult Get([FromBody]Guid blockSystemId)
        {
            var currentBlockModel = blockSystemId.MapTo<BlockModel>();
            if (currentBlockModel is null) {
                return NotFound(blockSystemId);
            }
            var type = BlockContainerHelperExtension.GetBlockControllerType(currentBlockModel);
            return ViewComponent(type, currentBlockModel);
        }
    }
}
