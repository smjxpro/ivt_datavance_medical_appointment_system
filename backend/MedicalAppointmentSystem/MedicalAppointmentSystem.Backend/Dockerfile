FROM mcr.microsoft.com/dotnet/sdk:10.0-preview AS build
WORKDIR /src
COPY ["backend/MedicalAppointmentSystem/MedicalAppointmentSystem.Backend/MedicalAppointmentSystem.Backend.csproj", "backend/MedicalAppointmentSystem/MedicalAppointmentSystem.Backend/"]
RUN dotnet restore "backend/MedicalAppointmentSystem/MedicalAppointmentSystem.Backend/MedicalAppointmentSystem.Backend.csproj"
COPY . .
WORKDIR "/src/backend/MedicalAppointmentSystem/MedicalAppointmentSystem.Backend"
RUN dotnet build "MedicalAppointmentSystem.Backend.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "MedicalAppointmentSystem.Backend.csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0-preview AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "MedicalAppointmentSystem.Backend.dll"]