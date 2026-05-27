# Script para automatizar commit y push al repositorio de GitHub
$ErrorActionPreference = "Stop"

$repoUrl = "https://github.com/Usuario/SistemaEvaluacionINEA.git" # Cambiar 'Usuario' por tu nombre de usuario
$fechaHora = Get-Date -Format "yyyy-MM-dd HH:mm:ss"
$mensajeCommit = "Actualización automática: $fechaHora"

Write-Host "Iniciando proceso de sincronización con GitHub..." -ForegroundColor Cyan

# Comprobar si es un repositorio git
if (!(Test-Path .git)) {
    Write-Host "Inicializando repositorio Git..."
    git init
    git remote add origin $repoUrl
}

Write-Host "Agregando archivos..."
git add .

Write-Host "Creando commit..."
git commit -m $mensajeCommit

Write-Host "Subiendo cambios a la rama principal (main)..."
git branch -M main
git push -u origin main

Write-Host "Proceso completado exitosamente." -ForegroundColor Green
