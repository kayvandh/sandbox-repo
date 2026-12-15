using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace Sandbox.Api.Products;

[ApiController]
[Route("api/products")]
public sealed class ProductsController(
    IProductService products,
    IValidator<ProductRequest> validator) : ControllerBase
{
    [HttpGet(Name = "ListProducts")]
    [EndpointSummary("List all products")]
    public ActionResult<ProductDto[]> GetAll() => products.GetAll();

    [HttpGet("{id}", Name = "GetProduct")]
    [EndpointSummary("Find a product by ID")]
    [ProducesResponseType<ProductDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public ActionResult<ProductDto> GetById(int id)
    {
        var product = products.GetById(id);
        return product is null ? NotFound() : Ok(product);
    }

    [HttpPost(Name = "CreateProduct")]
    [EndpointSummary("Create a product with a generated ID and nonnegative price and stock")]
    [ProducesResponseType<ProductDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public ActionResult<ProductDto> Create(ProductRequest request)
    {
        if (!IsValid(request)) return ValidationProblem(ModelState);
        return Ok(products.Create(request));
    }

    [HttpPut("{id}", Name = "UpdateProduct")]
    [EndpointSummary("Replace a product's name, price and stock")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public IActionResult Update(int id, ProductRequest request)
    {
        if (!IsValid(request)) return ValidationProblem(ModelState);
        return products.Update(id, request) ? NoContent() : NotFound();
    }

    [HttpDelete("{id}", Name = "DeleteProduct")]
    [EndpointSummary("Delete a product by ID")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public IActionResult Delete(int id) => products.Delete(id) ? NoContent() : NotFound();

    private bool IsValid(ProductRequest request)
    {
        var result = validator.Validate(request);
        foreach (var error in result.Errors)
        {
            ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
        }

        return result.IsValid;
    }
}
