---

description: "Task list for BucketList Application"
---

# Tasks: BucketList Application

**Input**: Design documents from `/specs/main/`
**Prerequisites**: `plan.md` (required), `spec.md` (required), `research.md`, `data-model.md`, `contracts/`

**Tests**: Not requested in spec; no test tasks included.

**Organization**: Tasks are grouped by user story to enable independent implementation and testing of each story.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: Can run in parallel (different files, no dependencies)
- **[Story]**: Which user story this task belongs to (e.g., US1, US2, US3)
- Include exact file paths in descriptions

## Phase 1: Setup (Shared Infrastructure)

**Purpose**: Project initialization and basic structure

- [x] T001 Create solution structure and projects in `src/BucketList.Web/BucketList.Web.csproj` and `tests/`
- [x] T002 Add ASP.NET Core, EF Core, and Identity packages in `src/BucketList.Web/BucketList.Web.csproj`
- [x] T003 [P] Add base configuration in `src/BucketList.Web/appsettings.json`
- [x] T004 [P] Add development configuration in `src/BucketList.Web/appsettings.Development.json`
- [x] T005 [P] Add launch profile in `src/BucketList.Web/Properties/launchSettings.json`

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: Core infrastructure that MUST be complete before ANY user story can be implemented

**⚠️ CRITICAL**: No user story work can begin until this phase is complete

- [x] T006 Create EF Core context in `src/BucketList.Web/Data/AppDbContext.cs`
- [x] T007 [P] Configure Identity and authentication in `src/BucketList.Web/Program.cs`
- [x] T008 [P] Add base entity/audit fields in `src/BucketList.Web/Models/EntityBase.cs`
- [x] T009 Add migrations setup and seed hook in `src/BucketList.Web/Data/DbSeeder.cs`
- [x] T010 Add global error handling and validation helpers in `src/BucketList.Web/Services/ErrorHandling.cs`
- [x] T011 [P] Add background job host registration in `src/BucketList.Web/BackgroundJobs/JobRegistry.cs`

**Checkpoint**: Foundation ready - user story implementation can now begin

---

## Phase 3: User Story 1 - Auth + Bucket Lists (Priority: P1) 🎯 MVP

**Goal**: Users can register/login and create, view, update, and delete bucket lists.

**Independent Test**: Register a user, log in, create a list, edit it, delete it, and see updates reflected in the list view.

### Implementation for User Story 1

- [x] T012 [P] [US1] Create Identity user model in `src/BucketList.Web/Models/ApplicationUser.cs`
- [x] T013 [P] [US1] Create bucket list model in `src/BucketList.Web/Models/BucketList.cs`
- [x] T014 [P] [US1] Wire bucket list entity into `src/BucketList.Web/Data/AppDbContext.cs`
- [x] T015 [US1] Implement auth pages in `src/BucketList.Web/Pages/Account/Login.cshtml` and `src/BucketList.Web/Pages/Account/Register.cshtml`
- [x] T016 [US1] Implement logout flow in `src/BucketList.Web/Pages/Account/Logout.cshtml`
- [x] T017 [US1] Implement list service in `src/BucketList.Web/Services/BucketListService.cs`
- [x] T018 [US1] Implement list pages in `src/BucketList.Web/Pages/Lists/Index.cshtml`, `Create.cshtml`, `Edit.cshtml`, `Delete.cshtml`
- [x] T019 [US1] Update navigation for auth/list pages in `src/BucketList.Web/Pages/Shared/_Layout.cshtml`

**Checkpoint**: User Story 1 fully functional and testable independently

---

## Phase 4: User Story 2 - List Items + Completion (Priority: P2)

**Goal**: Users can add, edit, delete, and complete items on a bucket list.

**Independent Test**: Open a list, add an item, edit it, mark complete/uncomplete, and delete it.

### Implementation for User Story 2

- [x] T020 [P] [US2] Create list item model in `src/BucketList.Web/Models/BucketListItem.cs`
- [x] T021 [P] [US2] Wire list items into `src/BucketList.Web/Data/AppDbContext.cs`
- [x] T022 [US2] Implement list item service in `src/BucketList.Web/Services/BucketListItemService.cs`
- [x] T023 [US2] Implement list details and item CRUD in `src/BucketList.Web/Pages/Lists/Details.cshtml`
- [x] T024 [US2] Implement completion toggles in `src/BucketList.Web/Pages/Lists/Details.cshtml`
- [x] T025 [US2] Update last edited tracking in `src/BucketList.Web/Services/BucketListService.cs`

**Checkpoint**: User Story 2 fully functional and testable independently

---

## Phase 5: User Story 3 - Ideas Library (Priority: P3)

**Goal**: Users can browse ideas and add an idea to a list as an item.

**Independent Test**: Browse ideas, filter/search, select an idea, and add it to a list.

### Implementation for User Story 3

- [x] T026 [P] [US3] Create idea model in `src/BucketList.Web/Models/Idea.cs`
- [x] T027 [P] [US3] Add idea seeding in `src/BucketList.Web/Data/DbSeeder.cs`
- [x] T028 [US3] Implement idea service in `src/BucketList.Web/Services/IdeaService.cs`
- [x] T029 [US3] Implement ideas browse UI in `src/BucketList.Web/Pages/Ideas/Index.cshtml`
- [x] T030 [US3] Implement idea detail UI in `src/BucketList.Web/Pages/Ideas/Details.cshtml`
- [x] T031 [US3] Implement add-from-idea flow in `src/BucketList.Web/Pages/Lists/Details.cshtml`

**Checkpoint**: User Story 3 fully functional and testable independently

---

## Phase 6: Polish & Cross-Cutting Concerns

**Purpose**: Improvements that affect multiple user stories

- [x] T032 [P] Update `README.md` with setup notes
- [x] T033 Validate steps in `specs/main/quickstart.md`

---

## Dependencies & Execution Order

### Phase Dependencies

- **Setup (Phase 1)**: No dependencies - can start immediately
- **Foundational (Phase 2)**: Depends on Setup completion - BLOCKS all user stories
- **User Stories (Phase 3+)**: All depend on Foundational phase completion
- **Polish (Final Phase)**: Depends on all desired user stories being complete

### User Story Dependencies

- **US1 (P1)**: Can start after Foundational - no dependencies on other stories
- **US2 (P2)**: Can start after Foundational - integrates with US1 data
- **US3 (P3)**: Can start after Foundational - integrates with US1/US2 data

### Within Each User Story

- Models before services
- Services before pages/controllers
- Core implementation before integration

### Parallel Opportunities

- Setup tasks marked [P] can run in parallel
- Foundational tasks marked [P] can run in parallel
- Within each story, model tasks marked [P] can run in parallel

---

## Parallel Example: User Story 1

```bash
Task: "Create Identity user model in src/BucketList.Web/Models/ApplicationUser.cs"
Task: "Create bucket list model in src/BucketList.Web/Models/BucketList.cs"
Task: "Wire bucket list entity into src/BucketList.Web/Data/AppDbContext.cs"
```

---

## Parallel Example: User Story 3

```bash
Task: "Create idea model in src/BucketList.Web/Models/Idea.cs"
Task: "Add idea seeding in src/BucketList.Web/Data/DbSeeder.cs"
```

---

## Implementation Strategy

### MVP First (User Story 1 Only)

1. Complete Phase 1: Setup
2. Complete Phase 2: Foundational
3. Complete Phase 3: User Story 1
4. **Stop and validate** User Story 1 independently

### Incremental Delivery

1. Setup + Foundational → Foundation ready
2. Add US1 → Validate
3. Add US2 → Validate
4. Add US3 → Validate
5. Add US4 → Validate

### Parallel Team Strategy

1. Team completes Setup + Foundational together
2. Once Foundational is done:
   - Developer A: US1
   - Developer B: US2
   - Developer C: US3

---

## Notes

- [P] tasks = different files, no dependencies
- [Story] label maps task to specific user story for traceability
- Each user story should be independently completable and testable
- Avoid: vague tasks, same file conflicts, cross-story dependencies that break independence
