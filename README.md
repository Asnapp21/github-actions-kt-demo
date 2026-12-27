# GitHub Actions KT Demo - Zero-Touch Production Releases (Demo Mode)

A self-contained repo that demonstrates the proposed release pipeline for a .NET 8 + jQuery portal
with a PostgreSQL database and IIS on Windows EC2. **It needs no AWS account, no credentials and no servers.**

| Real | Simulated (logs only) |
|---|---|
| `dotnet publish` of both projects | AWS OIDC login |
| `Compress-Archive` zip + artifact upload/download | S3 upload |
| **Manual approval gate** (`environment: production`) | Secrets Manager lookup, SSM command |
| Backup + swap of files in a temp "IIS" folder | DbUp run against PostgreSQL, IIS AppPool stop/start |

```
src/PortalWebApp/                 ASP.NET Core 8 web app (wwwroot/js/dashboard.js)
src/PortalWebApp/PortalDbUp/      DbUp console app (Scripts/001_AddAuditColumns.sql)
.github/workflows/demo-deploy-prod.yml
```

## 3-minute setup (do this BEFORE the call)

1. **Push to GitHub (1 min).** Create a new repo (use a **public** repo or a paid plan - environment
   required reviewers are not available on private repos of free personal accounts). Then:
   ```powershell
   git init
   git add .
   git commit -m "KT demo"
   git branch -M main
   git remote add origin https://github.com/<you>/<repo>.git
   git push -u origin main
   ```
2. **Create the `production` environment with a reviewer (1.5 min).**
   1. Repo -> **Settings** -> **Environments** -> **New environment**.
   2. Name it exactly `production` -> **Configure environment**.
   3. Tick **Required reviewers**, search for **your own GitHub username**, select it, **Save protection rules**.
   4. If **Prevent self-review** is shown, leave it **unticked** - otherwise you cannot approve your own run.
3. **Dry run (30 s).** Repo -> **Actions** -> *Demo - Deploy to Production (simulated)* -> **Run workflow**.
   `build-and-package` runs (~1-2 min) and `deploy-production` shows **Waiting** with a **Review deployments**
   button. That confirms the gate works. Approve it once, or cancel the run.

## During the demo

1. Actions -> **Run workflow** -> open the run.
2. When `build-and-package` is green, scroll to **Artifacts** and show `portal-release-N` (zips of both projects).
3. `deploy-production` shows **Waiting for review** -> click **Review deployments** -> tick **production** ->
   type a comment -> **Approve and deploy**.
4. Open the job logs and walk through: OIDC -> S3 -> Secrets Manager -> SSM -> DbUp (DB first) -> IIS stop, backup, swap, start.
5. Show the **Summary** page and, under Settings -> Environments, who approved (the audit trail).

Tip: start the run ~2 minutes before you reach the demo slide so the build is already done.

## Troubleshooting

- *No "Required reviewers" option*: repo is private on a free plan. Make it public, or use a paid plan.
- *Deploy job starts without asking*: the environment name is not exactly `production`.
- *"Prevent self-review" blocks you*: untick it, or add a teammate as reviewer.
- *Artifact not found*: re-run all jobs (the artifact name includes the run number).

## Going real later

Replace the `[SIMULATED]` steps with `aws-actions/configure-aws-credentials@v4` (role-to-assume, OIDC),
`aws s3 cp`, `aws secretsmanager get-secret-value` and `aws ssm send-command` running a PowerShell script on the EC2 instance.
