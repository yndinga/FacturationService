# Script pour construire et pousser l'image Docker vers GitHub Container Registry (ghcr.io)
# Prérequis : docker login ghcr.io (avec un token GitHub avec droits packages)
# Usage : .\push-to-ghcr.ps1

$IMAGE_NAME = "ghcr.io/yndinga/facturationservice"
$TAG = "latest"

Write-Host "Construction de l'image Docker..." -ForegroundColor Cyan
docker build -t "${IMAGE_NAME}:${TAG}" .

if ($LASTEXITCODE -ne 0) {
    Write-Host "Erreur lors du build." -ForegroundColor Red
    exit 1
}

Write-Host "Poussee vers ghcr.io..." -ForegroundColor Cyan
docker push "${IMAGE_NAME}:${TAG}"

if ($LASTEXITCODE -ne 0) {
    Write-Host "Erreur lors du push. Verifiez : docker login ghcr.io" -ForegroundColor Red
    exit 1
}

Write-Host "Image publiee : ${IMAGE_NAME}:${TAG}" -ForegroundColor Green
