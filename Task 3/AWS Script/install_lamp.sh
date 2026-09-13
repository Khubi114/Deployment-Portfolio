#!/bin/bash
# ============================================================
# SWE40006 Task 3 — LAMP Stack Installation Script
# Target: Amazon Linux 2023 EC2 instance
# Run as: sudo bash install_lamp.sh
# ============================================================

set -euo pipefail
echo "=== SWE40006 LAMP Stack Setup ==="

# 1. Update system packages
echo "[1/5] Updating system packages..."
sudo dnf update -y

# 2. Install Apache, MariaDB, PHP stack
echo "[2/5] Installing Apache, MariaDB, PHP..."
sudo dnf install -y \
    httpd \
    mariadb105-server \
    php \
    php-mysqlnd \
    php-gd \
    php-xml \
    php-mbstring \
    php-json \
    php-curl

# 3. Start and enable Apache
echo "[3/5] Starting Apache..."
sudo systemctl start httpd
sudo systemctl enable httpd

# 4. Start and enable MariaDB
echo "[4/5] Starting MariaDB..."
sudo systemctl start mariadb
sudo systemctl enable mariadb

# 5. Open firewall ports (if firewalld is active)
echo "[5/5] Configuring firewall..."
if systemctl is-active --quiet firewalld; then
    sudo firewall-cmd --permanent --add-service=http
    sudo firewall-cmd --permanent --add-service=https
    sudo firewall-cmd --reload
fi

echo "=== LAMP stack installed successfully ==="
echo "Apache status: $(systemctl is-active httpd)"
echo "MariaDB status: $(systemctl is-active mariadb)"
