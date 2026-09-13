#!/bin/bash
# ============================================================
# SWE40006 Task 3 — WordPress Deployment Script
# Downloads and deploys WordPress to /var/www/html/
# ============================================================

set -euo pipefail

echo "=== Deploying WordPress ==="

# Download latest WordPress
cd /tmp
echo "Downloading WordPress..."
wget -q https://wordpress.org/latest.tar.gz -O latest.tar.gz

# Extract
echo "Extracting..."
tar -xzf latest.tar.gz

# Copy to web root
echo "Copying to /var/www/html/..."
sudo cp -r wordpress/* /var/www/html/

# Set permissions
echo "Setting permissions..."
sudo chown -R apache:apache /var/www/html
sudo chmod -R 755 /var/www/html/

# Remove default Apache test page if it exists
sudo rm -f /var/www/html/index.html

echo "=== WordPress deployed ==="
echo "Visit: http://$(curl -s http://169.254.169.254/latest/meta-data/public-ipv4)"
