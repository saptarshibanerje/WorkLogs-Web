# WorkLogs API v1.0 - Endpoints Documentation

## Overview
This document describes all available API endpoints for the WorkLogs system. All endpoints are versioned (v1.0) and follow RESTful conventions.

**Base URL**: `https://localhost:5001/api/v1.0`  
**API Documentation**: Available at `/swagger`

---

## 🔐 Authentication
Currently, the API does not require authentication. Authentication endpoints (login/register) will be added in future versions.

---

## 👤 Users API (`/api/v1.0/users`)

### Get All Users
```
GET /api/v1.0/users
```
**Query Parameters:**
- `activeOnly` (bool): Filter active users only (default: true)
- `department` (string): Filter by department

**Response:** List of users with basic information

### Get User by ID
```
GET /api/v1.0/users/{id}
```
**Response:** Full user details including manager information

### Get Current User
```
GET /api/v1.0/users/me
```
**Response:** Current authenticated user (placeholder - returns null for now)

### Create User
```
POST /api/v1.0/users
```
**Body:**
```json
{
  "username": "string",
  "password": "string",
  "email": "string",
  "name": "string",
  "title": "string",
  "department": "string",
  "managerId": 0 (optional)
}
```

### Update User
```
PUT /api/v1.0/users/{id}
```
**Body:**
```json
{
  "email": "string",
  "name": "string",
  "title": "string",
  "department": "string",
  "managerId": 0 (optional),
  "isActive": true
}
```

### Delete User (Soft Delete)
```
DELETE /api/v1.0/users/{id}
```
Deactivates the user instead of permanently deleting.

### Get User's Subordinates
```
GET /api/v1.0/users/{id}/subordinates
```
**Query Parameters:**
- `includeIndirect` (bool): Include all levels of subordinates

### Get All Departments
```
GET /api/v1.0/users/departments
```
**Response:** List of distinct department names

---

## 📝 Work Logs API (`/api/v1.0/worklogs`)

### Get All Work Log Entries (Paginated)
```
GET /api/v1.0/worklogs
```
**Query Parameters:**
- `pageNumber` (int): Page number (default: 1)
- `pageSize` (int): Items per page (default: 10)
- `userId` (int): Filter by user
- `startDate` (DateTime): Filter from date
- `endDate` (DateTime): Filter to date
- `isSent` (bool): Filter by sent status

**Response:** Paginated list of work log entries

### Get Work Log Entry by ID
```
GET /api/v1.0/worklogs/{id}
```
**Response:** Full work log entry with sections and items

### Get or Create Work Log by Date
```
GET /api/v1.0/worklogs/date/{date}
```
Smart endpoint that:
- Returns existing work log for the date
- Creates new entry from user's default template if none exists

**Path Parameters:**
- `date` (DateTime): Date in format yyyy-MM-dd

**Query Parameters:**
- `userId` (int): User ID

### Create Work Log Entry
```
POST /api/v1.0/worklogs
```
**Body:**
```json
{
  "userId": 0,
  "logDate": "2024-01-01",
  "title": "string",
  "templateId": 0 (optional - uses default if not specified),
  "sections": [
    {
      "sectionName": "string",
      "displayOrder": 0,
      "items": [
        {
          "content": "string",
          "contentHtml": "string",
          "displayOrder": 0,
          "projectTag": "string",
          "hoursSpent": 0,
          "priority": 0
        }
      ]
    }
  ]
}
```

### Update Work Log Entry
```
PUT /api/v1.0/worklogs/{id}
```
**Body:**
```json
{
  "title": "string",
  "isSent": false
}
```

### Delete Work Log Entry
```
DELETE /api/v1.0/worklogs/{id}
```

### Add Section to Work Log
```
POST /api/v1.0/worklogs/{entryId}/sections
```
**Body:**
```json
{
  "sectionName": "string",
  "displayOrder": 0
}
```

### Add Item to Section
```
POST /api/v1.0/worklogs/{entryId}/sections/{sectionId}/items
```
**Body:**
```json
{
  "content": "string",
  "contentHtml": "string",
  "displayOrder": 0,
  "projectTag": "string",
  "hoursSpent": 0,
  "priority": 0
}
```

### Update Work Log Item
```
PUT /api/v1.0/worklogs/{entryId}/sections/{sectionId}/items/{itemId}
```
**Body:**
```json
{
  "content": "string",
  "contentHtml": "string",
  "displayOrder": 0,
  "projectTag": "string",
  "hoursSpent": 0,
  "priority": 0,
  "isCompleted": false
}
```

### Delete Work Log Item
```
DELETE /api/v1.0/worklogs/{entryId}/sections/{sectionId}/items/{itemId}
```

---

## 📋 Templates API (`/api/v1.0/templates`)

### Get All Templates
```
GET /api/v1.0/templates
```
**Query Parameters:**
- `userId` (int): Filter by user's templates
- `includeSystem` (bool): Include system templates (default: true)

**Response:** List of templates with section count

### Get Template by ID
```
GET /api/v1.0/templates/{id}
```
**Response:** Full template with all sections

### Create Template
```
POST /api/v1.0/templates
```
**Body:**
```json
{
  "name": "string",
  "description": "string",
  "isDefault": false,
  "userId": 0,
  "sections": [
    {
      "sectionName": "string",
      "displayOrder": 0
    }
  ]
}
```
**Note:** If `isDefault` is true, all other user templates are automatically set to non-default.

### Update Template
```
PUT /api/v1.0/templates/{id}
```
**Body:**
```json
{
  "name": "string",
  "description": "string",
  "isDefault": false,
  "sections": [
    {
      "sectionName": "string",
      "displayOrder": 0
    }
  ]
}
```
**Note:** System templates cannot be updated.

### Delete Template
```
DELETE /api/v1.0/templates/{id}
```
**Note:** System templates cannot be deleted.

### Clone Template
```
POST /api/v1.0/templates/{id}/clone
```
**Body:**
```json
{
  "name": "string",
  "userId": 0
}
```
Creates a copy of the template with a new name.

---

## 📦 Response Format

All API endpoints return responses in the following format:

### Success Response
```json
{
  "success": true,
  "message": "Success message",
  "data": { /* response data */ }
}
```

### Error Response
```json
{
  "success": false,
  "message": "Error message",
  "errors": [
    "Detailed error 1",
    "Detailed error 2"
  ]
}
```

### Paginated Response
```json
{
  "success": true,
  "message": "Success message",
  "data": [ /* array of items */ ],
  "pageNumber": 1,
  "pageSize": 10,
  "totalCount": 100,
  "totalPages": 10
}
```

---

## 🔢 HTTP Status Codes

- `200 OK` - Successful GET/PUT/DELETE request
- `201 Created` - Successful POST request
- `400 Bad Request` - Invalid input data
- `404 Not Found` - Resource not found
- `500 Internal Server Error` - Server error

---

## 💡 Usage Examples

### Example 1: Create a new user
```bash
curl -X POST https://localhost:5001/api/v1.0/users \
  -H "Content-Type: application/json" \
  -d '{
    "username": "john.doe",
    "password": "SecurePass123",
    "email": "john.doe@company.com",
    "name": "John Doe",
    "title": "Software Engineer",
    "department": "Engineering"
  }'
```

### Example 2: Get today's work log (or create if doesn't exist)
```bash
curl https://localhost:5001/api/v1.0/worklogs/date/2024-01-15?userId=1
```

### Example 3: Get all templates for a user
```bash
curl https://localhost:5001/api/v1.0/templates?userId=1&includeSystem=true
```

### Example 4: Add an item to a work log section
```bash
curl -X POST https://localhost:5001/api/v1.0/worklogs/1/sections/2/items \
  -H "Content-Type: application/json" \
  -d '{
    "content": "Implemented user authentication",
    "projectTag": "AUTH-123",
    "hoursSpent": 3.5,
    "priority": 1
  }'
```

---

## 🎯 Next Steps

### Planned Features (v1.1)
- [ ] JWT Authentication
- [ ] Email Configurations API
- [ ] Search History API
- [ ] Audit Logs API
- [ ] Email sending functionality
- [ ] Advanced filtering and sorting
- [ ] Export work logs (PDF, Excel)
- [ ] Bulk operations

### Future Enhancements
- GraphQL support
- WebSocket notifications
- File attachments
- Advanced analytics
- Mobile API optimization

---

## 📚 Additional Resources

- **Swagger UI**: https://localhost:5001/swagger
- **API Version**: 1.0
- **Framework**: ASP.NET Core 5.0
- **Database**: SQLite (easily switchable to PostgreSQL/SQL Server)

---

**Last Updated**: January 2024  
**Version**: 1.0.0
