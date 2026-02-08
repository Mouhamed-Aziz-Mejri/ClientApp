# AI-Powered Client Manager (ClientManagerApp)

A modern CRM application built with **ASP.NET Core 8.0 Razor Pages** and **MongoDB** database. Features full authentication, RESTful API controllers, and AI-powered analysis using the Groq API.

## Prerequisites

1.  **Visual Studio 2022** (Community, Professional, or Enterprise edition) or **Visual Studio Code**
2.  **.NET 8.0 SDK**
3.  **MongoDB** (installed and running locally on port 27017)
4.  **Groq API Key** (free tier available - for AI Analysis feature)

## Installation and Setup

1.  **Unzip the Project:** Extract the contents to a location on your computer.
2.  **Open in Visual Studio:**
    *   Open Visual Studio 2022.
    *   Click **File** > **Open** > **Project/Solution**.
    *   Navigate to the extracted folder and select the `ClientManagerApp.csproj` file.
3.  **Ensure MongoDB is Running:**
    *   Verify MongoDB service is running: `Get-Service MongoDB`
    *   Default connection: `mongodb://localhost:27017/ClientManagerDb`
4.  **Configure Groq API Key (Optional - only for AI features):**
    *   Open the `appsettings.json` file.
    *   The app includes a pre-configured API key, or replace with your own from https://console.groq.com

    ```json
    "AI": {
      "ApiKey": "YOUR_GROQ_API_KEY_HERE",
      "BaseUrl": "https://api.groq.com/openai/v1",
      "Model": "llama-3.3-70b-versatile"
    }
    ```

5.  **Run the Application:**
    *   Press **F5** or click the **Run** button in Visual Studio.
    *   The application will automatically:
        *   Connect to MongoDB and create the `ClientManagerDb` database
        *   Seed sample client data if the database is empty
        *   Launch at http://localhost:5114

## Key Features

*   **Database:** Uses **MongoDB** for a flexible, document-based NoSQL database.
*   **Authentication:** Full user authentication with login/register functionality using cookie-based sessions.
*   **Authorization:** All client pages and API endpoints are protected and require authentication.
*   **Client Management:** Full **CRUD** (Create, Read, Update, Delete) operations for client records.
*   **Search & Filter:** Search clients by name, company, notes, or keywords, and filter by priority.
*   **AI Analysis:** On the **Analyze** page for a client, click **Run AI Analysis** to:
    *   Generate a **Priority** (High/Medium/Low).
    *   Generate a **Summary** of engagement/potential.
    *   Extract **Keywords** from the client's `Notes / CV Content`.
*   **RESTful API:** Complete API endpoints at `/api/clients` and `/api/ai` for programmatic access.
*   **Dashboard:** Overview of client statistics and priority breakdown.

## Project Structure

*   `Models/`: Data models (Client, User)
*   `Data/`: MongoDB context and database initialization
*   `Services/`: Business logic services (ClientService, AIService, AuthService)
*   `Controllers/`: RESTful API controllers (ClientsController, AIController)
*   `Pages/`: Razor Pages for UI (Dashboard, Clients, Account pages)
*   `appsettings.json`: Configuration for database connection, AI API, and logging

## API Endpoints

All API endpoints require authentication.

### Clients API (`/api/clients`)
- `GET /api/clients` - Get all clients
- `GET /api/clients/{id}` - Get client by ID
- `POST /api/clients` - Create new client
- `PUT /api/clients/{id}` - Update client
- `DELETE /api/clients/{id}` - Delete client
- `GET /api/clients/search?searchTerm=&priority=` - Search and filter clients

### AI API (`/api/ai`)
- `POST /api/ai/analyze/{clientId}` - Analyze client notes with AI
- `POST /api/ai/extract-pdf` - Extract text from uploaded PDF
