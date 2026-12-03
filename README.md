# VCMessaging

Small .NET 10 API for the VEXCASH assessment. You send a credit number and a template ID, the app fills the template with the customer's data, sends the SMS through MessageBird (Bird) and saves the response in the database.

## Setup

You need .NET 10 and Docker.

```bash
cp .env.example .env
docker compose up -d
dotnet tool restore
dotnet ef database update --project VCMessaging.Infrastructure --startup-project VCMessaging.Api
dotnet run --project VCMessaging.Api
```

The API runs on `http://localhost:5137`. Postgres runs on port `5440`. On first start, it seeds three customers and three templates (reminder, warning, termination).

## Endpoints

- `GET /api/customers/{creditNumber}`
- `GET /api/templates`
- `POST /api/sms/send`
- `GET /api/sms/{id}`

Example:

```bash
curl -X POST http://localhost:5137/api/sms/send \
  -H "Content-Type: application/json" \
  -d '{"creditNumber":"CUS-10001","templateId":1}'
```

Every send is stored in the `Messages` table with its status (`Pending`, `Sent` or `Failed`), the provider message ID and the full provider response. `Sent` only means the provider accepted the message, not that it was delivered.

## SMS provider

Without an access key, the app uses a fake provider, so nothing is sent and it's free. To use the real Bird API, set the key as an environment variable:

```bash
export MessageBird__AccessKey="your-key"
```

Note: MessageBird has moved to Bird, and the free test keys aren't available anymore. I tested with the live API, but Bird requires a verified business sender, so the requests were rejected with `SMSSenderNotConfigured`. The app saved those responses correctly, so the integration works. It just needs a verified sender.

## Tests

```bash
dotnet test
```