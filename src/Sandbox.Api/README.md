# Product Catalog API

Install the .NET 10 SDK and run these commands from the repository root.

```sh
dotnet restore Sandbox.slnx
dotnet build Sandbox.slnx -c Release --no-restore
dotnet run --project src/Sandbox.Api -c Release --no-build -- --urls http://localhost:5080
```

Open [Scalar](http://localhost:5080/scalar/v1) to try the five operations or inspect the [OpenAPI document](http://localhost:5080/openapi/v1.json). Restarting the process resets the in-memory catalog.

1. Send `GET /api/products` and check for five initial products.
2. Send `POST /api/products` with `{"name":"Ruler","price":2.50,"stock":10}`. Expect 200 and a generated ID.
3. Use that ID in `PUT /api/products/{id}` with the same body and a different stock count. Expect 204. Check the change with `GET /api/products/{id}`.
4. Send `DELETE /api/products/{id}` and expect 204. Repeating the GET, PUT or DELETE for that ID should return 404.
5. Try a POST with a blank name, negative price or negative stock. Expect 400. All three fields are required.
