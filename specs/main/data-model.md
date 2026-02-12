# Data Model

## Entities

### User
- **Fields**: id (GUID), email, passwordHash, createdAt, updatedAt
- **Relationships**: 1..* BucketLists

### BucketList
- **Fields**: id (GUID), userId (FK), title, description?, lastEditedAt, createdAt, updatedAt
- **Relationships**: 1..* BucketListItems
- **Validation**: title required (1-100 chars)

### BucketListItem
- **Fields**: id (GUID), listId (FK), ideaId? (FK), title, notes?, targetDate?, isCompleted, completedAt?, createdAt, updatedAt
- **Validation**: title required (1-150 chars)

### Idea
- **Fields**: id (GUID), title, description?, category, createdAt, updatedAt
- **Relationships**: 0..* BucketListItems (optional reference)

## State/Transitions
- **BucketListItem**: `isCompleted=false` → mark complete (sets `completedAt`), unmark complete (clears `completedAt`).
- **BucketList**: `lastEditedAt` updated on any list or item mutation.

