using FluentValidatins.Models;
using Microsoft.AspNetCore.Mvc;

namespace FluentValidatins.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        #region Fluent Validatins 
        //1- Clean , Readable and Fluent
        //2- Design to separate validation logic from models
        //3- Support for complex validation scenarios
        //4- Extensible and customizable
        //Testability

        //Install backage : FluentValidation.AspNetCore

        #endregion

        //[HttpPost]
        //public IActionResult CreateProduct(CreateProductRequest request)
        //{
        //    return Created($"/api/Products/{Guid.NewGuid()}", request);
        //}
    }
}
