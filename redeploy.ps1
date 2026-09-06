Write-Host "=== 1. Reading NuGet credentials ===" -ForegroundColor Cyan
$token = ([xml](Get-Content $env:APPDATA\NuGet\NuGet.Config)).configuration.packageSourceCredentials.github.add | Where-Object { $_.key -eq 'ClearTextPassword' } | Select-Object -ExpandProperty value

Write-Host "=== 2. Building Docker image slk-user-api:latest ===" -ForegroundColor Cyan
docker build --no-cache --build-arg GITHUB_TOKEN=$token -t slk-user-api:latest .
if ($LASTEXITCODE -ne 0) { Write-Error "Docker build failed"; exit 1 }

Write-Host "=== 3. Exporting & Loading image into local Kubernetes containerd ===" -ForegroundColor Cyan
docker save slk-user-api:latest -o slk-user-api.tar

$podYaml = "apiVersion: v1`nkind: Pod`nmetadata:`n  name: k8s-image-loader`n  namespace: default`nspec:`n  nodeName: desktop-control-plane`n  containers:`n  - name: loader`n    image: busybox`n    command: [`"sleep`", `"300`"]`n    securityContext:`n      privileged: true`n    volumeMounts:`n    - name: host-root`n      mountPath: /host`n  volumes:`n  - name: host-root`n    hostPath:`n      path: /"
$podYaml | kubectl apply -f -

kubectl wait --for=condition=Ready pod/k8s-image-loader -n default --timeout=60s
kubectl cp slk-user-api.tar default/k8s-image-loader:/host/tmp/slk-user-api.tar
kubectl exec k8s-image-loader -n default -- chroot /host ctr -n k8s.io image import /tmp/slk-user-api.tar
kubectl exec k8s-image-loader -n default -- rm -f /host/tmp/slk-user-api.tar
kubectl delete pod k8s-image-loader -n default --wait=false
Remove-Item slk-user-api.tar -Force

Write-Host "=== 4. Updating Kubernetes deployment ===" -ForegroundColor Cyan
kubectl apply -f k8s/app.yaml
kubectl rollout restart deployment/slk-user-api -n school-mngmnt-app
kubectl rollout status deployment/slk-user-api -n school-mngmnt-app --timeout=90s

Write-Host "=== Re-deployment Completed Successfully! ===" -ForegroundColor Green
kubectl get pods -n school-mngmnt-app -l app=slk-user-api