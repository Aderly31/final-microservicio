#!/usr/bin/env bash
# =============================================================================
#  ejecutar_final.sh - Panel de control del proyecto EcoRAEE UAC
#  Responsabilidad Social - Unidad 03 - Arquitectura Orientada a Servicios
#  (usa docker compose si existe; si no, podman-compose)
# =============================================================================
CYAN='\033[0;36m'; YELLOW='\033[1;33m'; BOLD='\033[1m'; NC='\033[0m'
DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"; cd "$DIR"

if command -v docker >/dev/null 2>&1; then CTR=docker; COMPOSE="docker compose"
elif command -v podman-compose >/dev/null 2>&1; then CTR=podman; COMPOSE="podman-compose"
else echo "Instale Docker o Podman + podman-compose."; exit 1; fi

pausar() { printf "\n${YELLOW}ENTER para continuar...${NC}"; read -r; }
titulo() { printf "\n${BOLD}${CYAN}== %s ==${NC}\n" "$1"; }

probar() {
  titulo "Salud del sistema"; curl -s localhost:8095/salud; echo
  titulo "Inicio"; curl -s -o /dev/null -w "HTTP %{http_code}\n" localhost:8095/
  titulo "Campañas"; curl -s -o /dev/null -w "HTTP %{http_code}\n" localhost:8095/Campanas
  titulo "Participantes"; curl -s -o /dev/null -w "HTTP %{http_code}\n" localhost:8095/Participantes
  titulo "Material educativo"; curl -s -o /dev/null -w "HTTP %{http_code}\n" localhost:8095/MaterialEducativo
  titulo "Recolección RAEE"; curl -s -o /dev/null -w "HTTP %{http_code}\n" localhost:8095/Recoleccion
  titulo "Reportes"; curl -s -o /dev/null -w "HTTP %{http_code}\n" localhost:8095/Reportes
}

while true; do
  clear
  printf "${CYAN}=====================================================================${NC}\n"
  printf "${BOLD}${CYAN}  ECORAEE UAC - Responsabilidad Social Universitaria (%s)${NC}\n" "$COMPOSE"
  printf "${CYAN}  Universidad Andina del Cusco - Arquitectura Orientada a Servicios${NC}\n"
  printf "${CYAN}=====================================================================${NC}\n"
  echo " 1) Levantar el sistema (API + MySQL)       5) Exportar RAEE a CSV"
  echo " 2) Contenedores (ps)                       6) Generar schema_bd.sql y datos_iniciales.sql"
  echo " 3) Ver logs del aplicativo web              7) Bajar todo (conserva datos)"
  echo " 4) Probar páginas principales               8) Bajar todo y BORRAR datos"
  echo " 0) Salir"
  echo " Aplicativo web: http://localhost:8095   |   MySQL (opcional): localhost:3308"
  read -rp " Opcion: " o
  case $o in
    1) $COMPOSE up -d --build; pausar;;
    2) $CTR ps --format "table {{.Names}}\t{{.Status}}\t{{.Ports}}" | grep -E "NAMES|ecoraee"; pausar;;
    3) $CTR logs --tail 30 ecoraee-web; pausar;;
    4) probar; pausar;;
    5) curl -s -o "reporte_raee_$(date +%Y%m%d_%H%M).csv" localhost:8095/Reportes/ExportarRaeeCsv && echo "Guardado."; pausar;;
    6) $CTR exec ecoraee-mysql mysqldump -uroot -praee123 --no-data --skip-comments --compact ecoraee_db > schema_bd.sql
       $CTR exec ecoraee-mysql mysqldump -uroot -praee123 --no-create-info --skip-comments --compact --complete-insert ecoraee_db > datos_iniciales.sql
       echo "Generados schema_bd.sql y datos_iniciales.sql"; pausar;;
    7) $COMPOSE down; pausar;;
    8) $COMPOSE down -v; pausar;;
    0) exit 0;;
  esac
done
