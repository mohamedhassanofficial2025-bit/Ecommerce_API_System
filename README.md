# Ecommerce_API_System

## API Base URLs

Use one of the application URLs after running the project:

- `https://localhost:7183`
- `http://localhost:5174`

> The API routes use the `api/[controller]` pattern.

## API Endpoints

### Auth
- `POST /api/Auth/register`
- `POST /api/Auth/login`

### Categories
- `GET /api/Categories`
- `GET /api/Categories/{id}`
- `POST /api/Categories`
- `PUT /api/Categories/{id}`
- `DELETE /api/Categories?id={id}`

### Products
- `GET /api/Products` (supports optional query filters)
- `GET /api/Products/{id}`
- `POST /api/Products`
- `PUT /api/Products/{id}`
- `DELETE /api/Products/{id}`

### Cart
- `GET /api/Cart`
- `POST /api/Cart`
- `PUT /api/Cart`
- `DELETE /api/Cart?productId={productId}`

### Order
- `GET /api/Order` (order history)
- `GET /api/Order?id={id}`
- `POST /api/Order`
- `PUT /api/Order?id={id}&status={status}`
- `DELETE /api/Order?id={id}`

### Image
- `POST /api/Image`

### Role
- `POST /api/Role`

## Notes

- The README excludes the `TestController` endpoints as requested.
- In development mode, OpenAPI/Swagger is enabled.
- API requests requiring authenticated access use JWT.

