# WEX Purchase Transactions API

REST API for storing purchase transactions in USD and retrieving them converted to a target currency using the [U.S. Treasury Reporting Rates of Exchange](https://fiscaldata.treasury.gov/datasets/treasury-reporting-rates-exchange/treasury-reporting-rates-of-exchange).

**Base URL:** `http://localhost:5000`

---

## Endpoints

### POST /api/purchase-transactions

Stores a new purchase transaction.

**Request body**

```json
{
  "description": "Coffee",
  "transactionDate": "2025-01-15",
  "amountUsd": 12.50
}
```

| Field             | Type     | Rules                                   |
|-------------------|----------|-----------------------------------------|
| `description`     | `string` | Required. Max 50 characters.            |
| `transactionDate` | `date`   | Required. Cannot be a future date.      |
| `amountUsd`       | `number` | Required. Must be greater than 0.       |

**Response `201 Created`**

Headers:
- `Location: /api/purchase-transactions/3fa85f64-5717-4562-b3fc-2c963f66afa6`

```json
{
  "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "description": "Coffee",
  "transactionDate": "2025-01-15",
  "amountUsd": 12.50
}
```

---

### GET /api/purchase-transactions/{id}

Retrieves a stored transaction by its ID.

**Path parameter**

| Parameter | Type   | Description                     |
|-----------|--------|---------------------------------|
| `id`      | `guid` | The transaction ID to retrieve. |

**Response `200 OK`**

```json
{
  "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "description": "Coffee",
  "transactionDate": "2025-01-15",
  "amountUsd": 12.50
}
```

| Status | Cause                  |
|--------|------------------------|
| `404`  | Transaction not found. |

---

### GET /api/purchase-transactions/{id}/converted?currency={currency}

Retrieves a stored transaction converted to the target currency.

The exchange rate is sourced from the U.S. Treasury Reporting Rates of Exchange. The most recent rate whose `record_date` is on or before the transaction date and within a 6-month window is used.

**Path parameter**

| Parameter | Type   | Description                     |
|-----------|--------|---------------------------------|
| `id`      | `guid` | The transaction ID to retrieve. |

**Query parameter**

| Parameter  | Type     | Description                                                              |
|------------|----------|--------------------------------------------------------------------------|
| `currency` | `string` | Required. Treasury currency label, e.g. `Brazil-Real`, `Canada-Dollar`. |

**Response `200 OK`**

```json
{
  "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "description": "Coffee",
  "transactionDate": "2025-01-15",
  "originalAmountUsd": 12.50,
  "targetCurrency": "Brazil-Real",
  "exchangeRateDate": "2025-01-10",
  "exchangeRate": 5.503,
  "convertedAmount": 68.79
}
```

---

## Error responses

| Status | Cause                                                                  |
|--------|------------------------------------------------------------------------|
| `400`  | Validation failure (missing/invalid fields, future date, etc.)         |
| `404`  | Transaction not found.                                                 |
| `422`  | No Treasury exchange rate available within 6 months of purchase date.  |
| `502`  | Treasury API unreachable or returned an error.                         |
| `500`  | Unexpected server error.                                               |

**Example 422 body**

```json
{
  "title": "Unprocessable Entity",
  "status": 422,
  "detail": "The purchase cannot be converted to 'Mars-Credit'"
}
```
