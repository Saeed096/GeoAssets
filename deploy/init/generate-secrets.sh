#!/bin/sh
# D-023: create the POC secrets in the private volume on first start. Existing files are never overwritten,
# so a real certificate (or a chosen password) can be placed in the volume instead.
set -eu

DIR=/secrets
HOST_NAMES="${GEOASSETS_HOST:-localhost}"   # one or more, separated by ";" (D-042)
APP_UID=1654        # "app" user in the .NET runtime image
DB_GID=999          # "postgres" group in the postgis/postgis image

# Checked at every start: a wrong value stops here with a reason, not later in the browser.
HOST_NAME=""
ALT_NAMES="DNS:localhost,IP:127.0.0.1"
OLD_IFS=$IFS
IFS=';'
set -f
for name in $HOST_NAMES; do
  case "$name" in
    '') continue ;;
    0.0.0.0 | [.-]* | *[!A-Za-z0-9.-]*)
      echo "init: GEOASSETS_HOST: '$name' is not a host name or an IPv4 address. Separate several with ';', without spaces, ports or https://" >&2
      exit 1 ;;
    *[!0-9.]*) ALT_NAMES="$ALT_NAMES,DNS:$name" ;;
    *) ALT_NAMES="$ALT_NAMES,IP:$name" ;;
  esac
  HOST_NAME="${HOST_NAME:-$name}"
done
set +f
IFS=$OLD_IFS
HOST_NAME="${HOST_NAME:-localhost}"

mkdir -p "$DIR"
umask 077

if [ ! -s "$DIR/db_password" ]; then
  openssl rand -base64 48 | tr -d '/+=\n' | cut -c1-40 > "$DIR/db_password"
  echo "init: database password generated"
else
  echo "init: database password exists, kept"
fi
# The app (owner) and postgres (group) may read it; nobody else.
chown "$APP_UID:$DB_GID" "$DIR/db_password"
chmod 0440 "$DIR/db_password"

if [ ! -s "$DIR/tls.crt" ] || [ ! -s "$DIR/tls.key" ]; then
  openssl req -x509 -newkey rsa:2048 -nodes -days 825 -sha256 \
    -subj "/CN=$HOST_NAME/O=GeoAssets POC" \
    -addext "subjectAltName=$ALT_NAMES" \
    -addext "basicConstraints=critical,CA:FALSE" \
    -addext "keyUsage=critical,digitalSignature,keyEncipherment" \
    -addext "extendedKeyUsage=serverAuth" \
    -keyout "$DIR/tls.key" -out "$DIR/tls.crt" 2>/dev/null
  echo "init: self-signed certificate generated for $ALT_NAMES"
else
  echo "init: certificate exists, kept"
fi
chown "$APP_UID:$APP_UID" "$DIR/tls.key" "$DIR/tls.crt"
chmod 0400 "$DIR/tls.key"
chmod 0444 "$DIR/tls.crt"
