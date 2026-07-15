@echo off
cd backend
dotnet restore
dotnet run --urls http://localhost:5000
pause
