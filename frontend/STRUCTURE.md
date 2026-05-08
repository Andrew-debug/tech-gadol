# Frontend Structure

Clean, modular organization demonstrating professional Next.js project setup with TanStack Query for state management.

## Directory Structure

```
src/
├── app/                        # Next.js app directory (routing)
│   ├── layout.tsx             # Root layout with QueryClientProvider
│   ├── providers.tsx          # TanStack Query + React providers
│   ├── page.tsx               # Home page
│   └── globals.css            # Global styles
│
├── components/                 # React components (UI only)
│   ├── Main.tsx               # Main application container
│   └── EnrichmentForm/        # Form feature components
│       ├── CSVPreview.tsx     # CSV preview table
│       ├── FileUploadArea.tsx # Drag-drop upload
│       └── SuccessState.tsx   # Success message
│
├── hooks/                      # Custom React hooks
│   └── useEnrichTrades.ts     # TanStack Query mutation for enrichment
│
├── services/                   # API and external services
│   └── api.ts                 # Trade enrichment API calls
│
├── types/                      # TypeScript types and interfaces
│   └── index.ts               # API response types
│
└── utils/                      # Helper functions
    ├── csv.ts                 # CSV validation and parsing
    └── drag-drop.ts           # Drag-drop event handlers
```

## Architecture

**Separation of Concerns:**

- **Components:** UI and user interaction only (no direct state management)
- **Hooks:** Custom hooks wrapping TanStack Query for data operations
- **Services:** API communication (HTTP requests)
- **Types:** TypeScript interfaces for type safety
- **Utils:** Reusable helper functions

**Data Flow:**

1. User interacts with components
2. Components call hooks
3. Hooks manage async state via TanStack Query
4. Services handle API calls
5. Types ensure type safety throughout

**State Management with TanStack Query:**

- **Mutations:** `useEnrichTrades()` handles file enrichment
- **Automatic:** Loading, error, success states managed by React Query
- **Caching:** 5-minute stale time, 10-minute cache time
- **Benefits:** No manual setState, no error handling boilerplate, automatic refetching

## Key Files

**src/app/providers.tsx** (15 lines)

- QueryClient configuration
- QueryClientProvider wrapper for entire app
- Stale time: 5 minutes, Cache time: 10 minutes

**src/components/Main.tsx** (95 lines)

- Orchestrates component composition and data flow
- Uses `useEnrichTrades()` hook for file enrichment
- Delegates to subcomponents for UI rendering

**src/hooks/useEnrichTrades.ts** (10 lines)

- Custom hook wrapping TanStack Query mutation
- Type-safe file input and EnrichmentResponse output
- Encapsulates mutation logic

**src/components/EnrichmentForm/FileUploadArea.tsx**

- Drag-drop upload UI
- File input selection
- Pure presentation component

**src/components/EnrichmentForm/CSVPreview.tsx**

- CSV data preview table
- Upload button
- Error display

**src/components/EnrichmentForm/SuccessState.tsx**

- Success message and stats
- Download and reset buttons

**src/services/api.ts**

- Centralized API calls
- Error handling
- URL configuration

**src/utils/csv.ts**

- CSV validation
- Data parsing with PapaParse
- File type checking

**src/utils/drag-drop.ts**

- Drag-drop event handlers
- File extraction logic

## Benefits of This Structure

✅ **Maintainability:** Each file has a single responsibility  
✅ **Testability:** Hooks and services can be tested independently  
✅ **Reusability:** Components and utilities are composable  
✅ **Scalability:** Easy to add features without modifying existing code  
✅ **Type Safety:** Full TypeScript coverage  
✅ **Professional:** Follows industry best practices  
✅ **State Management:** TanStack Query handles async state elegantly

## TanStack Query Integration

### Why TanStack Query?

- Automatically manages loading, error, and success states
- Built-in error handling and retries
- Caching and background refetching
- Reduces boilerplate code
- Type-safe with TypeScript

### Using TanStack Query in Components

```typescript
const mutation = useEnrichTrades();

// Call the mutation
mutation.mutate(file);

// Access states
mutation.isPending; // Loading state
mutation.error; // Error object
mutation.data; // Success response
mutation.reset(); // Reset mutation state
```

### Adding New Mutations

1. Create a custom hook in `hooks/`
2. Wrap TanStack Query's `useMutation()`
3. Use in components like `useEnrichTrades()`

## Dependencies

- `next` - React framework
- `react` - UI library
- `typescript` - Type safety
- `papaparse` - CSV parsing
- `tailwindcss` - Styling
- `@tanstack/react-query` - State management and async operations
