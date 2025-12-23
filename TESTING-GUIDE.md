# 🧪 Quick API Testing Guide

## Starting the API

### Option 1: Command Line
```powershell
cd "e:\SAPTARSHI BANERJEE\PERSONAL\PROJECT\OTHERS\WORKLOGS-ENHANCED\WorkLogs-Web\WorkLogs.API"
dotnet run
```

### Option 2: Visual Studio / VS Code
- Open the solution in your IDE
- Set `WorkLogs.API` as the startup project
- Press F5 or click Run

**API will be available at:**
- HTTP: http://localhost:5000
- HTTPS: https://localhost:5001  
- Swagger: https://localhost:5001/swagger

---

## 🌐 Using Swagger UI (Recommended for Testing)

1. Start the API
2. Open browser: https://localhost:5001/swagger
3. Expand any endpoint
4. Click "Try it out"
5. Fill in parameters/body
6. Click "Execute"
7. View response

---

## 💻 PowerShell Testing Commands

### Get All Templates
```powershell
Invoke-RestMethod -Uri "http://localhost:5000/api/v1.0/templates" -Method Get | ConvertTo-Json -Depth 5
```

### Get All Users
```powershell
Invoke-RestMethod -Uri "http://localhost:5000/api/v1.0/users" -Method Get | ConvertTo-Json -Depth 5
```

### Create a New User
```powershell
$userBody = @{
    username = "jane.doe"
    password = "SecurePass123"
    email = "jane.doe@company.com"
    name = "Jane Doe"
    title = "Senior Developer"
    department = "Engineering"
} | ConvertTo-Json

Invoke-RestMethod -Uri "http://localhost:5000/api/v1.0/users" `
    -Method Post `
    -ContentType "application/json" `
    -Body $userBody | ConvertTo-Json -Depth 5
```

### Get User by ID
```powershell
Invoke-RestMethod -Uri "http://localhost:5000/api/v1.0/users/1" -Method Get | ConvertTo-Json -Depth 5
```

### Get Work Log by Date (Smart Endpoint)
```powershell
# This will create a work log from default template if it doesn't exist
$date = (Get-Date).ToString("yyyy-MM-dd")
Invoke-RestMethod -Uri "http://localhost:5000/api/v1.0/worklogs/date/$date?userId=1" -Method Get | ConvertTo-Json -Depth 10
```

### Get All Work Logs with Pagination
```powershell
Invoke-RestMethod -Uri "http://localhost:5000/api/v1.0/worklogs?pageNumber=1&pageSize=10&userId=1" -Method Get | ConvertTo-Json -Depth 10
```

### Create a Work Log Entry
```powershell
$workLogBody = @{
    userId = 1
    logDate = (Get-Date).ToString("yyyy-MM-dd")
    title = "Daily Work Log"
    sections = @(
        @{
            sectionName = "Morning Tasks"
            displayOrder = 1
            items = @(
                @{
                    content = "Team standup meeting"
                    displayOrder = 1
                    hoursSpent = 0.5
                    priority = 1
                },
                @{
                    content = "Code review for PR #123"
                    projectTag = "REVIEW-123"
                    displayOrder = 2
                    hoursSpent = 1.0
                    priority = 2
                }
            )
        },
        @{
            sectionName = "Afternoon Tasks"
            displayOrder = 2
            items = @(
                @{
                    content = "Implemented user authentication feature"
                    projectTag = "AUTH-456"
                    displayOrder = 1
                    hoursSpent = 3.5
                    priority = 1
                }
            )
        }
    )
} | ConvertTo-Json -Depth 10

Invoke-RestMethod -Uri "http://localhost:5000/api/v1.0/worklogs" `
    -Method Post `
    -ContentType "application/json" `
    -Body $workLogBody | ConvertTo-Json -Depth 10
```

### Clone a Template
```powershell
$cloneBody = @{
    name = "My Custom Template"
    userId = 1
} | ConvertTo-Json

Invoke-RestMethod -Uri "http://localhost:5000/api/v1.0/templates/1/clone" `
    -Method Post `
    -ContentType "application/json" `
    -Body $cloneBody | ConvertTo-Json -Depth 5
```

### Add Item to Work Log Section
```powershell
$itemBody = @{
    content = "Fixed bug in login page"
    contentHtml = "<p>Fixed bug in login page</p>"
    projectTag = "BUG-789"
    displayOrder = 3
    hoursSpent = 2.0
    priority = 1
} | ConvertTo-Json

Invoke-RestMethod -Uri "http://localhost:5000/api/v1.0/worklogs/1/sections/1/items" `
    -Method Post `
    -ContentType "application/json" `
    -Body $itemBody | ConvertTo-Json -Depth 5
```

### Get User's Subordinates
```powershell
Invoke-RestMethod -Uri "http://localhost:5000/api/v1.0/users/1/subordinates?includeIndirect=true" -Method Get | ConvertTo-Json -Depth 5
```

### Get All Departments
```powershell
Invoke-RestMethod -Uri "http://localhost:5000/api/v1.0/users/departments" -Method Get | ConvertTo-Json -Depth 5
```

---

## 🐚 cURL Commands (Cross-Platform)

### Get All Templates
```bash
curl http://localhost:5000/api/v1.0/templates
```

### Create User
```bash
curl -X POST http://localhost:5000/api/v1.0/users \
  -H "Content-Type: application/json" \
  -d '{
    "username": "bob.smith",
    "password": "MyPass456",
    "email": "bob.smith@company.com",
    "name": "Bob Smith",
    "title": "DevOps Engineer",
    "department": "Operations"
  }'
```

### Get Work Log by Date
```bash
curl "http://localhost:5000/api/v1.0/worklogs/date/2024-01-15?userId=1"
```

### Update User
```bash
curl -X PUT http://localhost:5000/api/v1.0/users/1 \
  -H "Content-Type: application/json" \
  -d '{
    "email": "john.doe.updated@company.com",
    "name": "John Doe Sr.",
    "title": "Lead Engineer",
    "department": "Engineering",
    "isActive": true
  }'
```

### Delete Work Log
```bash
curl -X DELETE http://localhost:5000/api/v1.0/worklogs/1
```

---

## 🔍 Testing Checklist

### Users API
- [ ] Get all users (with and without filters)
- [ ] Get user by ID
- [ ] Create new user
- [ ] Update user
- [ ] Soft delete user
- [ ] Get user's subordinates
- [ ] Get all departments

### Templates API
- [ ] Get all templates
- [ ] Get all templates (includeSystem=false)
- [ ] Get template by ID
- [ ] Create custom template
- [ ] Update template
- [ ] Delete template (should fail for system templates)
- [ ] Clone template

### Work Logs API
- [ ] Get all work logs (paginated)
- [ ] Get work log by ID
- [ ] Get work log by date (existing)
- [ ] Get work log by date (auto-create from template)
- [ ] Create work log with sections and items
- [ ] Update work log
- [ ] Delete work log
- [ ] Add section to work log
- [ ] Add item to section
- [ ] Update item
- [ ] Delete item

---

## 📊 Expected Response Format

### Success Response
```json
{
  "success": true,
  "message": "Operation successful",
  "data": { /* your data here */ }
}
```

### Paginated Response
```json
{
  "success": true,
  "message": "Retrieved successfully",
  "data": [ /* array of items */ ],
  "pageNumber": 1,
  "pageSize": 10,
  "totalCount": 45,
  "totalPages": 5
}
```

### Error Response
```json
{
  "success": false,
  "message": "Error occurred",
  "errors": [
    "Detailed error message 1",
    "Detailed error message 2"
  ]
}
```

---

## 🎯 Common Test Scenarios

### Scenario 1: Create User and Their First Work Log
```powershell
# Step 1: Create user
$user = Invoke-RestMethod -Uri "http://localhost:5000/api/v1.0/users" `
    -Method Post `
    -ContentType "application/json" `
    -Body (@{
        username = "test.user"
        password = "Test123"
        email = "test@company.com"
        name = "Test User"
        title = "Tester"
        department = "QA"
    } | ConvertTo-Json)

# Step 2: Get their default work log for today
$workLog = Invoke-RestMethod -Uri "http://localhost:5000/api/v1.0/worklogs/date/$((Get-Date).ToString('yyyy-MM-dd'))?userId=$($user.data.id)" -Method Get

Write-Host "Created user ID: $($user.data.id)"
Write-Host "Created work log ID: $($workLog.data.id)"
```

### Scenario 2: Template-Based Work Flow
```powershell
# Step 1: Get available templates
$templates = Invoke-RestMethod -Uri "http://localhost:5000/api/v1.0/templates" -Method Get

# Step 2: Clone a template
$cloned = Invoke-RestMethod -Uri "http://localhost:5000/api/v1.0/templates/1/clone" `
    -Method Post `
    -ContentType "application/json" `
    -Body (@{
        name = "My Team's Template"
        userId = 1
    } | ConvertTo-Json)

# Step 3: Create work log from cloned template
$workLog = Invoke-RestMethod -Uri "http://localhost:5000/api/v1.0/worklogs" `
    -Method Post `
    -ContentType "application/json" `
    -Body (@{
        userId = 1
        logDate = (Get-Date).ToString("yyyy-MM-dd")
        title = "Work Log from Custom Template"
        templateId = $cloned.data.id
    } | ConvertTo-Json -Depth 10)
```

### Scenario 3: Building Work Log Progressively
```powershell
# Step 1: Get or create today's work log
$workLog = Invoke-RestMethod -Uri "http://localhost:5000/api/v1.0/worklogs/date/$((Get-Date).ToString('yyyy-MM-dd'))?userId=1" -Method Get

# Step 2: Add a new section
$section = Invoke-RestMethod -Uri "http://localhost:5000/api/v1.0/worklogs/$($workLog.data.id)/sections" `
    -Method Post `
    -ContentType "application/json" `
    -Body (@{
        sectionName = "Evening Tasks"
        displayOrder = 10
    } | ConvertTo-Json)

# Step 3: Add items to the section
$item = Invoke-RestMethod -Uri "http://localhost:5000/api/v1.0/worklogs/$($workLog.data.id)/sections/$($section.data.id)/items" `
    -Method Post `
    -ContentType "application/json" `
    -Body (@{
        content = "Deployed to production"
        projectTag = "DEPLOY-001"
        hoursSpent = 1.5
        priority = 1
    } | ConvertTo-Json)
```

---

## 🐛 Troubleshooting

### API Won't Start
- Check if port 5000/5001 is already in use
- Verify database file exists: `worklogs.db`
- Check console output for error messages

### 404 Not Found
- Verify API version in URL: `/api/v1.0/...`
- Check endpoint spelling in URL
- Ensure API is running

### 500 Internal Server Error
- Check API console for detailed error
- Verify database connection
- Check for null reference errors in logs

### Empty Response Data
- Database might be empty (run seeders)
- Check filter parameters
- Verify entity IDs exist

---

## 📝 Notes

- All timestamps are in UTC
- Date format: `yyyy-MM-dd` (e.g., "2024-01-15")
- Passwords are hashed using SHA256 (temporary - will be BCrypt)
- Soft delete is used for users (IsActive flag)
- System templates cannot be modified or deleted
- Default templates are automatically managed

---

**Happy Testing!** 🚀
