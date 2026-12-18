# One-shot init container (D-023): generates the self-signed certificate and the database password.
FROM alpine:3.22
RUN apk add --no-cache openssl
COPY generate-secrets.sh /usr/local/bin/generate-secrets.sh
RUN chmod 0755 /usr/local/bin/generate-secrets.sh
ENTRYPOINT ["/usr/local/bin/generate-secrets.sh"]
