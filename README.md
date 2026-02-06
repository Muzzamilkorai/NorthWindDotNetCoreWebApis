**Step 1) Create the Web API Project**

Visual Studio

Create a new project

Choose ASP.NET Core Web API

Name it: NorthwindApi

Framework: .NET 8 (or .NET 7 if that’s what you have)

**Step 2) Install Packages**

Install-Package Microsoft.EntityFrameworkCore.SqlServer

Install-Package Microsoft.EntityFrameworkCore.Tools

**Step 3) Add Connection String**

Open appsettings.json and add:

{
  "ConnectionStrings": {
    "Northwind": "Server=YOUR_SERVER;Database=Northwind;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
