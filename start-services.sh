#!/bin/bash

# DeliverySystemMicroServicesApiNet - Start OpenWA + all microservices
# Each service runs on a different port

echo "Starting DeliverySystem MicroServices..."

# Colors for output
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
RED='\033[0;31m'
NC='\033[0m' # No Color

SCRIPT_DIR="$(cd "$(dirname "$0")" && pwd)"

# ──────────────────────────────────────────────
# 1. OpenWA Docker
# ──────────────────────────────────────────────
echo -e "${YELLOW}[1/2] OpenWA Docker container...${NC}"
if docker ps --format '{{.Names}}' 2>/dev/null | grep -qi "openwa"; then
    echo -e "${GREEN}[OK] OpenWA Docker is now running${NC}"
else
    for dir in "$HOME/OpenWA" "$SCRIPT_DIR/../OpenWA" "/c/OpenWA" "/d/OpenWA"; do
        if [ -f "$dir/docker-compose.yml" ] || [ -f "$dir/docker-compose.yaml" ]; then
            OPENWA_DIR="$dir"
            break
        fi
    done

    if [ -z "$OPENWA_DIR" ]; then
        echo -e "${YELLOW}[...] OpenWA not found. Cloning in $SCRIPT_DIR/../OpenWA ...${NC}"
        cd "$SCRIPT_DIR/.."
        git clone https://github.com/rmyndharis/OpenWA.git
        OPENWA_DIR="$SCRIPT_DIR/../OpenWA"
        echo -e "${GREEN}[OK] OpenWA cloned${NC}"
    fi

    echo -e "${YELLOW}[...] Starting OpenWA Docker from: $OPENWA_DIR${NC}"
    cd "$OPENWA_DIR" && docker compose up -d && cd - > /dev/null
    echo -e "${GREEN}[OK] OpenWA Docker up${NC}"
fi

# ──────────────────────────────────────────────
# 2. Start all microservices
# ──────────────────────────────────────────────
echo -e "${YELLOW}[2/2] Starting microservices...${NC}"

# Service configurations
declare -A SERVICES
SERVICES["RestaurantsMicroServiceApiNet"]="5001"
SERVICES["CartMicroServiceApiNet"]="5002"
SERVICES["OrdersMicroServiceApiNet"]="5003"
SERVICES["PaymentMicroServiceApiNet"]="5004"
SERVICES["UsersManagementMicroServiceApiNet"]="5005"
SERVICES["NotificationMicroServiceApiNet"]="5006"

PIDS=()

# Function to kill any existing process on a given port
kill_port() {
    local port=$1
    local pid
    if [[ "$OSTYPE" == "msys" ]] || [[ "$OSTYPE" == "cygwin" ]]; then
        pid=$(powershell.exe -Command "Get-NetTCPConnection -LocalPort $port -ErrorAction SilentlyContinue | Select-Object -ExpandProperty OwningProcess" 2>/dev/null | tr -d '\r')
    else
        pid=$(lsof -t -i ":$port" 2>/dev/null)
    fi
    if [ -n "$pid" ]; then
        echo -e "${YELLOW}  Port $port is in use by PID $pid. Killing...${NC}"
        kill "$pid" 2>/dev/null
        sleep 1
    fi
}

# Function to start a service
start_service() {
    local service_name=$1
    local port=$2
    local project_path="$service_name/$service_name.Api/$service_name.csproj"

    if [ ! -f "$project_path" ]; then
        echo -e "${RED}Error: Project file $project_path not found${NC}"
        return 1
    fi

    kill_port "$port"

    echo -e "${YELLOW}Starting $service_name on port $port...${NC}"
    
    ASPNETCORE_ENVIRONMENT=Development \
    Microservices__RestaurantsApi=http://localhost:5001 \
    Microservices__NotificationApi=http://localhost:5006 \
    Microservices__OpenWA=http://localhost:2785 \
    Microservices__OpenWAApiKey=owa_k1_3b8d48bfb7bb52b07ba68f4f6863f3c5f8afa8c7437799f2779551c0637c538e \
    dotnet run --project "$project_path" --urls "http://localhost:$port" &
    local pid=$!
    PIDS+=($pid)
    
    echo -e "${GREEN}$service_name started (PID: $pid)${NC}"
}

# Function to stop all services
cleanup() {
    echo -e "\n${YELLOW}Stopping all services...${NC}"
    for pid in "${PIDS[@]}"; do
        if kill -0 "$pid" 2>/dev/null; then
            kill "$pid" 2>/dev/null
            echo -e "${GREEN}Stopped PID $pid${NC}"
        fi
    done
    echo -e "${GREEN}All services stopped${NC}"
    exit 0
}

# Set up trap to catch Ctrl+C
trap cleanup SIGINT SIGTERM

# Start all services
for service in "${!SERVICES[@]}"; do
    start_service "$service" "${SERVICES[$service]}"
done

echo -e "\n${GREEN}All services started!${NC}"
echo -e "${YELLOW}OpenWA:${NC}"
echo -e "  http://localhost:3000"
echo -e "${YELLOW}Microservices:${NC}"
for service in "${!SERVICES[@]}"; do
    echo -e "  $service: http://localhost:${SERVICES[$service]}/swagger"
done

# ──────────────────────────────────────────────
# 3. Open in browser
# ──────────────────────────────────────────────
echo -e "\n${YELLOW}Opening services in browser...${NC}"

open_url() {
    local url=$1
    if command -v start &>/dev/null; then
        start "$url"
    elif command -v xdg-open &>/dev/null; then
        xdg-open "$url"
    elif command -v open &>/dev/null; then
        open "$url"
    elif [[ "$OSTYPE" == "msys" ]] || [[ "$OSTYPE" == "cygwin" ]]; then
        powershell.exe -Command "Start-Process '$url'"
    else
        echo -e "${YELLOW}Could not open browser automatically. Open manually: $url${NC}"
    fi
}

# Give services a moment to start responding
sleep 3

for service in RestaurantsMicroServiceApiNet CartMicroServiceApiNet OrdersMicroServiceApiNet PaymentMicroServiceApiNet UsersManagementMicroServiceApiNet NotificationMicroServiceApiNet; do
    local_url="http://localhost:${SERVICES[$service]}/swagger"
    echo -e "  Opening ${GREEN}$local_url${NC}"
    open_url "$local_url"
    sleep 1
done

echo -e "\n${YELLOW}Press Ctrl+C to stop all services${NC}"

# Wait for all background processes
wait
