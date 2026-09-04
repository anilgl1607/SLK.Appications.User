# Web API Connectivity Guide & Best Practices

If you host your Web API in the same Kubernetes namespace (`school-mngmnt-app`), it can securely communicate with the database internally without going over the public internet or needing any port forwarding.

## 1. Internal Connection Credentials
Because the Web API is running in the same namespace as the database, you must use the internal Kubernetes Service name (`postgres-service`) as the Host.

- **Host**: `postgres-service`
- **Port**: `5432`
- **Database**: `schooldb`
- **Username**: `admin`
- **Password**: `schooladmin123`

## 2. Example Connection Strings

### C# (.NET Core / Entity Framework / Npgsql)
If hardcoding in `appsettings.json` (Not recommended for production, see Best Practices below):
```json
"ConnectionStrings": {
  "DefaultConnection": "Host=postgres-service;Port=5432;Database=schooldb;Username=admin;Password=schooladmin123;"
}
```

### Node.js (Prisma, TypeORM) or Python
```text
postgresql://admin:schooladmin123@postgres-service:5432/schooldb
```

---

## 3. Kubernetes Best Practices for Web API Connectivity

### A. Never Hardcode Passwords in `appsettings.json`
Instead of putting your connection string directly into your API's configuration files (which might get committed to Git), you should pass the credentials as Environment Variables directly from your existing Kubernetes Secret (`postgres-secret`).

### B. Example Web API Deployment Manifest
When you write your `api-deployment.yaml`, you can inject the database credentials like this:

```yaml
apiVersion: apps/v1
kind: Deployment
metadata:
  name: school-api
  namespace: school-mngmnt-app
spec:
  replicas: 1
  selector:
    matchLabels:
      app: school-api
  template:
    metadata:
      labels:
        app: school-api
    spec:
      containers:
        - name: school-api
          image: your-api-image:latest
          ports:
            - containerPort: 8080
          
          # Injecting credentials from the existing secret
          env:
            - name: DB_HOST
              value: "postgres-service"
            - name: DB_PORT
              value: "5432"
            - name: DB_NAME
              valueFrom:
                secretKeyRef:
                  name: postgres-secret
                  key: POSTGRES_DB
            - name: DB_USER
              valueFrom:
                secretKeyRef:
                  name: postgres-secret
                  key: POSTGRES_USER
            - name: DB_PASSWORD
              valueFrom:
                secretKeyRef:
                  name: postgres-secret
                  key: POSTGRES_PASSWORD
                  
            # In C#, if you want to override the DefaultConnection string directly via env vars:
            - name: ConnectionStrings__DefaultConnection
              value: "Host=postgres-service;Port=5432;Database=$(DB_NAME);Username=$(DB_USER);Password=$(DB_PASSWORD);"
```

### C. Use Readiness Probes
Always configure a Readiness Probe in your Web API deployment. If your API fails to connect to the database on startup, the probe will fail, and Kubernetes will prevent routing user traffic to the broken API pod until the database connection recovers.
