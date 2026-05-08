using System;
using Application.Abstractions;
using Domain.ValueObjects.Products;
using MediatR;

namespace Application.UseCase.Products;

public sealed class UpdateProductHandler(IUnitOfWork uow) : IRequestHandler<UpdateProduct>
{
    public async Task Handle(UpdateProduct request, CancellationToken ct)
    {
        var product = await uow.Products.GetByIdAsync(request.Id, ct);

        if (product is null)
            throw new Exception("Product not found.");

        var newSku = Sku.Create(request.Sku);

        if (product.Sku != newSku && 
            await uow.Products.ExistsSkuAsync(newSku, ct))
        {
            throw new InvalidOperationException($"SKU duplicado");
        }
        
        var newPrice = new Money(request.Price, "COP");

        product.Update(
            request.Name, 
            newSku, 
            newPrice, 
            request.Stock
        );

        await uow.Products.UpdateAsync(product, ct);
        await uow.SaveChangesAsync(ct);
    } 
}