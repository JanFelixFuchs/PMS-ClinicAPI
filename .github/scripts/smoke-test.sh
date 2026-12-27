JWT_SECRET="$(openssl rand -base64 48)"
echo "::add-mask::$JWT_SECRET"

docker run -d \
  --name smoke \
  --network host \
  --read-only \
  --tmpfs /tmp \
  --cap-drop=ALL \
  --security-opt=no-new-privileges \
  --pids-limit=200 \
  --memory=512m \
  -e ASPNETCORE_ENVIRONMENT=Production \
  -e CorsSettings__AllowedOrigins__0=https://localhost \
  -e CookieSettings__Secure=true \
  -e CookieSettings__SameSiteMode=Strict \
  -e CookieSettings__RestrictPath=true \
  -e JwtSettings__Issuer=smoke \
  -e JwtSettings__Audience=smoke \
  -e JwtSettings__Secret="$JWT_SECRET" \
  -e JwtSettings__AccessTokenLifetimeInMinutes=15 \
  -e JwtSettings__RefreshTokenLifetimeInDays=1 \
  -e DatabaseSettings__Server=localhost \
  -e DatabaseSettings__Port=5432 \
  -e DatabaseSettings__Database=smoke \
  -e DatabaseSettings__User=smoke \
  -e DatabaseSettings__Password=smoke-test-only \
  scan-candidate:ci

for _ in $(seq 1 30); do
  code=$(curl -s --max-time 5 -o /dev/null -w '%{http_code}' http://localhost:8080/api/health || true)
  if [ "$code" = "200" ]; then
    echo "App is healthy"
    exit 0
  fi
  
  if [ "$(docker inspect -f '{{.State.Running}}' smoke)" != "true" ]; then
    echo "Container exited early"
    docker logs smoke
    exit 1
  fi 
  
  sleep 2
done

echo "Timeout waiting for the app"
docker logs smoke
exit 1