#!/bin/bash
# ============================================================
# SWE40006 Task 3 — WordPress Local Database Setup
# Run BEFORE migrating to RDS (Pass level setup)
# ============================================================

set -euo pipefail

DB_NAME="wordpress_db"
DB_USER="wp_user"
DB_PASS="Password123!"

echo "=== Creating WordPress local database ==="

sudo mysql -u root << SQL
CREATE DATABASE IF NOT EXISTS ${DB_NAME};
CREATE USER IF NOT EXISTS '${DB_USER}'@'localhost' IDENTIFIED BY '${DB_PASS}';
GRANT ALL PRIVILEGES ON ${DB_NAME}.* TO '${DB_USER}'@'localhost';
FLUSH PRIVILEGES;
SHOW DATABASES;
SQL

echo "=== WordPress database created ==="
echo "DB_NAME: ${DB_NAME}"
echo "DB_USER: ${DB_USER}"
echo "DB_HOST: localhost"
