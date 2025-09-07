# Medical Appointment System

## Requirements

- .NET 10 preview 7
- PostgreSQL 17
- Node.js 22
- Angular 20
- Docker 24+
- Docker Compose

## Running the Application

### Using Docker & Docker Compose
Make sure you have Docker and Docker Compose installed.
1. Clone the repository
2. cd into scripts directory: `cd scripts`
3. Run `chmod +x run.sh && ./run.sh`
4. Open your browser and navigate to `http://localhost:8480/` for the frontend and `http://localhost:8400/` for the backend.
5. For openapi documentation, navigate to `http://localhost:8400/scalar`

### Running the Application Locally
Make sure you have .NET 10 preview 7, PostgreSQL 17, Node.js 22, and Angular CLI 20 installed.
1. Clone the repository
2. To run the backend, run `cd backend/MedicalAppointmentSystem/MedicalAppointmentSystem.Backend && dotnet run`
3. To run the frontend, run `cd frontend/medical-appointment-system-frontend && npm install && ng serve`
4. Open your browser and navigate to `http://localhost:4200/` for the frontend and `http://localhost:5253/` for the backend.
5. For openapi documentation, navigate to `http://localhost:5253/scalar`

