---
name: final-verification
description: Final Verification, Kubernetes Container Redeployment, and Direct Ingress Verification
---

## Skill: Final Verification & Deployment

Before closing any task or feature implementation, follow these steps:

### 1. Build Verification

1. Confirm edited files compile with zero warnings and zero errors:
   ```powershell
   dotnet build
   ```
2. If build fails, state whether the failure is:
   - Caused by the new change
   - Pre-existing
   - Environmental
3. Strictly enforce the zero warnings policy across all projects (`SLK.Models`, `SLK.Dto`, `SLK.DataAccess`, `SLK.EfCore`, `SLK.BServices`, `SLK.User.Api`).

---

### 2. Container Re-deployment (`redeploy.ps1`)

When code changes need to be deployed to the local Kubernetes cluster (`desktop-control-plane` / `school-mngmnt-app`), execute the automated redeployment script:

```powershell
.\redeploy.ps1
```

#### What `redeploy.ps1` handles automatically:

1. **NuGet Authentication**: Reads the GitHub package token directly from `$env:APPDATA\NuGet\NuGet.Config`.
2. **Docker Build**: Builds `slk-user-api:latest` with `--no-cache` and the authenticated token.
3. **Containerd Local Cluster Import**: Saves the image tar and imports it directly into containerd's `k8s.io` namespace on `desktop-control-plane` using a temporary loader pod (`chroot /host ctr -n k8s.io image import /tmp/slk-user-api.tar`), avoiding cached image stale states.
4. **Rollout & Verification**: Applies `k8s/app.yaml`, restarts `deployment/slk-user-api` in namespace `school-mngmnt-app`, and waits for rollout completion.

---

### 3. Direct Testing via Ingress (No Port-Forwarding Needed)

Do **NOT** run `kubectl port-forward` for testing APIs or checking responses.

The cluster utilizes NGINX Ingress (`k8s/ingress.yaml`) paired with local DNS entries in `C:\Windows\System32\drivers\etc\hosts`:

```text
127.0.0.1  api.school.local
127.0.0.1  pgadmin.school.local
```

#### Verification Endpoints:

- **API Base URL**: `http://api.school.local` (Port 80)
- **PgAdmin Base URL**: `http://pgadmin.school.local` (Port 80)

#### Example Verification Commands:

```powershell
# Verify API Health / Roles:
curl.exe -s http://api.school.local/eapi-role/v1/role

# Verify Permissions Hierarchy:
curl.exe -s http://api.school.local/eapi-permissions/v1/permissions

# Verify Permissions by Type:
curl.exe -s http://api.school.local/eapi-permissions/v1/permissions/type/0
curl.exe -s http://api.school.local/eapi-permissions/v1/permissions/type/module
```

---

### 4. Git Synchronization

1. Keep commits strictly on the active task branch (e.g., `task/0002`).
2. Stage and commit meaningful messages:
   ```powershell
   git add .
   git commit -m "<type>(<scope>): <concise description>"
   git push origin <branch>
   ```
