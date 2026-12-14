
#!/bin/sh
set -e

BACKUP_DIR=/backups
TIMESTAMP=$(date +%Y-%m-%d_%H-%M-%S)
BACKUP_FILE="$BACKUP_DIR/devops_$TIMESTAMP.sql"

mkdir -p "$BACKUP_DIR"

echo "Starting MySQL backup..."

mysqldump \
  --single-transaction \
  --no-tablespaces \
  -h database \
  -u "$MYSQL_USER" \
  -p"$MYSQL_PASSWORD" \
  "$MYSQL_DATABASE" > "$BACKUP_FILE"

echo "Backup completed: $BACKUP_FILE"
