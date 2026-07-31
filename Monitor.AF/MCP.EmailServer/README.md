# MCP Email Server

An HTTP MCP server that exposes a `send_email` tool and runs in Azure Container Apps.

## MCP endpoint

- Health check: `GET /health`
- MCP transport: `/mcp`

The `send_email` tool accepts:

- `to`: one recipient email address
- `subject`: plain-text subject, up to 200 characters
- `body`: plain-text or HTML content, up to 20,000 characters
- `isHtml`: optional; defaults to `false`

## Configuration

Configure these environment variables on the container app. Store credentials as
Azure Container Apps secrets and reference them from environment variables; do not
put credentials in source control or a publish profile.

| Variable | Required | Default | Purpose |
| --- | --- | --- | --- |
| `SMTP_HOST` | Yes | - | SMTP server hostname |
| `SMTP_FROM` | Yes | - | Verified sender address |
| `SMTP_PORT` | No | `587` | SMTP port |
| `SMTP_ENABLE_SSL` | No | `true` | Enable TLS |
| `SMTP_USER` | Provider-dependent | - | SMTP username |
| `SMTP_PASSWORD` | Provider-dependent | - | SMTP password or API key |

Example Azure CLI configuration (replace placeholders; avoid placing a real secret
in shell history for production):

```powershell
az containerapp secret set `
  --name email-mcp-server `
  --resource-group ConferenceResourceGroup `
  --secrets smtp-password="<smtp-password>"

az containerapp update `
  --name email-mcp-server `
  --resource-group ConferenceResourceGroup `
  --set-env-vars `
    SMTP_HOST="<smtp-host>" `
    SMTP_PORT="587" `
    SMTP_ENABLE_SSL="true" `
    SMTP_FROM="<verified-sender>" `
    SMTP_USER="<smtp-user>" `
    SMTP_PASSWORD="secretref:smtp-password"
```

## Local run

Set the configuration variables, then run:

```powershell
dotnet run
```

The server listens on the ASP.NET Core URL configured by the environment. The
Docker image configures port `8080`.

## Build the container

From this directory:

```powershell
docker build -t mcp-email-server .
```
