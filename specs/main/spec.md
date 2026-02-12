# BucketList Application

## Summary
A .NET-based bucket list web application where users can register or log in, create and manage bucket lists, browse a library of ideas to add to their lists, and check off completed items.

## Goals
- Provide secure user registration and login.
- Enable users to create, edit, and delete bucket lists.
- Allow users to add, edit, delete, and complete list items.
- Offer a browseable ideas library to seed bucket list items.

## Non-Goals
- Social sharing or collaboration features.
- Native mobile apps.
- Payment, subscriptions, or monetization.

## Personas
- **Authenticated User**: Manages personal bucket lists and items.

## Functional Requirements
1. **Authentication**
   - Users can register with email and password.
   - Users can log in and log out.
   - Sessions use secure cookies or token-based auth.

2. **Bucket Lists**
   - Users can create, rename, and delete bucket lists.
   - Users can view all of their bucket lists.
   - Each list tracks last edited time.

3. **List Items**
   - Users can add items to a list (title, optional notes, optional target date).
   - Users can edit or delete items.
   - Users can mark items as completed and unmark them.

4. **Ideas Library**
   - Users can browse a library of bucket list ideas.
   - Users can add an idea to a selected list, creating a new item from it.
   - Ideas can be filtered by category and searched by keyword.


## Non-Functional Requirements
- Secure password storage and authentication.
- Basic audit fields for created/updated timestamps.
- Reasonable performance for small to medium usage (up to 10k users).

## Data Requirements
- User accounts.
- Bucket lists linked to users.
- List items linked to bucket lists (optionally linked to ideas).
- Ideas library items and categories.

## Success Criteria
- Users can manage bucket lists and items without errors.
- Ideas library integrates into list item creation.
