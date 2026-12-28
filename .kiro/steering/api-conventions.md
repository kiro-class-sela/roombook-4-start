---
inclusion: always
---

# API conventions

- Every route starts with `/api/`.
- A controller only translates between HTTP and `BookingService`. It holds no business logic.
- A request body is a `record` declared next to the controller that uses it.
- When the service returns an error, the controller returns `400 Bad Request` with the error text.
- A successful cancel returns `204 No Content`.
- Dates and times are local time, in ISO 8601, without a time zone.
