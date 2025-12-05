# Script para instalar dependencias NuGet en el proyecto WCF

Write-Host "==================================" -ForegroundColor Cyan
Write-Host "Instalando dependencias NuGet" -ForegroundColor Cyan
Write-Host "==================================" -ForegroundColor Cyan
Write-Host ""

# Cambiar al directorio del proyecto
$projectPath = "WcfService1"
Set-Location $projectPath

Write-Host "Instalando MySql.Data..." -ForegroundColor Yellow
Install-Package MySql.Data -Version 9.5.0

Write-Host "Instalando Confluent.Kafka..." -ForegroundColor Yellow
Install-Package Confluent.Kafka -Version 2.12.0

Write-Host "Instalando Newtonsoft.Json..." -ForegroundColor Yellow
Install-Package Newtonsoft.Json -Version 13.0.3

Write-Host "Instalando System.ServiceModel.Http..." -ForegroundColor Yellow
Install-Package System.ServiceModel.Http -Version 10.0.652802

Write-Host ""
Write-Host "==================================" -ForegroundColor Green
Write-Host "✓ Instalación completada" -ForegroundColor Green
Write-Host "==================================" -ForegroundColor Green
Write-Host ""
Write-Host "Siguiente paso:" -ForegroundColor Cyan
Write-Host "1. Asegúrate de que Docker esté corriendo (docker-compose up -d)" -ForegroundColor White
Write-Host "2. Inicializa la base de datos (bash init-database.sh)" -ForegroundColor White
Write-Host "3. Presiona F5 en Visual Studio para iniciar el servicio" -ForegroundColor White
