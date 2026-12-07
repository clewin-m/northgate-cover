FROM node:24.20.0-alpine AS dependencies
WORKDIR /work/src/frontend
ENV NG_CLI_ANALYTICS=false
COPY src/frontend/package.json src/frontend/package-lock.json ./
RUN npm ci
COPY src/frontend/ ./

FROM dependencies AS test
COPY tests/ /work/tests/
COPY especificacion/ /work/especificacion/
CMD ["sh", "-c", "npm test && npm run contract:check"]

FROM dependencies AS build
RUN npm run build

FROM nginx:1.28.3-alpine AS runtime
COPY --from=build /work/src/frontend/dist/northgate-web/browser/ /usr/share/nginx/html/
COPY src/frontend/nginx.conf /etc/nginx/conf.d/default.conf
EXPOSE 80
