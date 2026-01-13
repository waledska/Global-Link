# Traveler Trip API - Quick Reference

## 📋 **Simplified Trip Request**

### POST /api/TravelerTrip

```json
{
  "fromCountry": "Egypt",
  "fromCity": "Cairo",
  "toCountry": "USA",
  "toCity": "New York",
  "departureDate": "2025-12-01T10:00:00Z",
  "returnDate": "2025-12-15T10:00:00Z",
  "capacityKg": 20,
  "notes": "Can carry electronics",
  "maxPackageWeightKg": 5,
  "receiveAddressId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "receiveWindowStartUtc": "2025-11-25T08:00:00Z",
  "receiveByDeadlineUtc": "2025-11-30T18:00:00Z"
}
```

---

## ✅ **Required Fields**

| Field | Type | Description |
|-------|------|-------------|
| `fromCountry` | string | Departure country |
| `fromCity` | string | Departure city |
| `toCountry` | string | Destination country |
| `toCity` | string | Destination city |
| `departureDate` | datetime | When traveler departs |
| `returnDate` | datetime | When traveler returns |
| `capacityKg` | decimal | Total capacity in kg |

---

## 🔧 **Optional Fields**

| Field | Type | Description |
|-------|------|-------------|
| `notes` | string | Additional notes |
| `maxPackageWeightKg` | decimal | Max weight per package |
| `receiveAddressId` | guid | Where to receive packages |
| `receiveWindowStartUtc` | datetime | When available to receive |
| `receiveByDeadlineUtc` | datetime | Latest receive time |

---

## ❌ **Removed Fields** (No longer needed)

- ~~`maxLengthCm`~~ - Removed
- ~~`maxWidthCm`~~ - Removed
- ~~`maxHeightCm`~~ - Removed
- ~~`receiveWindowEndUtc`~~ - Removed (use `receiveByDeadlineUtc` instead)

---

## 📊 **Example Responses**

### Success Response
```json
{
  "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "travelerId": "user123",
  "travelerName": "John Doe",
  "fromCountry": "Egypt",
  "fromCity": "Cairo",
  "toCountry": "USA",
  "toCity": "New York",
  "departureDate": "2025-12-01T10:00:00Z",
  "returnDate": "2025-12-15T10:00:00Z",
  "capacityKg": 20,
  "usedCapacityKg": 0,
  "availableCapacityKg": 20,
  "notes": "Can carry electronics",
  "status": "Open",
  "maxPackageWeightKg": 5,
  "receiveAddressId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "receiveWindowStartUtc": "2025-11-25T08:00:00Z",
  "receiveByDeadlineUtc": "2025-11-30T18:00:00Z",
  "createdAt": "2025-11-08T10:23:27.161Z",
  "offers": [],
  "matches": []
}
```

---

## 🚀 **All Trip Endpoints**

| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/TravelerTrip` | Create new trip |
| GET | `/api/TravelerTrip/{id}` | Get trip details |
| GET | `/api/TravelerTrip/my-trips` | Get user's trips |
| PUT | `/api/TravelerTrip/{id}` | Update trip |
| DELETE | `/api/TravelerTrip/{id}` | Delete trip |
| PUT | `/api/TravelerTrip/{id}/capacity` | Update capacity |
| GET | `/api/TravelerTrip/{id}/capacity` | Get capacity info |
| POST | `/api/TravelerTrip/search` | Search trips |
| GET | `/api/TravelerTrip/{id}/analytics` | Get trip analytics |

---

## 💡 **Tips**

1. **Weight Limit**: Use `maxPackageWeightKg` to limit individual package weight
2. **Receive Window**: Set `receiveWindowStartUtc` and `receiveByDeadlineUtc` to define when you can receive packages
3. **Capacity**: `capacityKg` is total capacity, system tracks `usedCapacityKg` automatically
4. **Status**: Trips start as "Open" and can be "Closed" or "Completed"

---

## ⚠️ **Migration Required**

If you're updating from a previous version, run:

```bash
cd globalLink
dotnet ef database update
```

This will remove the old dimension fields from the database.

---

**Last Updated**: November 8, 2025  
**Version**: Simplified API (v2)


